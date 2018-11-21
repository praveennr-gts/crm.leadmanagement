SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteEmailTemplate') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteEmailTemplate
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteEmailTemplate] @IdEmailTemplate INT
AS
BEGIN
	UPDATE dbo.EmailTemplate
	SET Active = 'N'
	WHERE IdEmailTemplate = @IdEmailTemplate

	DELETE
	FROM EmailTemplate_Users
	WHERE IdEmailTemplate = @IdEmailTemplate
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteEmailTemplate
	TO [crm]