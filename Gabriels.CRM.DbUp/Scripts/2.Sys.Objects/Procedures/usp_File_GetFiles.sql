SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_File_GetFiles] @IdFileType IntTVP readonly
	,@IdAppUserContext INT
	,@Tag VARCHAR(50) = NULL
	,@IdListing VARCHAR(100) = NULL
	,@IdParentFile INT = NULL
	,@CheckForSubfolders BIT = 0
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@IdWebsite INT
		,@FilePermission INT = 0
		,@AccountHierarchy NVARCHAR(200)
		,@AccessRole INT
		,@IsManager BIT = 0
		,@IsConsultant BIT = 0

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,  @IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			END
		,  @AccessRole = b.IdRole
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles b WITH (NOLOCK) ON a.IdAppUserContext = b.IdAppUserContext
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = ClientIdWebsite
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF (
			(dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-manager-behavior') = 1)
			OR (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-manager-behavior') = 1)
			)
	BEGIN
		SET @IsManager = 1
	END

	IF (
			(dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-consultant-behavior') = 1)
			OR (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-consultant-behavior') = 1)
			)
	BEGIN
		SET @IsConsultant = 1
	END

	CREATE TABLE #TEMP (
		Id INT Identity(1, 1)
		,IdFileType INT
		,ShareAdminFiles BIT
		,ShareAdminTemplateStudioFiles BIT
		,ShareAdminChartFiles BIT
		,ShareAgentHeadShots BIT
		,ShareCompanyTagFiles BIT
		)

	INSERT INTO #TEMP (
		IdFileType
		,ShareAdminFiles
		,ShareAdminTemplateStudioFiles
		,ShareAdminChartFiles
		,ShareAgentHeadShots
		,ShareCompanyTagFiles
		)
	SELECT [Value]
		,ISNULL(ShareAdminFiles, 1)
		,ISNULL(ShareAdminTemplateStudioFiles, 0)
		,ISNULL(ShareAdminChartFiles, 0)
		,ISNULL(ShareAgentHeadShots, 0)
		,ISNULL(ShareCompanyTagFiles, 0)
	FROM @IdFileType a
	INNER JOIN dbo.Configuration_Files b ON a.[Value] = b.IdFileType
	WHERE IdWebsite = @IdWebsite;

	WITH CTE
	AS (
		SELECT [Value] AS IdFileType
		FROM @IdFileType a
		LEFT JOIN dbo.Configuration_Files b ON a.[Value] = b.IdFileType
		WHERE IdWebsite = @IdWebsite
			AND b.IdFileType IS NULL
		)
	INSERT INTO #TEMP (
		IdFileType
		,ShareAdminFiles
		,ShareAdminTemplateStudioFiles
		,ShareAdminChartFiles
		,ShareAgentHeadShots
		,ShareCompanyTagFiles
		)
	SELECT a.IdFileType
		,ShareAdminFiles
		,ShareAdminTemplateStudioFiles
		,ShareAdminChartFiles
		,ShareAgentHeadShots
		,ShareCompanyTagFiles
	FROM CTE a
	INNER JOIN dbo.Configuration_Files b ON a.IdFileType = b.IdFileType
	WHERE IdWebsite = 0

	SELECT @FilePermission = P.IdPermission
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
	INNER JOIN RolePermissions RP WITH (NOLOCK) ON R.IdRole = RP.IdRole
	INNER JOIN [Permissions] P WITH (NOLOCK) ON RP.IdPermission = p.IdPermission
	WHERE ACR.IdAppUserContext = @IdAppUserContext
		AND R.RoleName IN (
			'City Realty Manager'
			,'City Realty Consultant'
			,'Assistant Administrator NYC'
			,'Default Agent NYC'
			)
		AND R.IdWebsite IN (
			526
			,170
			)
		AND P.[Key] IN (
			'view-city-realty-folder'
			,'view-cire-nyc-folder'
			)

	IF (
			@IsManager <> 1
			AND @IsConsultant <> 1
			)
	BEGIN
		-- All Default Fallback
			;

		WITH cte
		AS (
			SELECT FP.IdFile
				,FP.IdFileType
				,FP.IdParentFile
				,FP.IdAgent
				,FP.IdAccount
				,FP.IdAccountGroup
				,FP.[FileName]
				,FP.[Url]
				,DateCreated = FP.DateCreated
				,FP.Tag
				,Permissions_IdPermission = P.IdPermission
				,Permissions_Key = P.[Key]
				,Permissions_PermissionName = P.PermissionName
				,Permissions_Category = P.Category
				,FP.FileOrderNo
				,AllowDelete = CASE 
					WHEN CFA.IdParentFile IS NOT NULL
						THEN CFA.AllowDelete
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN FP.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
				,AllowEdit = CASE 
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							AND FP.IdFileType = 10
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							AND FP.IdFileType = 10
							)
						THEN 1
					WHEN (FP.IdAgent = @IdAgent AND FP.IdFileType = 10)
						THEN 1
					ELSE 0
					END
				,AllowRename = CASE 
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN FP.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
				,AllowCut = CASE 
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN FP.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
				,AllowPaste = CASE 
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN FP.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
				,AllowCopy = CASE 
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN FP.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
				,ISNULL(APP.FirstName + ' ' + APP.LastName, 'Added by Admin') AS Uploader
				,FP.IdAppuserContext
			FROM dbo.file_public FP WITH (NOLOCK)
			LEFT JOIN File_Public_Permissions FPP WITH (NOLOCK) ON FP.IdFile = FPP.IdFile
			LEFT JOIN File_Public_Permissions FPPP WITH (NOLOCK) ON FP.IdParentFile = FPPP.IdFile
			LEFT JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = FPP.IdPermission
			LEFT JOIN Configuration_FileAccess CFA ON FP.IdParentFile = CFA.IdParentFile
			LEFT JOIN #TEMP TP ON TP.IdFileType = FP.IdFileType
			LEFT JOIN vw_AppUser_AppUserContexts APP ON APP.IdAppUserContext = FP.IdAppUserContext
			WHERE (
					   FP.IdAccount = @IdAccount
					OR FP.IdAccount = 0
					OR FP.AccountHierarchy LIKE @AccountHierarchy + '%'
					OR (
						FP.IdAgent = ''
						AND TP.ShareAdminFiles = 1
						AND @AccountHierarchy LIKE FP.AccountHierarchy + '%'
						)
					OR (
						ISNULL(@Idagent, '') = ''
						AND ISNULL(FP.IdAgent, '') <> ''
						AND (
							@AccountHierarchy LIKE FP.AccountHierarchy + '%'
							OR FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						AND FP.Active = 'Y'
						)
					OR (
						ISNULL(FP.IsSharedWithAgents, 0) = 1
						AND FP.IdAccountGroup = @IdAccountGroup
						AND ISNULL(@IdAgent, '') <> ''
						)
					)
				AND FP.IdAccountGroup = @IdAccountGroup
				AND (
					FP.IdAgent = ''
					AND TP.ShareAdminFiles = 1
					AND (
						ISNULL(@tag, '') <> 'template_studio'
						OR TP.ShareAdminTemplateStudioFiles = 1
						)
					AND (
						ISNULL(@tag, '') <> 'Charts'
						OR TP.ShareAdminChartFiles = 1
						)
					AND (
						ISNULL(@tag, '') <> 'agent_headshot'
						OR TP.ShareAgentHeadShots = 1
						)
					OR (
						FP.IdAgent = ISNULL(@IdAgent, FP.IdAgent)
						AND ISNULL(FP.IsSharedWithAgents, 0) <> 1
						)
					OR (
						ISNULL(@tag, '') = 'Company'
						AND TP.ShareCompanyTagFiles = 1
						)
					OR (
						ISNULL(FP.IsSharedWithAgents, 0) = 1
						AND ISNULL(@IdAgent, '') <> ''
						)
					)
				AND FP.IdFileType IN (
					SELECT [Value]
					FROM @IdFileType
					)
				AND FP.Active = 'Y'
				AND FP.Tag = ISNULL(@Tag, FP.Tag)
				AND (
					@FilePermission = 0
					OR (@FilePermission = FPP.IdPermission)
					OR (@FilePermission = FPPP.IdPermission)
					OR (
						@FilePermission > 0
						AND FP.IdAgent = @IdAgent
						)
					)
				AND ISNULL(IdListing, '') = ISNULL(@IdListing, ISNULL(IdListing, ''))
				AND FP.IdParentFile = ISNULL(@IdParentFile, FP.IdParentFile)
			)
		SELECT a.IdFile
			,IdFileType
			,a.IdParentFile
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,[FileName]
			,[Url]
			,DateCreated
			,Tag
			,Permissions_IdPermission
			,Permissions_Key
			,Permissions_PermissionName
			,Permissions_Category
			,AllowDelete
			,AllowEdit
			,AllowRename
			,AllowCut
			,AllowPaste
			,AllowCopy
			,Uploader
			,CASE 
			WHEN b.IdFile IS NOT NULL
				THEN 1
			ELSE 0
			END AS 'HasSubfolders'
		FROM cte a
		LEFT JOIN (
		SELECT IdFile
			,IdParentFile
			,ROW_NUMBER() OVER (
				PARTITION BY IdParentFile ORDER BY (IdFile)
				) AS RowNum
		FROM File_Public
		WHERE Active = 'Y'
		AND IdFileType = 20
		) b ON a.IdFile = b.IdParentFile
		AND RowNum = 1
		AND @CheckForSubfolders = 1
		WHERE a.IdAppuserContext NOT IN (
				SELECT a.IdAppusercontext
				FROM AppUser_Contexts a
				INNER JOIN AppUser_Context_Roles b ON a.IdAppUserContext = b.IdAppUserContext
				INNER JOIN Roles R ON b.IdRole = R.IdRole
				INNER JOIN RolePermissions c ON R.IdRole = c.IdRole
				INNER JOIN [Permissions] d ON c.IdPermission = d.IdPermission
				WHERE R.RoleName IN (
						'City Realty Consultant'
						,'City Realty Manager'
						,'Clearing Center Manager'
						,'Clearing Center Consultant'
						)
				)
		ORDER BY a.FileOrderNo DESC
			,CASE 
				WHEN @IdAccountGroup = 526
					OR (
						@IdWebsite IN (
							170
							,600
							,607
							,617
							)
						AND a.IdFileType = 11
						)
					THEN FileName
				END ASC
			,CASE 
				WHEN (
						@IdWebsite IN (
							170
							,600
							,607
							,617
							)
						AND a.IdFileType <> 11
						)
					THEN DateCreated
				ELSE DateCreated
				END DESC
	END
	ELSE IF (@IsManager = 1)
	BEGIN
		; WITH CTE
		AS
		(
		SELECT FP.IdFile
			,FP.IdFileType
			,FP.IdParentFile
			,FP.IdAgent
			,FP.IdAccount
			,FP.IdAccountGroup
			,FP.[FileName]
			,FP.[Url]
			,DateCreated = FP.DateCreated
			,FP.Tag
			,Permissions_IdPermission = P.IdPermission
			,Permissions_Key = P.[Key]
			,Permissions_PermissionName = P.PermissionName
			,Permissions_Category = P.Category
			,AllowDelete = ISNULL(cuf.AllowDelete, 0)
			,AllowEdit = ISNULL(Cuf.AllowEdit, 0)
			,AllowRename = ISNULL(Cuf.AllowRename, 0)
			,AllowCut = ISNULL(Cuf.AllowCut, 0)
			,AllowPaste = ISNULL(Cuf.AllowPaste, 0)
			,AllowCopy = ISNULL(Cuf.AllowCopy, 0)
			,ISNULL(APP.FirstName + ' ' + APP.LastName, 'Added by Admin') AS Uploader
		FROM dbo.file_public FP WITH (NOLOCK)
		LEFT JOIN File_Public_Permissions FPP WITH (NOLOCK) ON FP.IdFile = FPP.IdFile
		LEFT JOIN File_Public_Permissions FPPP WITH (NOLOCK) ON FP.IdParentFile = FPPP.IdFile
		LEFT JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = FPP.IdPermission
		LEFT JOIN Configuration_FileAccess CFA ON FP.IdParentFile = CFA.IdParentFile
		LEFT JOIN #TEMP TP ON TP.IdFileType = FP.IdFileType
		LEFT JOIN vw_AppUser_AppUserContexts APP ON FP.IdAppuserContext = APP.IdAppUserContext
		LEFT JOIN AppUser_Context_Roles ACR ON FP.IdAppuserContext = ACR.IdAppUserContext
		LEFT JOIN ClearingCenterUsers_Files Cuf ON FP.IdFileType = cuf.IdFileType
			AND cuf.AccessRoles = @AccessRole
			AND ACR.IdRole = cuf.CreatedBy
		WHERE FP.Active = 'Y'
			AND FP.IdAppusercontext IN (
				SELECT a.IdAppusercontext
				FROM AppUser_Contexts a
				INNER JOIN AppUser_Context_Roles b ON a.IdAppUserContext = b.IdAppUserContext
				INNER JOIN Roles R ON b.IdRole = R.IdRole
				INNER JOIN RolePermissions c ON R.IdRole = c.IdRole
				INNER JOIN [Permissions] d ON c.IdPermission = d.IdPermission
				WHERE R.RoleName IN (
						'City Realty Consultant'
						,'City Realty Manager'
						,'Clearing Center Manager'
						,'Clearing Center Consultant'
						)
				)
				AND FP.IdFileType IN (
					SELECT [Value]
					FROM @IdFileType
					)
				AND FP.Tag = ISNULL(@Tag, FP.Tag)
				AND ISNULL(IdListing, '') = ISNULL(@IdListing, ISNULL(IdListing, ''))
				AND FP.IdParentFile = ISNULL(@IdParentFile, FP.IdParentFile)
			)
			SELECT a.IdFile

			)
	BEGIN
		-- All Default Fallback
			;

		WITH cte
		AS (
			SELECT FP.IdFile
				,FP.IdFileType
				,FP.IdParentFile
				,FP.IdAgent
				,FP.IdAccount
				,FP.IdAccountGroup
				,FP.[FileName]
				,FP.[Url]
				,DateCreated = FP.DateCreated
				,FP.Tag
				,Permissions_IdPermission = P.IdPermission
				,Permissions_Key = P.[Key]
				,Permissions_PermissionName = P.PermissionName
				,Permissions_Category = P.Category
				,FP.FileOrderNo
				,AllowDelete = CASE 
					WHEN CFA.IdParentFile IS NOT NULL
						THEN CFA.AllowDelete
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN FP.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
				,AllowEdit = CASE 
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							AND FP.IdFileType = 10
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							AND FP.IdFileType = 10
							)
						THEN 1
					WHEN (FP.IdAgent = @IdAgent AND FP.IdFileType = 10)
						THEN 1
					ELSE 0
					END
				,AllowRename = CASE 
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN FP.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
				,AllowCut = CASE 
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN FP.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
				,AllowPaste = CASE 
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN FP.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
				,AllowCopy = CASE 
					WHEN (
							ISNULL(FP.IdAgent, '') = ''
							AND ISNULL(@IdAgent, '') = ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN (
							ISNULL(@IdAgent, '') = ''
							AND ISNULL(FP.IdAgent, '') <> ''
							AND FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						THEN 1
					WHEN FP.IdAgent = @IdAgent
						THEN 1
					ELSE 0
					END
				,ISNULL(APP.FirstName + ' ' + APP.LastName, 'Added by Admin') AS Uploader
				,FP.IdAppuserContext
			FROM dbo.file_public FP WITH (NOLOCK)
			LEFT JOIN File_Public_Permissions FPP WITH (NOLOCK) ON FP.IdFile = FPP.IdFile
			LEFT JOIN File_Public_Permissions FPPP WITH (NOLOCK) ON FP.IdParentFile = FPPP.IdFile
			LEFT JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = FPP.IdPermission
			LEFT JOIN Configuration_FileAccess CFA ON FP.IdParentFile = CFA.IdParentFile
			LEFT JOIN #TEMP TP ON TP.IdFileType = FP.IdFileType
			LEFT JOIN vw_AppUser_AppUserContexts APP ON APP.IdAppUserContext = FP.IdAppUserContext
			WHERE (
					   FP.IdAccount = @IdAccount
					OR FP.IdAccount = 0
					OR FP.AccountHierarchy LIKE @AccountHierarchy + '%'
					OR (
						FP.IdAgent = ''
						AND TP.ShareAdminFiles = 1
						AND @AccountHierarchy LIKE FP.AccountHierarchy + '%'
						)
					OR (
						ISNULL(@Idagent, '') = ''
						AND ISNULL(FP.IdAgent, '') <> ''
						AND (
							@AccountHierarchy LIKE FP.AccountHierarchy + '%'
							OR FP.AccountHierarchy LIKE @AccountHierarchy + '%'
							)
						AND FP.Active = 'Y'
						)
					OR (
						ISNULL(FP.IsSharedWithAgents, 0) = 1
						AND FP.IdAccountGroup = @IdAccountGroup
						AND ISNULL(@IdAgent, '') <> ''
						)
					)
				AND FP.IdAccountGroup = @IdAccountGroup
				AND (
					FP.IdAgent = ''
					AND TP.ShareAdminFiles = 1
					AND (
						ISNULL(@tag, '') <> 'template_studio'
						OR TP.ShareAdminTemplateStudioFiles = 1
						)
					AND (
						ISNULL(@tag, '') <> 'Charts'
						OR TP.ShareAdminChartFiles = 1
						)
					AND (
						ISNULL(@tag, '') <> 'agent_headshot'
						OR TP.ShareAgentHeadShots = 1
						)
					OR (
						FP.IdAgent = ISNULL(@IdAgent, FP.IdAgent)
						AND ISNULL(FP.IsSharedWithAgents, 0) <> 1
						)
					OR (
						ISNULL(@tag, '') = 'Company'
						AND TP.ShareCompanyTagFiles = 1
						)
					OR (
						ISNULL(FP.IsSharedWithAgents, 0) = 1
						AND ISNULL(@IdAgent, '') <> ''
						)
					)
				AND FP.IdFileType IN (
					SELECT [Value]
					FROM @IdFileType
					)
				AND FP.Active = 'Y'
				AND FP.Tag = ISNULL(@Tag, FP.Tag)
				AND (
					@FilePermission = 0
					OR (@FilePermission = FPP.IdPermission)
					OR (@FilePermission = FPPP.IdPermission)
					OR (
						@FilePermission > 0
						AND FP.IdAgent = @IdAgent
						)
					)
				AND ISNULL(IdListing, '') = ISNULL(@IdListing, ISNULL(IdListing, ''))
				AND FP.IdParentFile = ISNULL(@IdParentFile, FP.IdParentFile)
			)
		SELECT a.IdFile
			,IdFileType
			,a.IdParentFile
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,[FileName]
			,[Url]
			,DateCreated
			,Tag
			,Permissions_IdPermission
			,Permissions_Key
			,Permissions_PermissionName
			,Permissions_Category
			,AllowDelete
			,AllowEdit
			,AllowRename
			,AllowCut
			,AllowPaste
			,AllowCopy
			,Uploader
			,CASE 
			WHEN b.IdFile IS NOT NULL
				THEN 1
			ELSE 0
			END AS 'HasSubfolders'
		FROM cte a
		LEFT JOIN (
		SELECT IdFile
			,IdParentFile
			,ROW_NUMBER() OVER (
				PARTITION BY IdParentFile ORDER BY (IdFile)
				) AS RowNum
		FROM File_Public
		WHERE Active = 'Y'
		AND IdFileType = 20
		) b ON a.IdFile = b.IdParentFile
		AND RowNum = 1
		AND @CheckForSubfolders = 1

	END
	ELSE IF (@IsConsultant = 1)
	BEGIN
	; WITH CTE
	AS
	(
		SELECT FP.IdFile
			,FP.IdFileType
			,FP.IdParentFile
			,FP.IdAgent
			,FP.IdAccount
			,FP.IdAccountGroup
			,FP.[FileName]
			,FP.[Url]
			,DateCreated = FP.DateCreated
			,FP.Tag
			,Permissions_IdPermission = P.IdPermission
			,Permissions_Key = P.[Key]
			,Permissions_PermissionName = P.PermissionName
			,Permissions_Category = P.Category
			,AllowDelete = ISNULL(cuf.AllowDelete, 0)
			,AllowEdit = ISNULL(Cuf.AllowEdit, 0)
			,AllowRename = ISNULL(Cuf.AllowRename, 0)
			,AllowCut = ISNULL(Cuf.AllowCut, 0)
			,AllowPaste = ISNULL(Cuf.AllowPaste, 0)
			,AllowCopy = ISNULL(Cuf.AllowCopy, 0)
			,ISNULL(APP.FirstName + ' ' + APP.LastName, 'Added by Admin') AS Uploader
			,'' AS 'HasSubfolders'
		FROM dbo.file_public FP WITH (NOLOCK)
		LEFT JOIN File_Public_Permissions FPP WITH (NOLOCK) ON FP.IdFile = FPP.IdFile
		LEFT JOIN File_Public_Permissions FPPP WITH (NOLOCK) ON FP.IdParentFile = FPPP.IdFile
		LEFT JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = FPP.IdPermission
		LEFT JOIN Configuration_FileAccess CFA ON FP.IdParentFile = CFA.IdParentFile
		LEFT JOIN #TEMP TP ON TP.IdFileType = FP.IdFileType
		LEFT JOIN vw_AppUser_AppUserContexts APP ON FP.IdAppuserContext = APP.IdAppUserContext
		LEFT JOIN AppUser_Context_Roles ACR ON FP.IdAppuserContext = ACR.IdAppUserContext
		LEFT JOIN ClearingCenterUsers_Files Cuf ON FP.IdFileType = cuf.IdFileType
			AND cuf.AccessRoles = @AccessRole
			AND ACR.IdRole = cuf.CreatedBy
		WHERE FP.Active = 'Y' AND ( FP.IdAppuserContext = @IdAppUserContext
			OR FP.IdAppusercontext IN (
		FROM cte a
		WHERE a.IdAppuserContext NOT IN (
				SELECT a.IdAppusercontext
				FROM AppUser_Contexts a
				INNER JOIN AppUser_Context_Roles b ON a.IdAppUserContext = b.IdAppUserContext
				INNER JOIN Roles R ON b.IdRole = R.IdRole
				INNER JOIN RolePermissions c ON R.IdRole = c.IdRole
				INNER JOIN [Permissions] d ON c.IdPermission = d.IdPermission
				WHERE R.RoleName IN (
						'City Realty Manager'
						,'Clearing Center Manager'
						)
				)
			)
			AND FP.IdFileType IN (
						'City Realty Consultant'
						,'City Realty Manager'
						,'Clearing Center Manager'
						,'Clearing Center Consultant'
						)
				)
		ORDER BY a.FileOrderNo DESC
			,CASE 
				WHEN @IdAccountGroup = 526
					OR (
						@IdWebsite IN (
							170
							,600
							,607
							,617
							)
						AND a.IdFileType = 11
						)
					THEN FileName
				END ASC
			,CASE 
				WHEN (
						@IdWebsite IN (
							170
							,600
							,607
							,617
							)
						AND a.IdFileType <> 11
						)
					THEN DateCreated
				ELSE DateCreated
				END DESC
	END
	ELSE IF (@IsManager = 1)
	BEGIN
		SELECT FP.IdFile
			,FP.IdFileType
			,FP.IdParentFile
			,FP.IdAgent
			,FP.IdAccount
			,FP.IdAccountGroup
			,FP.[FileName]
			,FP.[Url]
			,DateCreated = FP.DateCreated
			,FP.Tag
			,Permissions_IdPermission = P.IdPermission
			,Permissions_Key = P.[Key]
			,Permissions_PermissionName = P.PermissionName
			,Permissions_Category = P.Category
			,AllowDelete = ISNULL(cuf.AllowDelete, 0)
			,AllowEdit = ISNULL(Cuf.AllowEdit, 0)
			,AllowRename = ISNULL(Cuf.AllowRename, 0)
			,AllowCut = ISNULL(Cuf.AllowCut, 0)
			,AllowPaste = ISNULL(Cuf.AllowPaste, 0)
			,AllowCopy = ISNULL(Cuf.AllowCopy, 0)
			,ISNULL(APP.FirstName + ' ' + APP.LastName, 'Added by Admin') AS Uploader
		FROM dbo.file_public FP WITH (NOLOCK)
		LEFT JOIN File_Public_Permissions FPP WITH (NOLOCK) ON FP.IdFile = FPP.IdFile
		LEFT JOIN File_Public_Permissions FPPP WITH (NOLOCK) ON FP.IdParentFile = FPPP.IdFile
		LEFT JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = FPP.IdPermission
		LEFT JOIN Configuration_FileAccess CFA ON FP.IdParentFile = CFA.IdParentFile
		LEFT JOIN #TEMP TP ON TP.IdFileType = FP.IdFileType
		LEFT JOIN vw_AppUser_AppUserContexts APP ON FP.IdAppuserContext = APP.IdAppUserContext
		LEFT JOIN AppUser_Context_Roles ACR ON FP.IdAppuserContext = ACR.IdAppUserContext
		LEFT JOIN ClearingCenterUsers_Files Cuf ON FP.IdFileType = cuf.IdFileType
			AND cuf.AccessRoles = @AccessRole
			AND ACR.IdRole = cuf.CreatedBy
		WHERE FP.Active = 'Y'
			AND FP.IdAppusercontext IN (
				SELECT a.IdAppusercontext
				FROM AppUser_Contexts a
				INNER JOIN AppUser_Context_Roles b ON a.IdAppUserContext = b.IdAppUserContext
				INNER JOIN Roles R ON b.IdRole = R.IdRole
				INNER JOIN RolePermissions c ON R.IdRole = c.IdRole
				INNER JOIN [Permissions] d ON c.IdPermission = d.IdPermission
				WHERE R.RoleName IN (
						'City Realty Consultant'
						,'City Realty Manager'
						,'Clearing Center Manager'
						,'Clearing Center Consultant'
						)
				)
				AND FP.IdFileType IN (
					SELECT [Value]
					FROM @IdFileType
					)
				AND FP.Tag = ISNULL(@Tag, FP.Tag)
				AND ISNULL(IdListing, '') = ISNULL(@IdListing, ISNULL(IdListing, ''))
				AND FP.IdParentFile = ISNULL(@IdParentFile, FP.IdParentFile)
		)
		SELECT a.IdFile
			,IdFileType
			,a.IdParentFile
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,[FileName]
			,[Url]
			,DateCreated
			,Tag
			,Permissions_IdPermission
			,Permissions_Key
			,Permissions_PermissionName
			,Permissions_Category
			,AllowDelete
			,AllowEdit
			,AllowRename
			,AllowCut
			,AllowPaste
			,AllowCopy
			,Uploader
			,CASE 
			WHEN b.IdFile IS NOT NULL
				THEN 1
			ELSE 0
			END AS 'HasSubfolders'
		FROM cte a
		LEFT JOIN (
		SELECT IdFile
			,IdParentFile
			,ROW_NUMBER() OVER (
				PARTITION BY IdParentFile ORDER BY (IdFile)
				) AS RowNum
		FROM File_Public
		WHERE Active = 'Y'
		AND IdFileType = 20
		) b ON a.IdFile = b.IdParentFile
		AND RowNum = 1
		AND @CheckForSubfolders = 1

	END
	ELSE IF (@IsConsultant = 1)
	BEGIN
		SELECT FP.IdFile
			,FP.IdFileType
			,FP.IdParentFile
			,FP.IdAgent
			,FP.IdAccount
			,FP.IdAccountGroup
			,FP.[FileName]
			,FP.[Url]
			,DateCreated = FP.DateCreated
			,FP.Tag
			,Permissions_IdPermission = P.IdPermission
			,Permissions_Key = P.[Key]
			,Permissions_PermissionName = P.PermissionName
			,Permissions_Category = P.Category
			,AllowDelete = ISNULL(cuf.AllowDelete, 0)
			,AllowEdit = ISNULL(Cuf.AllowEdit, 0)
			,AllowRename = ISNULL(Cuf.AllowRename, 0)
			,AllowCut = ISNULL(Cuf.AllowCut, 0)
			,AllowPaste = ISNULL(Cuf.AllowPaste, 0)
			,AllowCopy = ISNULL(Cuf.AllowCopy, 0)
			,ISNULL(APP.FirstName + ' ' + APP.LastName, 'Added by Admin') AS Uploader
		FROM dbo.file_public FP WITH (NOLOCK)
		LEFT JOIN File_Public_Permissions FPP WITH (NOLOCK) ON FP.IdFile = FPP.IdFile
		LEFT JOIN File_Public_Permissions FPPP WITH (NOLOCK) ON FP.IdParentFile = FPPP.IdFile
		LEFT JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = FPP.IdPermission
		LEFT JOIN Configuration_FileAccess CFA ON FP.IdParentFile = CFA.IdParentFile
		LEFT JOIN #TEMP TP ON TP.IdFileType = FP.IdFileType
		LEFT JOIN vw_AppUser_AppUserContexts APP ON FP.IdAppuserContext = APP.IdAppUserContext
		LEFT JOIN AppUser_Context_Roles ACR ON FP.IdAppuserContext = ACR.IdAppUserContext
		LEFT JOIN ClearingCenterUsers_Files Cuf ON FP.IdFileType = cuf.IdFileType
			AND cuf.AccessRoles = @AccessRole
			AND ACR.IdRole = cuf.CreatedBy
		WHERE FP.Active = 'Y' AND ( FP.IdAppuserContext = @IdAppUserContext
			OR FP.IdAppusercontext IN (
				SELECT a.IdAppusercontext
				FROM AppUser_Contexts a
				INNER JOIN AppUser_Context_Roles b ON a.IdAppUserContext = b.IdAppUserContext
				INNER JOIN Roles R ON b.IdRole = R.IdRole
				INNER JOIN RolePermissions c ON R.IdRole = c.IdRole
				INNER JOIN [Permissions] d ON c.IdPermission = d.IdPermission
				WHERE R.RoleName IN (
						'City Realty Manager'
						,'Clearing Center Manager'
						)
				)
			)
			AND FP.IdFileType IN (
					SELECT [Value]
					FROM @IdFileType
					)
				AND FP.Tag = ISNULL(@Tag, FP.Tag)
				AND ISNULL(IdListing, '') = ISNULL(@IdListing, ISNULL(IdListing, ''))
				AND FP.IdParentFile = ISNULL(@IdParentFile, FP.IdParentFile)
	END
END
GO

GRANT EXEC
	ON [dbo].usp_File_GetFiles
	TO [crm]