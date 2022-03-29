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
		,@IdRegion INT
		,@IdAppUser INT
		,@DefaultContext BIT = 1
	DECLARE @RegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			END
		,@AccessRole = b.IdRole
		,@IdAppUser = a.IdAppUser
		,@DefaultContext = a.IsDefault
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles b WITH (NOLOCK) ON a.IdAppUserContext = b.IdAppUserContext
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = ClientIdWebsite
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @IdRegion = IdRegion
	FROM Regions
	WHERE RegionIdWebsite = @IdWebsite

	INSERT INTO @RegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND B.IdRegion = @IdRegion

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

	SELECT @FilePermission = P.IdPermission
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
	INNER JOIN RolePermissions RP WITH (NOLOCK) ON R.IdRole = RP.IdRole
	INNER JOIN [Permissions] P WITH (NOLOCK) ON RP.IdPermission = p.IdPermission
	WHERE AC.IdAppUserContext = @IdAppUserContext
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
					WHEN (
							FP.IdAgent = @IdAgent
							AND FP.IdFileType = 10
							)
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
			LEFT JOIN (
				SELECT IdFile
					,IdAppUser
					,ROW_NUMBER() OVER (
						PARTITION BY IdFile ORDER BY CASE 
								WHEN IdAppUser = @IdAppUser
									THEN 1
								ELSE 2
								END
						) AS RowNo
				FROM File_Public_Users
				) b ON (
					FP.IdFile = b.IdFile
					OR FP.IdParentFile = b.IdFile
					)
				AND b.RowNo = 1
			LEFT JOIN FileShare FS WITH (NOLOCK) ON (
					FP.IdFile = FS.IdFile
					OR FP.IdParentFile = FS.IdFile
					)
			LEFT JOIN File_Public_Permissions FPP WITH (NOLOCK) ON FP.IdFile = FPP.IdFile
			LEFT JOIN File_Public_Permissions FPPP WITH (NOLOCK) ON FP.IdParentFile = FPPP.IdFile
			LEFT JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = FPP.IdPermission
			LEFT JOIN Configuration_FileAccess CFA ON FP.IdParentFile = CFA.IdParentFile
			LEFT JOIN vw_AppUser_AppUserContexts APP ON APP.IdAppUserContext = FP.IdAppUserContext
			LEFT JOIN dbo.Cache_ParentAccounts CP WITH (NOLOCK) ON FP.IdAccount = CP.IdAccount
				AND FP.IdAccountGroup = CP.IdAccountGroup
			LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.CorpIdWebsite = CP.IdWebSite
				AND CCRM.RegionIdWebsite = @IdWebsite
			LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = CP.IdAccountGroup
			LEFT JOIN RegionAccountsLink RAL WITH (NOLOCK) ON RAL.IdRegion = FS.IdRegion
			LEFT JOIN Cache_ParentAccounts CPA WITH (NOLOCK) ON RAL.IdAccountGroup = CPA.IdAccountGroup
				AND RAL.IdAccount = CPA.IdAccount
			WHERE (
					(
						FP.IdAgent = ISNULL(@IdAgent, '')
						OR IsShared = 1
						OR (
							b.IdAppUser = @IdAppUser
							AND @DefaultContext = 1
							)
						OR (
							FP.IdFile = FS.IdFile
							OR FP.IdParentFile = FS.IdFile
							)
						)
					AND FP.IdAccountGroup = @IdAccountGroup
					AND (
						FP.IdAccount = @IdAccount
						OR FP.IdAccount = 0
						OR FP.AccountHierarchy LIKE @AccountHierarchy + '%'
						OR (
							@AccountHierarchy LIKE FP.AccountHierarchy + '%'
							AND IsShared = 1
							)
						OR (
							1 = CASE 
								WHEN ISNULL(FS.IdAccount, '') <> ''
									AND ISNULL(FS.IdRole, '') <> ''
									AND ISNULL(FS.IdRegion, '') <> ''
									AND FS.IdAccount = @IdAccount
									AND FS.IdRole = @AccessRole
									THEN 1
								WHEN ISNULL(FS.IdAccount, '') <> ''
									AND ISNULL(FS.IdRole, '') <> ''
									AND ISNULL(FS.IdRegion, '') = ''
									AND FS.IdAccount = @IdAccount
									AND FS.IdRole = @AccessRole
									THEN 1
								WHEN ISNULL(FS.IdAccount, '') <> ''
									AND ISNULL(FS.IdRole, '') = ''
									AND ISNULL(FS.IdRegion, '') <> ''
									AND FS.IdAccount = @IdAccount
									THEN 1
								WHEN ISNULL(FS.IdAccount, '') = ''
									AND ISNULL(FS.IdRole, '') <> ''
									AND ISNULL(FS.IdRegion, '') <> ''
									AND FS.IdRole = @AccessRole
									AND @AccountHierarchy LIKE CPA.AccountHierarchy + '%'
									THEN 1
								WHEN ISNULL(FS.IdAccount, '') = ''
									AND ISNULL(FS.IdRole, '') <> ''
									AND ISNULL(FS.IdRegion, '') = ''
									AND FS.IdRole = @AccessRole
									THEN 1
								WHEN ISNULL(FS.IdAccount, '') <> ''
									AND ISNULL(FS.IdRole, '') = ''
									AND ISNULL(FS.IdRegion, '') = ''
									AND FS.IdAccount = @IdAccount
									THEN 1
								WHEN ISNULL(FS.IdAccount, '') = ''
									AND ISNULL(FS.IdRole, '') = ''
									AND ISNULL(FS.IdRegion, '') <> ''
									AND @AccountHierarchy LIKE CPA.AccountHierarchy + '%'
									THEN 1
								ELSE 0
								END
							)
						OR (
							FP.IdAccount = 0
							AND IsShared = 1
							OR (
								b.IdAppUser = @IdAppUser
								AND @DefaultContext = 1
								)
							)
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
				AND (
					CP.ClientIdWebSite = @IdWebsite
					OR CCRM.RegionIdWebsite IS NOT NULL
					OR (
						CP.ClientIdWebSite IS NULL
						AND FP.IdAccountGroup = 0
						)
					)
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
		WHERE (
				ISNULL(a.IdAppuserContext, '') = ''
				OR a.IdAppuserContext NOT IN (
					SELECT a.IdAppusercontext
					FROM AppUser_Contexts a WITH (NOLOCK)
					INNER JOIN AppUser_Context_Roles b WITH (NOLOCK) ON a.IdAppUserContext = b.IdAppUserContext
					INNER JOIN Roles R WITH (NOLOCK) ON b.IdRole = R.IdRole
					INNER JOIN RolePermissions c WITH (NOLOCK) ON R.IdRole = c.IdRole
					INNER JOIN [Permissions] d WITH (NOLOCK) ON c.IdPermission = d.IdPermission
					WHERE R.RoleName IN (
							'City Realty Consultant'
							,'City Realty Manager'
							,'Clearing Center Manager'
							,'Clearing Center Consultant'
							)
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
			;

		WITH CTE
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
			LEFT JOIN vw_AppUser_AppUserContexts APP ON FP.IdAppuserContext = APP.IdAppUserContext
			LEFT JOIN AppUser_Context_Roles ACR ON FP.IdAppuserContext = ACR.IdAppUserContext
			LEFT JOIN ClearingCenterUsers_Files Cuf ON FP.IdFileType = cuf.IdFileType
				AND cuf.AccessRoles = @AccessRole
				AND ACR.IdRole = cuf.CreatedBy
			WHERE FP.Active = 'Y'
				AND FP.IdAppusercontext IN (
					SELECT a.IdAppusercontext
					FROM AppUser_Contexts a WITH (NOLOCK)
					INNER JOIN AppUser_Context_Roles b WITH (NOLOCK) ON a.IdAppUserContext = b.IdAppUserContext
					INNER JOIN Roles R WITH (NOLOCK) ON b.IdRole = R.IdRole
					INNER JOIN RolePermissions c WITH (NOLOCK) ON R.IdRole = c.IdRole
					INNER JOIN [Permissions] d WITH (NOLOCK) ON c.IdPermission = d.IdPermission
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
			;

		WITH CTE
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
			LEFT JOIN vw_AppUser_AppUserContexts APP ON FP.IdAppuserContext = APP.IdAppUserContext
			LEFT JOIN AppUser_Context_Roles ACR ON FP.IdAppuserContext = ACR.IdAppUserContext
			LEFT JOIN ClearingCenterUsers_Files Cuf ON FP.IdFileType = cuf.IdFileType
				AND cuf.AccessRoles = @AccessRole
				AND ACR.IdRole = cuf.CreatedBy
			WHERE FP.Active = 'Y'
				AND (
					FP.IdAppuserContext = @IdAppUserContext
					OR FP.IdAppusercontext IN (
						SELECT a.IdAppusercontext
						FROM AppUser_Contexts a WITH (NOLOCK)
						INNER JOIN AppUser_Context_Roles b WITH (NOLOCK) ON a.IdAppUserContext = b.IdAppUserContext
						INNER JOIN Roles R WITH (NOLOCK) ON b.IdRole = R.IdRole
						INNER JOIN RolePermissions c WITH (NOLOCK) ON R.IdRole = c.IdRole
						INNER JOIN [Permissions] d WITH (NOLOCK) ON c.IdPermission = d.IdPermission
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
END
GO

GRANT EXEC
	ON [dbo].usp_File_GetFiles
	TO [crm]