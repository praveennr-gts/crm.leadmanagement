SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--DECLARE @IdTemplateTags IntTVP

--INSERT INTO @IdTemplateTags ([Value])
--SELECT 1

--EXEC [usp_CRM_AddTemplate] @IdAppUserContext = 10020, @Name = 'Template Test', @Content = 'Test', @DocumentMetaData = 'Test data', @ForPrint = 0, @ForEmail = 1, @IdTemplateTags = @IdTemplateTags


CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AddTemplate] @IdAppUserContext INT
	,@Name VARCHAR(200)
	,@Content VARCHAR(MAX)
	,@DocumentMetaData VARCHAR(MAX)
	,@ForPrint BIT = 0
	,@ForEmail BIT = 0
	,@IdTemplateTags IntTVP READONLY
AS
BEGIN
	DECLARE @IdAppUser INT
		,@IdWebsite INT
		,@IdTemplate INT
		,@IsTeamTemplate BIT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@AccountHierarchy NVARCHAR(300)
		,@IdAgent NVARCHAR(50)
		,@IdTemplateTag INT
		
	SELECT @IdTemplateTag = [value]
	FROM @IdTemplateTags
	WHERE ISNULL([value], '') <> ''

	SELECT @IdAppUser = a.IdAppUser
		,@IdWebsite = b.IdWebsite
		,@IdAccount = a.IdAccount
		,@IdAccountGroup = a.IdAccountGroup
		,@AccountHierarchy = a.AccountHierarchy
		,@IdAgent = CASE WHEN a.RecordType = 2 THEN a.IdAgent ELSE NULL END
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IsTeamTemplate = CASE 
			WHEN R.RoleName = 'Team'
				THEN 1
			ELSE 0
			END
	FROM AppUser_Context_Roles ACR
	INNER JOIN Roles R ON ACR.IdRole = R.IdRole
	WHERE ACR.IdAppUserContext = @IdAppUserContext

	INSERT INTO Templates (
		IdWebsite
		,NAME
		,Content
		,DocumentMetaData
		,DateCreated
		,DateUpdated
		,CreatedBy
		,UpdatedBy
		,ForPrint
		,ForEmail
		,ShouldGeneratePreviewImage
		,IsTeamTemplate
		,IdAccount
		,IdAccountGroup
		,AccountHierarchy
		,IdAgent
		,IsShared
		)
	SELECT @IdWebsite
		,ISNULL(@Name, '')
		,@Content
		,@DocumentMetaData
		,Getdate()
		,Getdate()
		,@IdAppUser
		,@IdAppUser
		,@ForPrint
		,@ForEmail
		,1
		,@IsTeamTemplate
		,@IdAccount
		,@IdAccountGroup
		,@AccountHierarchy
		,@IdAgent
		,0

	SET @IdTemplate = SCOPE_IDENTITY()

	INSERT INTO Templates_TemplateTags (
		IdTemplate
		,IdTemplateTag
		)
	SELECT @IdTemplate
		,[Value]
	FROM @IdTemplateTags
	WHERE ISNULL([value], '') <> ''
	
	EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUserContext = @IdAppUserContext
		,@IdTemplateTag = @IdTemplateTag
		,@IsAutoDraft = 1
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddTemplate
	TO [crm]