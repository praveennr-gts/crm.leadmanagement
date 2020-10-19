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
	DELETE
	FROM EmailTemplateShare
	WHERE IdAppUserContext = @IdAppUserContext
		AND IdTemplate = @IdTemplate

	IF EXISTS (
			SELECT TOP 1 1
			FROM @EmailTemplateShare
			)
	BEGIN
		INSERT INTO EmailTemplateShare (
			IdAppUserContext
			,IdTemplate
			,IdRegion
			,IdAccount
			,IdRole
			)
		SELECT @IdAppUserContext
			,@IdTemplate
			,CASE 
				WHEN IdRegion = 0
					THEN NULL
				ELSE IdRegion
				END
			,CASE 
				WHEN IdAccount = 0
					THEN NULL
				ELSE IdAccount
				END
			,CASE 
				WHEN IdRole = 0
					THEN NULL
				ELSE IdRole
				END
		FROM @EmailTemplateShare
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddEditEmailTemplateShare
	TO [crm]