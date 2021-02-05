SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_RemoveInActiveClientData] @IdWebsite INT
AS
BEGIN
	DECLARE @IdAccountGroup INT

	SET @IdAccountGroup = 558

	DECLARE @IdAccounts TABLE (IdAccount INT)

	INSERT INTO @IdAccounts
	SELECT 1
	
	UNION
	
	SELECT 559
	
	UNION
	
	SELECT 560

	--union
	--select 82260
	--union
	--select 82261
	--union
	--select 82270
	--union
	--select 82317
	--union
	--select 82318
	SELECT @IdAccountGroup = IdAccountGroup
	FROM Cache_ParentAccounts
	WHERE IdWebsite = @IdWebsite

	INSERT INTO @IdAccounts
	SELECT IdAccount
	FROM Cache_ParentAccounts
	WHERE IdWebsite = @IdWebsite

	DELETE a
	FROM Contact_ExternalSync a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM Contact_Note a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM Contact_Users a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM ContactAddresses a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM ContactAddresses a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM ContactEmails a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM ContactFamilyMembers a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM ContactLifeStyle a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM ContactLocation a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM ContactPhones a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM BuyerPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM SellerPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM RenterPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM LandlordPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM SellerListingPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM RenterListingPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM LandlordListingPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM ContactSecondaryOwners a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM ContactTag a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM ContactTypes a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	INSERT INTO ContactChangeLogs (
		IdContact
		,Action
		,IsProcessed
		,Source
		,DateCreated
		)
	SELECT IdContact
		,'Delete'
		,0
		,'usp_CRM_RemoveInActiveClientData'
		,Getdate()
	FROM Contact
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)
		AND Active = 1

	UPDATE Contact
	SET Active = 0
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)
		AND Active = 1

	DELETE
	FROM Deal
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM DripMarketingWorkflowTask a
	INNER JOIN DripMarketingWorkflow b ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE
	FROM DripMarketingWorkflow
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM CampaignEmailImpressions a
	INNER JOIN Campaign b ON a.IdCampaign = b.IdCampaign
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM Campaign_MassEmail a
	INNER JOIN Campaign b ON a.IdCampaign = b.IdCampaign
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM Campaign_ListingSearch a
	INNER JOIN Campaign b ON a.IdCampaign = b.IdCampaign
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM CampaignEmail a
	INNER JOIN Campaign b ON a.IdCampaign = b.IdCampaign
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM Queue_DripEmail a
	INNER JOIN Campaign b ON a.IdCampaign = b.IdCampaign
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM Queue_DripEmail a
	INNER JOIN [vw_AppUser_AppUserContexts] b ON a.AuthenticationToken = b.AuthenticationToken
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE
	FROM SSO_XpressDocs_Office
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE
	FROM SSO_XpressDocs
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE
	FROM SpamEmails
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM ServiceProviderReview a
	INNER JOIN ServiceProvider b ON a.IdServiceProvider = b.IdServiceProvider
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE
	FROM ServiceProvider
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM SellerPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM SellerListingPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM RenterListingPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM RenterPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM LandlordPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM LandlordListingPreference a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM Listing_PrintDocuments a
	INNER JOIN PrintDocuments b ON a.IdPrintDocument = b.IdDocument
	INNER JOIN AppUser_Contexts c ON b.IdAppuser = c.IdAppUser
	WHERE c.IdAccountGroup = @IdAccountGroup
		AND c.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM PrintDocuments a
	INNER JOIN AppUser_Contexts b ON a.IdAppuser = b.IdAppUser
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE
	FROM Campaign
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM LeadActivity a
	INNER JOIN Lead b ON a.IdLead = b.IdLead
	INNER JOIN Contact c ON b.IdContact = c.IdContact
	WHERE c.IdAccountGroup = @IdAccountGroup
		AND c.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM LeadRecordAssociation a
	INNER JOIN Lead b ON a.IdLead = b.IdLead
	INNER JOIN Contact c ON b.IdContact = c.IdContact
	WHERE c.IdAccountGroup = @IdAccountGroup
		AND c.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM Lead a
	INNER JOIN Contact b ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM File_Public_Permissions a
	INNER JOIN File_Public b ON a.IdFile = b.IdFile
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE
	FROM File_Public
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE
	FROM File_Protected
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM FavoriteEmailTemplates a
	INNER JOIN EmailTemplate b ON a.IdEmailTemplate = b.IdEmailTemplate
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM EmailTemplate_Listings a
	INNER JOIN EmailTemplate b ON a.IdEmailTemplate = b.IdEmailTemplate
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM EmailTemplate_Users a
	INNER JOIN EmailTemplate b ON a.IdEmailTemplate = b.IdEmailTemplate
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE
	FROM EmailTemplate
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)
		AND IdEmailTemplateType IN (
			20
			,25
			)

	DELETE
	FROM Auxiliary_Agent
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM AppUser_ExchangeSync a
	INNER JOIN AppUser_Contexts b ON a.IdAppuser = b.IdAppUser
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	DELETE a
	FROM AppUser_GoogleSync a
	INNER JOIN AppUser_Contexts b ON a.IdAppuser = b.IdAppUser
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)

	UPDATE AppUser
	SET Active = 'N'
	FROM Appuser A
	INNER JOIN AppUser_Contexts b ON a.IdAppuser = b.IdAppUser
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND b.IdAccount IN (
			SELECT IdAccount
			FROM @IdAccounts
			)
END
GO

GRANT EXEC
	ON usp_CRM_RemoveInActiveClientData
	TO CRM
GO
