SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_File_CreateFile] @IdFileType INT
	,@IdParentFile INT = 0
	,@FileName VARCHAR(500)
	,@Url VARCHAR(500)
	,@Tag VARCHAR(50) = ''
	,@IdAppUserContext INT
	,@IdListing VARCHAR(100) = NULL
AS
BEGIN
	DECLARE @IdAgent AS VARCHAR(50)
	DECLARE @IdAccount AS INT
	DECLARE @IdAccountGroup AS INT
		,@AccountHierarchy NVARCHAR(200)
		,@IdAppUser INT
		,@MyDocumentAccess BIT = 0
		,@IsShared BIT = 0

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE ''
			END
		,@AccountHierarchy = AccountHierarchy
		,@IdAppUser = IdAppUser
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF (
			@IdParentFile = 0
			AND @IdAccountGroup = 680
			)
	BEGIN
		SET @MyDocumentAccess = 1
	END

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)
	SET @IdParentFile = CASE 
			WHEN @IdParentFile = 0
				AND @IdAgent = ''
				AND @IdFileType IN (
					11
					,110
					)
				AND @IdAccount = 0
				AND @MyDocumentAccess = 0
				THEN 10
			WHEN @IdParentFile = 0
				AND @IdAgent = ''
				AND @IdFileType IN (
					11
					,110
					)
				AND @MyDocumentAccess = 0
				THEN 20
			WHEN @IdParentFile = 0
				AND @IdAgent <> ''
				AND @IdFileType IN (
					11
					,110
					)
				AND @MyDocumentAccess = 0
				THEN 30
			WHEN @IdParentFile = 0
				AND @MyDocumentAccess = 1
				THEN 0
			ELSE @IdParentFile
			END

	IF @IdAgent = ''
	BEGIN
		DECLARE @ShareAdminFiles BIT
			,@ShareAdminTemplateStudioFiles BIT
			,@ShareAdminChartFiles BIT
			,@ShareAgentHeadShots BIT
			,@ShareCompanyTagFiles BIT
			,@IdWebsite INT

		SELECT @IdWebsite = ClientIdWebsite
		FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM Configuration_Files
				WHERE IdWebsite = @IdWebsite
				)
		BEGIN
			SET @IdWebsite = 0
		END

		SELECT @ShareAdminFiles = ShareAdminFiles
			,@ShareAdminTemplateStudioFiles = ShareAdminTemplateStudioFiles
			,@ShareAdminChartFiles = ShareAdminChartFiles
			,@ShareAgentHeadShots = ShareAgentHeadShots
			,@ShareCompanyTagFiles = ShareCompanyTagFiles
		FROM Configuration_Files
		WHERE IdWebsite = @IdWebsite
			AND IdFileType = @IdFileType

		IF (
				@ShareAdminFiles = 1
				AND (
					ISNULL(@Tag, '') <> 'template_studio'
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
					ISNULL(@tag, '') = 'Company'
					AND @ShareCompanyTagFiles = 1
					)
				)
		BEGIN
			SET @IsShared = 1
		END
	END

	IF @IdAgent IS NOT NULL
	BEGIN
		INSERT INTO dbo.File_Public (
			IdParentFile
			,IdFileType
			,IdAccount
			,IdAccountGroup
			,IdAgent
			,FileName
			,Url
			,DateCreated
			,Tag
			,AccountHierarchy
			,IdListing
			,IdAppUserContext
			,IsShared
			)
		VALUES (
			@IdParentFile
			,@IdFileType
			,@IdAccount
			,-- IdAccount - int
			@IdAccountGroup
			,-- IdAccountGroup - int
			@IdAgent
			,@FileName
			,@Url
			,-- Url - varchar(500)
			GETDATE()
			,@Tag
			,@AccountHierarchy
			,@IdListing
			,@IdAppUserContext
			,@IsShared
			)

		SELECT IdFile
			,IdFileType
			,IdParentFile
			,FileName
			,Url
			,a.DateCreated
			,Tag
			,IdListing
			,b.FirstName + ' ' + b.LastName AS Uploader
		FROM dbo.File_Public a
		LEFT JOIN dbo.vw_AppUser_AppUserContexts b ON a.IdAppUserContext = b.IdAppUserContext
		WHERE IdFile = SCOPE_IDENTITY()
			AND a.Active = 'Y'
	END
END
GO

GRANT EXEC
	ON [dbo].usp_File_CreateFile
	TO [crm]