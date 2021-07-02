SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateTemplate] --10020,608,'Test update name','Test update content','test update metadata',0,1
	@IdAppUserContext INT
	,@IdTemplate INT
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
		,@IdTemplateTag INT

	SELECT @IdTemplateTag = [value]
	FROM @IdTemplateTags
	WHERE ISNULL([value], '') <> ''

	SELECT @IdAppUser = b.IdAppUser
		,@IdWebsite = c.IdWebsite
	FROM dbo.AppUser_Contexts b WITH (NOLOCK)
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE b.IdAppUserContext = @IdAppUserContext

	UPDATE Templates
	SET NAME = ISNULL(@Name, NAME)
		,Content = ISNULL(@Content, Content)
		,DocumentMetaData = ISNULL(@DocumentMetaData, DocumentMetaData)
		,DateUpdated = Getdate()
		,UpdatedBy = @IdAppUser
		,ForPrint = ISNULL(@ForPrint, ForPrint)
		,ForEmail = ISNULL(@ForEmail, ForEmail)
		,ShouldGeneratePreviewImage = 1
	WHERE IdTemplate = @IdTemplate

	DELETE
	FROM Templates_TemplateTags
	WHERE IdTemplate = @IdTemplate

	INSERT INTO Templates_TemplateTags (
		IdTemplate
		,IdTemplateTag
		)
	SELECT @IdTemplate
		,[Value]
	FROM @IdTemplateTags
	WHERE ISNULL([value], '') <> ''

	EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUserContext = @IdAppUserContext
		,@IdTemplate = @IdTemplate
		,@IdTemplateTag = @IdTemplateTag
		,@IsAutoDraft = 1
END
GO

GRANT EXECUTE
	ON [dbo].[usp_CRM_UpdateTemplate]
	TO [crm]