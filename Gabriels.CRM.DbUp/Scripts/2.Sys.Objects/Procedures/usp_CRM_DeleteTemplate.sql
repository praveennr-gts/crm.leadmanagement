
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteTemplate') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteTemplate
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteTemplate] @IdAppUserContext INT
	,@IdTemplate INT
AS
BEGIN
	DELETE 
	FROM Templates_TemplateTags
	WHERE IdTemplate = @IdTemplate

	DELETE
	FROM Templates
	WHERE IdTemplate = @IdTemplate
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteTemplate
	TO [crm]