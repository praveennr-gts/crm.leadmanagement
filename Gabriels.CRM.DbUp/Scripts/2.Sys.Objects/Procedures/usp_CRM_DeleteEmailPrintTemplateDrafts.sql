SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_DeleteEmailPrintTemplateDrafts] --8696,NULL,2
	 @IdAppUser INT
	,@IdTemplate INT = NULL
	,@TemplateType INT
AS
BEGIN
	DELETE
	FROM EmailPrintTemplateDrafts
	WHERE IdAppUser = @IdAppUser
		AND (
			IdTemplate = @IdTemplate
			OR @IdTemplate IS NULL
			)
		AND TemplateType = @TemplateType
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteEmailPrintTemplateDrafts
	TO [crm]