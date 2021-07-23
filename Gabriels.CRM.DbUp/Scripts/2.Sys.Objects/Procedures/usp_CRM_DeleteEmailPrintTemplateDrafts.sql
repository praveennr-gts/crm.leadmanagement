SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_DeleteEmailPrintTemplateDrafts] --10020,NULL,2
	@IdAppUserContext INT
	,@IdTemplate INT = NULL
	,@TemplateType INT
AS
BEGIN
	DECLARE @IdAppUser INT

	SELECT @IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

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