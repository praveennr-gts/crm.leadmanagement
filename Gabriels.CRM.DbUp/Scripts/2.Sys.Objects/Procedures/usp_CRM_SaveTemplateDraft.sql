SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SaveTemplateDraft] --10020,NULL,4,'Test Content','Test Meta Data',NULL,NULL,0 
	@IdAppUserContext INT
	,@IdTemplate INT = NULL
	,@IdTemplateTag INT
	,@TemplateContent VARCHAR(MAX)
	,@DocumentMetaData VARCHAR(MAX) = NULL
	,@IdTemplateDraft INT = NULL
	,@TemplateName VARCHAR(300) = NULL
	,@IsAutoDraft BIT = 0
AS
BEGIN
	DECLARE @IdAppUser INT

	SELECT @IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF @IdTemplate IS NOT NULL
		AND @TemplateName IS NULL
		AND @IdTemplateDraft IS NULL
	BEGIN
		SELECT @TemplateName = NAME
		FROM Templates
		WHERE IdTemplate = @IdTemplate
	END

	IF @TemplateName IS NULL
		AND @IdTemplateDraft IS NULL
	BEGIN
		SELECT @TemplateName = NAME + ' Template Draft'
		FROM TemplatesTags
		WHERE IdTemplateTag = @IdTemplateTag
	END

	IF @IdTemplateDraft IS NOT NULL
	BEGIN
		UPDATE TemplateDrafts
		SET TemplateContent = ISNULL(@TemplateContent, TemplateContent)
			,DocumentMetaData = ISNULL(@DocumentMetaData, DocumentMetaData)
			,TemplateName = ISNULL(@TemplateName, TemplateName)
		WHERE IdTemplateDraft = @IdTemplateDraft
			AND IdAppuser = @IdAppUser
	END
	ELSE
	BEGIN
		INSERT INTO TemplateDrafts (
			IdAppuser
			,IdTemplate
			,IdTemplateTag
			,TemplateName
			,TemplateContent
			,DocumentMetaData
			,IsAutoDraft
			)
		SELECT @IdAppUser
			,@IdTemplate
			,@IdTemplateTag
			,@TemplateName
			,@TemplateContent
			,@DocumentMetaData
			,@IsAutoDraft
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveTemplateDraft
	TO [crm]