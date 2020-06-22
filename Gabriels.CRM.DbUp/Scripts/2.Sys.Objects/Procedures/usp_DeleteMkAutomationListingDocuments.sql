SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_DeleteMkAutomationListingDocuments') IS NOT NULL
	DROP PROCEDURE usp_DeleteMkAutomationListingDocuments
GO

CREATE PROCEDURE usp_DeleteMkAutomationListingDocuments @IdMkAutomationPackage INT
AS
BEGIN
	UPDATE PrintDocuments
	SET Active = 'N'
	WHERE IdDocument IN (
			SELECT IdEmailTemplate
			FROM MkListingAutomation_Templates
			WHERE TemplateType = 10
				AND IdMkListingAutomation = @IdMkAutomationPackage
			)

	UPDATE EmailTemplate
	SET Active = 'N'
	WHERE IdEmailTemplate IN (
			SELECT IdEmailTemplate
			FROM MkListingAutomation_Templates
			WHERE TemplateType = 20
				AND IdMkListingAutomation = @IdMkAutomationPackage
			)
END

GO

GRANT EXEC
	ON [dbo].usp_DeleteMkAutomationListingDocuments
	TO [crm]