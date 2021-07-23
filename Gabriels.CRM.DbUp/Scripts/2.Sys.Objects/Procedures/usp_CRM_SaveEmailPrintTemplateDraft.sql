SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_SaveEmailPrintTemplateDraft] --10020,NULL,2,'Test Content','Test additional data'
	@IdAppUserContext INT
	,@IdTemplate INT = NULL
	,@TemplateType INT
	,@TemplateContent VARCHAR(max)
	,@AdditionalData VARCHAR(max) = NULL
AS
BEGIN
	DECLARE @TemplateName VARCHAR(300) = NULL
		,@IdAppUser INT

	SELECT @IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF @IdTemplate IS NOT NULL
		AND @TemplateType IN (
			2
			,4
			,7
			)
		SELECT @TemplateName = NAME
		FROM emailtemplate
		WHERE IdEmailTemplate = @IdTemplate

	IF @IdTemplate IS NOT NULL
		AND @TemplateType IN (
			0
			,1
			,3
			)
		SELECT @TemplateName = documentname
		FROM PrintDocuments
		WHERE IdDocument = @IdTemplate

	IF @TemplateName IS NULL
		AND @TemplateType IN (
			2
			,4
			,5
			,6
			,7
			)
		SET @TemplateName = 'New Email Template Draft'

	IF @TemplateName IS NULL
		AND @TemplateType IN (
			0
			,1
			,3
			)
		SET @TemplateName = 'New Print Template Draft'

	--EXEC [usp_CRM_DeleteTemplateDrafts] @IdAppUser,@IdTemplate,@TemplateType
	INSERT INTO EmailPrintTemplateDrafts (
		IdAppuser
		,IdTemplate
		,TemplateType
		,TemplateName
		,TemplateContent
		,AdditionalData
		)
	SELECT @IdAppUser
		,@IdTemplate
		,@TemplateType
		,@TemplateName
		,@TemplateContent
		,@AdditionalData
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveEmailPrintTemplateDraft
	TO [crm]