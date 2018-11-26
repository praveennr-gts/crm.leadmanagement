SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_EnableCrossMarketingSettingForTemplates') IS NOT NULL
	DROP PROCEDURE usp_CRM_EnableCrossMarketingSettingForTemplates
GO

CREATE PROCEDURE usp_CRM_EnableCrossMarketingSettingForTemplates @IdAppUserContext INT
	,@IdTemplates INTTVP READONLY
AS
BEGIN
	DECLARE @CrossMarketingIdTag INT

	SELECT @CrossMarketingIdTag = IdTemplateTag
	FROM TemplatesTags WITH (NOLOCK)
	WHERE NAME = 'Cross Marketing'

	IF dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'set-cross-marketing-templates') = 1
	BEGIN
		DELETE
		FROM Templates_TemplateTags
		WHERE IdTemplateTag = @CrossMarketingIdTag
			AND IdTemplate IN (
				SELECT [value]
				FROM @IdTemplates
				)

		INSERT INTO Templates_TemplateTags (
			IdTemplateTag
			,IdTemplate
			)
		SELECT @CrossMarketingIdTag
			,[value]
		FROM @IdTemplates
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EnableCrossMarketingSettingForTemplates
	TO [crm]