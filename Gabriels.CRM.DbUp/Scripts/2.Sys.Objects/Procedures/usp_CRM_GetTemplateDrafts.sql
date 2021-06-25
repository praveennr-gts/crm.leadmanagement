SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetTemplateDrafts]  --10020,NULL,4,NULL,0
	@IdAppUserContext INT
	,@IdTemplate INT = NULL
	,@IdTemplateTag INT
	,@IdTemplateDraft INT = NULL
	,@IsAutoDraft BIT = 0
AS
BEGIN
	DECLARE @IdAppUser INT

	SELECT @IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF @IdTemplateDraft IS NOT NULL
	BEGIN
		SELECT IdTemplateDraft
			,IdTemplate
			,IdTemplateTag
			,TemplateName
			,TemplateContent
			,DocumentMetaData
			,LastSavedDate
			,IsAutoDraft
		FROM TemplateDrafts
		WHERE IdAppuser = @IdAppUser
			AND IdTemplateDraft = @IdTemplateDraft
	END
	ELSE
	BEGIN
		SELECT IdTemplateDraft
			,IdTemplate
			,IdTemplateTag
			,TemplateName
			,TemplateContent
			,DocumentMetaData
			,LastSavedDate
			,IsAutoDraft
		FROM TemplateDrafts
		WHERE IdAppuser = @IdAppUser
			AND (
				IdTemplate = @IdTemplate
				OR @IdTemplate IS NULL
				)
			AND IdTemplateTag = @IdTemplateTag
			AND IsAutoDraft = @IsAutoDraft
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetTemplateDrafts
	TO [crm]