SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetEmailPrintTemplateDrafts] --10020,NULL,2,0
	@IdAppUserContext INT
	,@IdTemplate INT = NULL
	,@TemplateType INT
	,@IncludeTemplateContent BIT = 0
AS
BEGIN
	DECLARE @IdAppUser INT

	SELECT @IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT IdTemplate
		,TemplateType
		,TemplateName
		,CASE 
			WHEN @IncludeTemplateContent = 0
				THEN ''
			ELSE TemplateContent
			END AS 'TemplateContent'
		,AdditionalData
		,LastSavedDate
	FROM EmailPrintTemplateDrafts
	WHERE IdAppuser = @IdAppUser
		AND (
			IdTemplate = @IdTemplate
			OR @IdTemplate IS NULL
			)
		AND TemplateType = @TemplateType
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEmailPrintTemplateDrafts
	TO [crm]