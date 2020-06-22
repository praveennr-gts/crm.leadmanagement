SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF  OBJECT_ID('usp_Utility_SaveMkAutomationRenderedTemplate') IS NOT NULL
	DROP PROCEDURE usp_Utility_SaveMkAutomationRenderedTemplate
GO

CREATE PROCEDURE [dbo].[usp_Utility_SaveMkAutomationRenderedTemplate] @IdMkListingAutomation INT
	,@IdTemplate INT
	,@TemplateRenderedContent NVARCHAR(MAX)
	,@PreviewImageUrl VARCHAR(500)
	,@TemplateType INT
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

	IF @TemplateType = 20
	BEGIN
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
			,IdEmailTemplate
			,TemplateType
			)
		SELECT @IdMkListingAutomation
			,@IdEmailTemplate
			,20

		SELECT @IdEmailTemplate AS IdGeneratedTemplate
	END

	IF @TemplateType = 10
	BEGIN
		EXEC @IdPrintTemplate = [usp_Listing_CreateListingDocument] @IdListing = @IdListing
			,@IdDocumentType = 10
			,@DocumentName = @Name
			,@IdAppuser = @IdAppUser

		INSERT INTO MkListingAutomation_Templates (
			IdMkListingAutomation
			,IdEmailTemplate
			,TemplateType
			)
		SELECT @IdMkListingAutomation
			,@IdPrintTemplate
			,10
			
		SELECT @IdPrintTemplate AS IdGeneratedTemplate
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_SaveMkAutomationRenderedTemplate
	TO [crm]