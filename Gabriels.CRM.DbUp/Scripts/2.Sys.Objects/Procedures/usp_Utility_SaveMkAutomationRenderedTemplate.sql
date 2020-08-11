SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_SaveMkAutomationRenderedTemplate') IS NOT NULL
	DROP PROCEDURE usp_Utility_SaveMkAutomationRenderedTemplate
GO

CREATE PROCEDURE [dbo].[usp_Utility_SaveMkAutomationRenderedTemplate] 
	@IdMkListingAutomation INT
	,@IdTemplate INT = NULL
	,@TemplateRenderedContent NVARCHAR(MAX) = NULL
	,@PreviewImageUrl VARCHAR(500) = NULL
	,@TemplateType VARCHAR(10)
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@Name VARCHAR(200)
		,@DefaultCC VARCHAR(200)
		,@DefaultBCC VARCHAR(200)
		,@Subject VARCHAR(200)
		,@Body VARCHAR(MAX)
		,@IdListing VARCHAR(200) = NULL
		,@IdAppuser INT = NULL
		,@IdWebsite INT
		,@IdEmailTemplate INT
		,@IdPrintTemplate INT

	SELECT @IdAgent = IdAgent
		,@IdWebsite = a.IdWebsite
		,@Name = 'Listing Marketing Automation ' + a.ListingAddressDisplay
		,@DefaultCC = b.CCEmailAddress
		,@DefaultBCC = b.BCCEmailAddress
		,@Subject = b.Subject + ' ' + a.ListingAddressDisplay
		,@IdListing = a.IdListing
	FROM MkListingAutomation a
	INNER JOIN Configuration_MkListingAutomation_Template b ON a.IdWebsite = b.IdWebsite
	WHERE IdMkListingAutomation = @IdMkListingAutomation

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountgroup, IdAccount)
		,@IdAccountGroup = IdAccountGroup
	FROM Cache_Agent
	WHERE IdWebsite = @IdWebsite
		AND IdAgent = @IdAgent

	SELECT @IdAppuser = IdAppuser
	FROM MkAutomation_Settings
	WHERE IdWebsite = @IdWebsite

	IF @TemplateType = 'Email'
	BEGIN
		SELECT @IdTemplate = IdTemplateEmail
		FROM MkAutomation_Settings
		WHERE IdWebsite = @IdWebsite

		EXEC @IdEmailTemplate = [usp_CRM_CreateEmailTemplates] @IdAccount = @IdAccount
			,@IdAccountGroup = @IdAccountGroup
			,@IdAgent = @IdAgent
			,@Name = @Name
			,@DefaultCC = @DefaultCC
			,@DefaultBCC = @DefaultBCC
			,@Subject = @Subject
			,@Body = @TemplateRenderedContent
			,@IdEmailTemplateType = 25
			,@IdEmailTemplateGroup = 0
			,@IdListing = @IdListing
			,@useTemplateStudio = 'N'
			,@IdAppuser = @IdAppUser
			,@PreviewImageUrl = @PreviewImageUrl
			,@ReturnResult = 0

		INSERT INTO MkListingAutomation_Templates (
			IdMkListingAutomation
			,IdTemplate
			,TemplateType
			,IdBaseTemplate
			)
		SELECT @IdMkListingAutomation
			,@IdEmailTemplate
			,20
			,@IdTemplate

		SELECT @IdEmailTemplate AS IdGeneratedTemplate
	END

	IF @TemplateType = 'Print'
	BEGIN
		SELECT @IdTemplate = IdTemplate
		FROM MkAutomation_PrintTemplates
		WHERE IdWebsite = @IdWebsite

		EXEC @IdPrintTemplate = [usp_Listing_CreateListingDocument] @IdListing = @IdListing
			,@IdDocumentType = 10
			,@DocumentName = @Name
			,@IdAppuser = @IdAppUser
			,@ReturnResult = 0
			,@IdDocumentTemplate = @IdTemplate

		INSERT INTO MkListingAutomation_Templates (
			IdMkListingAutomation
			,IdTemplate
			,TemplateType
			,IdBaseTemplate
			)
		SELECT @IdMkListingAutomation
			,@IdPrintTemplate
			,10
			,@IdTemplate

		SELECT @IdPrintTemplate AS IdGeneratedTemplate
	END
END
GO
GRANT EXEC
	ON [dbo].usp_Utility_SaveMkAutomationRenderedTemplate
	TO [crm]