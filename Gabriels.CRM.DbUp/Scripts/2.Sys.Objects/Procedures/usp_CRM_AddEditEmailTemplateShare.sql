SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AddEditEmailTemplateShare') IS NOT NULL
	DROP PROCEDURE usp_CRM_AddEditEmailTemplateShare
GO

CREATE PROCEDURE [dbo].[usp_CRM_AddEditEmailTemplateShare] @IdAppUserContext INT
	,@IdTemplate INT
	,@EmailTemplateShare EmailTemplateShareTVP READONLY
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM EmailTemplateShare
			WHERE IdAppUserContext = @IdAppUserContext
				AND IdTemplate = @IdTemplate
			)
	BEGIN
		DELETE
		FROM EmailTemplateShare
		WHERE IdAppUserContext = @IdAppUserContext
			AND IdTemplate = @IdTemplate
	END

	INSERT INTO EmailTemplateShare (
		IdAppUserContext
		,IdTemplate
		,IdRegion
		,IdAccount
		,IdRole
		)
	SELECT @IdAppUserContext
		,@IdTemplate
		,IdRegion
		,IdAccount
		,IdRole
	FROM @EmailTemplateShare
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddEditEmailTemplateShare
	TO [crm]