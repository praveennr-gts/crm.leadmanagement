SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetEmailTemplateShare') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetEmailTemplateShare
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetEmailTemplateShare] @IdAppUserContext INT
	,@IdTemplate INT
AS
BEGIN
	SELECT Id
		,IdRegion
		,IdOffice
		,IdRole
	FROM EmailTemplateShare
	WHERE IdAppUserContext = @IdAppUserContext
		AND IdTemplate = @IdTemplate
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetEmailTemplateShare
	TO [crm]