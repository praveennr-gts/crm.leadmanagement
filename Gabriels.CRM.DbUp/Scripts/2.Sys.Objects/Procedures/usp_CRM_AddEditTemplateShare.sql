SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--DECLARE @TemplateShare ShareTVP
--INSERT INTO @TemplateShare([IdRegion],[IdAccount],[IdRole])
--SELECT '','','727'

--EXEC [usp_CRM_AddEditTemplateShare] @IdAppUserContext = 10020, @IdTemplate = 608, @TemplateShare = @TemplateShare

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AddEditTemplateShare] @IdAppUserContext INT
	,@IdTemplate INT
	,@TemplateShare ShareTVP READONLY
AS
BEGIN
	DELETE
	FROM TemplateShare
	WHERE IdAppUserContext = @IdAppUserContext
		AND IdTemplate = @IdTemplate

	IF EXISTS (
			SELECT TOP 1 1
			FROM @TemplateShare
			)
	BEGIN
		INSERT INTO TemplateShare (
			IdAppUserContext
			,[IdTemplate]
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
		FROM @TemplateShare
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AddEditTemplateShare
	TO [crm]