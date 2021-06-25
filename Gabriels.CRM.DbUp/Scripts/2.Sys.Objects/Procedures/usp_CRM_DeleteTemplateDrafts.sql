SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_DeleteTemplateDrafts] --10020,NULL,NULL,4,0
	@IdAppUserContext INT
	,@IdTemplateDraft INT = NULL
	,@IdTemplate INT = NULL
	,@IdTemplateTag INT
	,@IsAutoDraft BIT = 0
AS
BEGIN
	DECLARE @IdAppUser INT

	SELECT @IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF @IdTemplateDraft IS NOT NULL
	BEGIN
		DELETE
		FROM TemplateDrafts
		WHERE IdAppUser = @IdAppUser
			AND IdTemplateDraft = @IdTemplateDraft
	END
	ELSE
	BEGIN
		DELETE
		FROM TemplateDrafts
		WHERE IdAppUser = @IdAppUser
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
	ON [dbo].usp_CRM_DeleteTemplateDrafts
	TO [crm]