SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

--EXEC [usp_CRM_DeleteTemplate] @IdAppUserContext = 10020, @IdTemplate = 608

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_DeleteTemplate] @IdAppUserContext INT
	,@IdTemplate INT
AS
BEGIN

	DELETE
	FROM Templates_TemplateTags
	WHERE IdTemplate = @IdTemplate
	
	DELETE
	FROM Templates
	WHERE IdTemplate = @IdTemplate

	DELETE
	FROM [TemplateShare]
	WHERE IdTemplate = @IdTemplate

	DELETE
	FROM [Template_Users]
	WHERE IdTemplate = @IdTemplate
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteTemplate
	TO [crm]

	