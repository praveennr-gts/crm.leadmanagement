SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_File_GetFiles') IS NOT NULL
	DROP PROCEDURE usp_File_GetFiles
GO

CREATE PROCEDURE [dbo].[usp_File_GetFiles] @IdFileType INT
	,@IdAppUserContext INT
	,@Tag VARCHAR(50) = NULL
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@IdWebsite INT
		,@FilePermission INT = 0
		,@IdAccountHierarchy NVARCHAR(200)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = IdAgent
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
		,@IdAccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @FilePermission = P.IdPermission
	FROM AppUser_Contexts AC
	INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Roles R ON ACR.IdRole = R.IdRole
	INNER JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	INNER JOIN Permissions P ON RP.IdPermission = p.IdPermission
	WHERE ACR.IdAppUserContext = @IdAppUserContext
		AND R.RoleName IN (
			'City Realty Manager'
			,'City Realty Consultant'
			)
		AND R.IdWebsite = 526
		AND P.[Key] IN ('view-city-realty-folder')
	--08/31/15: Adjust dates with UTC offset for display
	IF @IdFileType = 10
	BEGIN
		---Decker Bullock Special logic, for media file type (10) and tag other than 'company' we only return files uploaded by agent if agent id is passed.
		IF (
				@IdWebsite = 288
				OR @IdWebsite = 398
				OR @IdWebsite = 395
				OR @IdWebsite = 561
				)
			AND ISNULL(@Tag, '') <> 'company'
			AND ISNULL(@IdAgent, '') <> ''
		BEGIN
			SELECT FP.IdFile
				,FP.IdFileType
				,FP.IdParentFile
				,FP.IdAgent
				,FP.IdAccount
				,FP.IdAccountGroup
				,FP.FileName
				,FP.Url
				,DateCreated = FP.DateCreated
				,FP.Tag
				,Permissions_IdPermission = P.IdPermission
				,Permissions_Key = P.[Key]
				,Permissions_PermissionName = P.PermissionName
				,Permissions_Category = P.Category
			FROM dbo.File_Public FP
			LEFT JOIN File_Public_Permissions FPP ON FP.IdFile = FPP.IdFile
			LEFT JOIN Permissions P ON P.IdPermission = FPP.IdPermission
			WHERE (
					FP.IdAccount = @IdAccount
					OR IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
					)
				AND FP.IdAccountGroup = @IdAccountGroup
				AND FP.IdAgent = ISNULL(@IdAgent, IdAgent)
				AND FP.IdFileType = @IdFileType
				AND FP.Active = 'Y'
				AND FP.Tag = ISNULL(@Tag, Tag)
				AND FP.Tag <> 'company'
				AND 1 = CASE 
					WHEN ISNULL(@Tag, '') = 'Charts'
						AND FP.IdAgent = ISNULL(@IdAgent, FP.IdAgent)
						THEN 1
					WHEN ISNULL(@Tag, '') <> 'Charts'
						THEN 1
					END
			ORDER BY DateCreated DESC

			RETURN
		END
	END

	IF @IdFileType = 11
	BEGIN
		DECLARE @GGSIR_IdPrimaryAccount INT

		SELECT @GGSIR_IdPrimaryAccount = IdAccountPrimary
		FROM dbo.Configuration_WebsitePrimaryAccount
		WHERE IdWebsite = 561 --GGSIR

		IF (
				@IdWebsite = 288
				OR @IdWebsite = 398
				OR @IdWebsite = 395
				)
		BEGIN
			SELECT FP.IdFile
				,FP.IdFileType
				,CASE 
					WHEN FP.IdAccount = @GGSIR_IdPrimaryAccount
						AND FP.IdParentFile = 20
						THEN 10 -- GGSIR Documents showing as Company Documents
					ELSE FP.IdParentFile
					END AS IdParentFile
				,FP.IdAgent
				,@IdAccount
				,FP.IdAccountGroup
				,FP.FileName
				,FP.Url
				,DateCreated = FP.DateCreated
				,FP.Tag
				,Permissions_IdPermission = P.IdPermission
				,Permissions_Key = P.[Key]
				,Permissions_PermissionName = P.PermissionName
				,Permissions_Category = P.Category
			FROM dbo.File_Public FP
			LEFT JOIN File_Public_Permissions FPP ON FP.IdFile = FPP.IdFile
			LEFT JOIN Permissions P ON P.IdPermission = FPP.IdPermission
			WHERE (
					FP.IdAccount = @IdAccount
					OR FP.IdAccount = @GGSIR_IdPrimaryAccount
					OR IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
					)
				AND FP.IdAccountGroup = @IdAccountGroup
				AND FP.IdAgent = ISNULL(@IdAgent, '')
				AND FP.IdFileType = @IdFileType
				AND FP.Active = 'Y'
				AND FP.Tag = ISNULL(@Tag, FP.Tag)
			ORDER BY ---In the File_Public table the folder will not have URL, Files will have URL
				CASE 
					WHEN Url <> '' ---this case sort the files in Alphabetical order
						THEN FileName
					ELSE ''
					END ASC
				,CASE 
					WHEN Url = '' ---this case sort the folder in Alphabetical order
						THEN FileName
					ELSE ''
					END ASC
		END

		IF (@IdWebsite = 561)
		BEGIN
			SELECT FP.IdFile
				,FP.IdFileType
				,FP.IdParentFile
				,FP.IdAgent
				,@IdAccount
				,FP.IdAccountGroup
				,FP.FileName
				,FP.Url
				,DateCreated = FP.DateCreated
				,FP.Tag
				,Permissions_IdPermission = P.IdPermission
				,Permissions_Key = P.[Key]
				,Permissions_PermissionName = P.PermissionName
				,Permissions_Category = P.Category
			FROM dbo.File_Public FP
			LEFT JOIN File_Public_Permissions FPP ON FP.IdFile = FPP.IdFile
			LEFT JOIN Permissions P ON P.IdPermission = FPP.IdPermission
			WHERE (
					FP.IdAccount = @GGSIR_IdPrimaryAccount
					OR IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
					)
				AND FP.IdAccountGroup = @IdAccountGroup
				AND (
					ISNULL(FP.IdAgent, '') = ''
					OR FP.IdAgent = @IdAgent
					)
				AND FP.IdFileType = @IdFileType
				AND FP.IdParentFile <> 10 --limit to company folder only as FE disables vitual layer folder
				AND FP.Active = 'Y'
				AND FP.Tag = ISNULL(@Tag, Tag)
			ORDER BY ---In the File_Public table the folder will not have URL, Files will have URL
				CASE 
					WHEN Url <> '' ---this case sort the files in Alphabetical order
						THEN FileName
					ELSE ''
					END ASC
				,CASE 
					WHEN Url = '' ---this case sort the folder in Alphabetical order
						THEN FileName
					ELSE ''
					END ASC
		END
	END

	-- All Default Fallback
	SELECT FP.IdFile
		,FP.IdFileType
		,FP.IdParentFile
		,FP.IdAgent
		,FP.IdAccount
		,FP.IdAccountGroup
		,FP.FileName
		,FP.Url
		,DateCreated = FP.DateCreated
		,FP.Tag
		,Permissions_IdPermission = P.IdPermission
		,Permissions_Key = P.[Key]
		,Permissions_PermissionName = P.PermissionName
		,Permissions_Category = P.Category
	FROM dbo.File_Public FP
	LEFT JOIN File_Public_Permissions FPP ON FP.IdFile = FPP.IdFile
	LEFT JOIN Permissions P ON P.IdPermission = FPP.IdPermission
	WHERE (
			FP.IdAccount = @IdAccount
			OR FP.IdAccount = 0
			OR @IdAccount = 0
			OR IdAccountHierarchy LIKE @IdAccountHierarchy+'%'
			)
		AND FP.IdAccountGroup = @IdAccountGroup
		AND (
			(
				FP.IdAgent = ''
				AND ISNULL(@tag, '') <> 'template_studio'
				) -- https://workflow.gabriels.net/browse/CLM-2316 Manager Folder Access - Requested by BHHSNJ // Deprecated
			OR FP.IdAgent = ISNULL(@IdAgent, '')
			OR FP.Tag = 'agent_headshot'
			) --https://workflow.gabriels.net/browse/CLM-2316 to restrict manager folder access to agents
		AND FP.IdFileType = @IdFileType
		AND FP.Active = 'Y'
		AND FP.Tag = ISNULL(@Tag, FP.Tag)
		AND (
			@FilePermission = 0
			OR @FilePermission = FPP.IdPermission
			)
	ORDER BY DateCreated DESC
		/*
		ORDER BY ---In the File_Public table the folder will not have URL, Files will have URL
		CASE WHEN Url <> ''---this case sort the files in Alphabetical order
		THEN FileName ELSE '' END asc,
		CASE WHEN Url = ''---this case sort the folder in Alphabetical order
		THEN FileName ELSE '' END asc
		*/
END
GO

GRANT EXEC
	ON [dbo].usp_File_GetFiles
	TO [crm]