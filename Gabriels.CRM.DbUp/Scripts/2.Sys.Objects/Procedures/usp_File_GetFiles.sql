SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_File_GetFiles] @IdFileType IntTVP readonly
	,@IdAppUserContext INT
	,@Tag VARCHAR(50) = NULL
	,@IdListing VARCHAR(100) = NULL
	,@IdParentFile INT = NULL
	,@CheckForChildren BIT = 0
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@IdWebsite INT
		,@FilePermission INT = 0
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			END
	FROM dbo.AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = ClientIdWebsite
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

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
	WHERE IdWebsite = @IdWebsite

	;WITH CTE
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

	-- All Default Fallback
	;WITH cte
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
			WHEN FP.IdAgent = ISNULL(@IdAgent, FP.IdAgent)
				THEN 1
			ELSE 0
			END
	FROM dbo.File_Public FP WITH (NOLOCK)
	LEFT JOIN File_Public_Permissions FPP WITH (NOLOCK) ON FP.IdFile = FPP.IdFile
	LEFT JOIN File_Public_Permissions FPPP WITH (NOLOCK) ON FP.IdParentFile = FPPP.IdFile
	LEFT JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = FPP.IdPermission
	LEFT JOIN Configuration_FileAccess CFA ON FP.IdParentFile = CFA.IdParentFile
	LEFT JOIN #TEMP TP ON TP.IdFileType = FP.IdFileType
	WHERE (
			FP.IdAccount = @IdAccount
			OR FP.IdAccount = 0
			OR AccountHierarchy LIKE @AccountHierarchy + '%'
			OR (
				FP.IdAgent = ''
				AND TP.ShareAdminFiles = 1
				AND @AccountHierarchy LIKE FP.AccountHierarchy + '%'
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
		,CASE 
			WHEN b.IdFile IS NOT NULL
				THEN 1
			ELSE 0
			END AS 'HasChildren'
	FROM cte a
	LEFT JOIN (
		SELECT IdFile
			,IdParentFile
			,ROW_NUMBER() OVER (
				PARTITION BY IdParentFile ORDER BY (IdFile)
				) AS RowNum
		FROM File_Public
		WHERE Active = 'Y'
		) b ON a.IdFile = b.IdParentFile
		AND RowNum = 1
		AND @CheckForChildren = 1
		AND a.IdFileType = 20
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
GO
GRANT EXEC
	ON [dbo].usp_File_GetFiles
	TO [crm]