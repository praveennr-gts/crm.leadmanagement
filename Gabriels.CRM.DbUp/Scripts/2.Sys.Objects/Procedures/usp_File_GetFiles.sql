SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_File_GetFiles] @IdFileType INT
	,@IdAppUserContext INT
	,@Tag VARCHAR(50) = NULL
	,@IdListing VARCHAR(100) = NULL
	,@IdParentFile INT = NULL
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@IdWebsite INT
		,@FilePermission INT = 0
		,@ShareAdminFiles BIT = 1
		,@ShareAdminTemplateStudioFiles BIT = 0
		,@ShareAdminChartFiles BIT = 0
		,@ShareAgentHeadShots BIT = 0
		,@ShareCompanyTagFiles BIT = 0
		,@DefaultConfig BIT = 1
		,@AccountHierarchy NVARCHAR(200)
		,@SortByColumnChange BIT = 0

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

	IF @IdWebsite IN (
			170
			,600
			,607
			,617
			)
		AND @IdFileType = 11
		OR @IdAccountGroup = 526
	BEGIN
		SET @SortByColumnChange = 1
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_Files WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
				AND IdFileType = @IdFileType
			)
	BEGIN
		SET @DefaultConfig = 0
	END

	SELECT @ShareAdminFiles = ShareAdminFiles
		,@ShareAdminTemplateStudioFiles = ShareAdminTemplateStudioFiles
		,@ShareAdminChartFiles = ShareAdminChartFiles
		,@ShareAgentHeadShots = ShareAgentHeadShots
		,@ShareCompanyTagFiles = ShareCompanyTagFiles
	FROM dbo.Configuration_Files WITH (NOLOCK)
	WHERE IdWebsite = CASE 
			WHEN @DefaultConfig = 0
				THEN @IdWebsite
			ELSE 0
			END
		AND IdFileType = @IdFileType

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
		,AllowDelete = CASE WHEN CFA.IdParentFile IS NOT NULL THEN CFA.AllowDelete
							WHEN FP.IdAgent = ISNULL(@IdAgent, FP.IdAgent) 
							THEN 1
						ELSE 0
						END
	FROM dbo.File_Public FP WITH (NOLOCK)
	LEFT JOIN File_Public_Permissions FPP WITH (NOLOCK) ON FP.IdFile = FPP.IdFile
	LEFT JOIN File_Public_Permissions FPPP WITH (NOLOCK) ON FP.IdParentFile = FPPP.IdFile
	LEFT JOIN [Permissions] P WITH (NOLOCK) ON P.IdPermission = FPP.IdPermission
	LEFT JOIN Configuration_FileAccess CFA ON FP.IdParentFile  = CFA.IdParentFile
	WHERE (
			FP.IdAccount = @IdAccount
			OR FP.IdAccount = 0
			OR AccountHierarchy LIKE @AccountHierarchy + '%'
			OR (
				FP.IdAgent = ''
				AND @ShareAdminFiles = 1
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
			AND @ShareAdminFiles = 1
			AND (
				ISNULL(@tag, '') <> 'template_studio'
				OR @ShareAdminTemplateStudioFiles = 1
				)
			AND (
				ISNULL(@tag, '') <> 'Charts'
				OR @ShareAdminChartFiles = 1
				)
			AND (
				ISNULL(@tag, '') <> 'agent_headshot'
				OR @ShareAgentHeadShots = 1
				)
			OR (
				FP.IdAgent = ISNULL(@IdAgent, FP.IdAgent)
				AND ISNULL(FP.IsSharedWithAgents, 0) <> 1
				)
			OR (
				ISNULL(@tag, '') = 'Company'
				AND @ShareCompanyTagFiles = 1
				)
			OR (
				ISNULL(FP.IsSharedWithAgents, 0) = 1
				AND ISNULL(@IdAgent, '') <> ''
				)
			)
		AND FP.IdFileType = @IdFileType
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
		AND ISNULL(IdListing,'') = ISNULL(@IdListing,ISNULL(IdListing,''))
		AND FP.IdParentFile = ISNULL(@IdParentFile,FP.IdParentFile)
		ORDER BY FP.FileOrderNo DESC
		,CASE 
			WHEN @SortByColumnChange = 0
				THEN DateCreated
			END DESC
		,CASE 
			WHEN @SortByColumnChange = 1
				THEN FileName
			END ASC
END

GO

GRANT EXEC
	ON [dbo].usp_File_GetFiles
	TO [crm]