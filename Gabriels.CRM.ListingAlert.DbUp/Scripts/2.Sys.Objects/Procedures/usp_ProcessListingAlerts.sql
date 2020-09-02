SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_ProcessListingAlerts') IS NOT NULL
	DROP PROCEDURE usp_ProcessListingAlerts
GO

CREATE PROCEDURE [dbo].[usp_ProcessListingAlerts]
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @ScheduleType TINYINT

	IF (CAST(GETDATE() AS TIME) > '13:30:00.0000000')
		SET @ScheduleType = 2
	ELSE
		SET @ScheduleType = 1

	INSERT INTO Archive_ListingAlert_Data (
		DateAdded
		,IdCampaign
		,IdListing
		,Address
		,AddrCity
		,AddrStateAbbr
		,AddressFormatted
		,AddrZip
		,PropertyThumbnail
		,Photos
		,NameCountryISO3
		,OpenHouseDate
		,OpenHouseTime
		,Bedroom
		,BathsFull
		,BathsPartial
		,Price
		,CommentsShort
		,CommentsLong
		,PostedDaysAgo
		,CBSAName
		,AgentPhoto
		,AgentName
		,AgentTitle
		,AgentDesignation
		,AgentPhoneMobile
		,AgentPhonePrimary
		,AgentPhoneOffice
		,AgentEmail
		,AgentUrl
		,ListingType
		,ListingUrl
		,ListingTitle
		,Latitude
		,Longitude
		,AddressDisplay
		,ListingAlertType
		,DisplayAddress
		,AddrNeighborhood
		,Agent1Name
		,Agent1Email
		,Agent1PhoneMobile
		,Agent1PhoneOffice
		,Agent2Name
		,Agent2Email
		,Agent2PhoneMobile
		,Agent2PhoneOffice
		,Agent3Name
		,Agent3Email
		,Agent3PhoneMobile
		,Agent3PhoneOffice
		,Agent4Name
		,Agent4Email
		,Agent4PhoneMobile
		,Agent4PhoneOffice
		,Region
		)
	SELECT DateAdded
		,IdCampaign
		,IdListing
		,Address
		,AddrCity
		,AddrStateAbbr
		,AddressFormatted
		,AddrZip
		,PropertyThumbnail
		,Photos
		,NameCountryISO3
		,OpenHouseDate
		,OpenHouseTime
		,Bedroom
		,BathsFull
		,BathsPartial
		,Price
		,CommentsShort
		,CommentsLong
		,PostedDaysAgo
		,CBSAName
		,AgentPhoto
		,AgentName
		,AgentTitle
		,AgentDesignation
		,AgentPhoneMobile
		,AgentPhonePrimary
		,AgentPhoneOffice
		,AgentEmail
		,AgentUrl
		,ListingType
		,ListingUrl
		,ListingTitle
		,Latitude
		,Longitude
		,AddressDisplay
		,ListingAlertType
		,DisplayAddress
		,AddrNeighborhood
		,Agent1Name
		,Agent1Email
		,Agent1PhoneMobile
		,Agent1PhoneOffice
		,Agent2Name
		,Agent2Email
		,Agent2PhoneMobile
		,Agent2PhoneOffice
		,Agent3Name
		,Agent3Email
		,Agent3PhoneMobile
		,Agent3PhoneOffice
		,Agent4Name
		,Agent4Email
		,Agent4PhoneMobile
		,Agent4PhoneOffice
		,Region
	FROM ListingAlert_Data;

	TRUNCATE TABLE ListingAlert_Data;

	INSERT INTO Archive_Process_ListingAlert (
		DateProcessed
		,IdCampaign
		,IdWebsite
		,WebsiteUrl
		,IdAccountGroup
		,IdAccount
		,IdContact
		,Idlead
		,ContactName
		,ContactEmail
		,ContactIdAgent
		,ContactAgentName
		,ContactAgentEmail
		,ContactAgentWebsite
		,CampaignCreatedBy
		,Frequency
		,SerializedFilters
		,SerializedSearchParameters
		,IsProcessed
		)
	SELECT DateProcessed
		,IdCampaign
		,IdWebsite
		,WebsiteUrl
		,IdAccountGroup
		,IdAccount
		,IdContact
		,Idlead
		,ContactName
		,ContactEmail
		,ContactIdAgent
		,ContactAgentName
		,ContactAgentEmail
		,ContactAgentWebsite
		,CampaignCreatedBy
		,Frequency
		,SerializedFilters
		,SerializedSearchParameters
		,IsProcessed
	FROM Process_ListingAlert;

	TRUNCATE TABLE Process_ListingAlert;

	INSERT INTO Process_ListingAlert (
		DateProcessed
		,IdCampaign
		,IdWebsite
		,WebsiteUrl
		,IdAccountGroup
		,IdAccount
		,IdContact
		,Idlead
		,ContactName
		,ContactEmail
		,ContactIdAgent
		,ContactAgentName
		,ContactAgentEmail
		,ContactAgentWebsite
		,CampaignCreatedBy
		,Frequency
		,SerializedFilters
		,SerializedSearchParameters
		,IsProcessed
		)
	SELECT DateProcessed = GETDATE()
		,IdCampaign = b.IdCampaign
		,IdWebsite = f.ClientIdWebsite
		,WebsiteUrl = CASE 
			WHEN e.IdAccountGroup = 526
				THEN 'www.elliman.com'
			ELSE g.WebsiteUrl
			END
		,IdAccountGroup = e.IdAccountGroup
		,IdAccount = e.IdAccount
		,IdContact = e.IdContact
		,Idlead = d.IdLead
		,ContactName = e.FirstName + ' ' + e.LastName
		,ContactEmail = ce.Email
		,ContactIdAgent = e.IdAgent
		,ContactAgentName = CASE 
			WHEN c.RecordType = 2
				THEN c.FirstName + ' ' + c.LastName
			ELSE ''
			END
		,ContactAgentEmail = CASE 
			WHEN c.RecordType = 2
				AND ISNULL(c.ContactEmail, '') <> ''
				THEN c.ContactEmail
			WHEN c.RecordType = 2
				AND ISNULL(c.Email, '') <> ''
				THEN c.Email
			ELSE ''
			END
		,ContactAgentWebsite = CASE 
			WHEN c.RecordType = 2
				THEN c.ContactWebsite
			ELSE ''
			END
		,CampaignCreatedBy = b.CreatedBy
		,Frequency = Frequency
		,SerializedFilters = SerializedFilters
		,SerializedSearchParameters = SerializedSearchParameters
		,IsProcessed = 0
	FROM ListingAlerts b
	INNER JOIN [ext].[vw_Lead] d ON b.Idlead = d.IdLead
	INNER JOIN [ext].[vw_Contact] e ON d.IdContact = e.IdContact
	INNER JOIN [ext].[vw_ContactEmails] ce ON e.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN [ext].[vw_AppUser] c ON e.IdAccountGroup = c.IdAccountGroup
		AND e.IdAgent = c.IdRecord
		AND c.Active = 'Y'
	INNER JOIN [ext].[vw_Cache_ParentAccounts] f ON e.IdAccountGroup = f.IdAccountGroup
		AND e.IdAccount = f.IdAccount
	INNER JOIN dbo.vw_CMS_WebsiteURLsPerId g ON f.IdWebsite = g.IdWebsite
		AND g.IsDefault = 1
	LEFT JOIN [ext].[vw_Configuration_UnsubscribedEmails] H ON H.Email = ce.Email
		AND H.Idwebsite = f.idwebsite
		AND (
			ISNULL(H.IdAgent, '') = ''
			OR H.IdAgent = e.IdAgent
			)
	WHERE b.IdCampaignType = 10
		AND e.Active = 1
		AND e.SubscribedToEmails <> 0
		AND b.active = 1
		AND SerializedSearchParameters NOT LIKE '%d1p1:%'
		AND H.Email IS NULL
		AND b.Idlead > 0
		AND (
			(
				@ScheduleType = 1
				AND ISNULL(ScheduleType, 1) = 1
				)
			OR (
				@ScheduleType = 2
				AND ScheduleType = 2
				AND Frequency = 0
				)
			);

	INSERT INTO Process_ListingAlert (
		DateProcessed
		,IdCampaign
		,IdWebsite
		,WebsiteUrl
		,IdAccountGroup
		,IdAccount
		,IdContact
		,Idlead
		,ContactName
		,ContactEmail
		,ContactIdAgent
		,ContactAgentName
		,ContactAgentEmail
		,ContactAgentWebsite
		,CampaignCreatedBy
		,Frequency
		,SerializedFilters
		,SerializedSearchParameters
		,IsProcessed
		)
	SELECT DISTINCT DateProcessed = GETDATE()
		,IdCampaign = b.IdCampaign
		,IdWebsite = f.ClientIdWebsite
		,WebsiteUrl = CASE 
			WHEN e.IdAccountGroup = 526
				THEN 'www.elliman.com'
			ELSE g.WebsiteUrl
			END
		,IdAccountGroup = e.IdAccountGroup
		,IdAccount = e.IdAccount
		,IdContact = 0
		,IdLead = 0
		,ContactName = ''
		,ContactEmail = ''
		,ContactIdAgent = ''
		,ContactAgentName = ''
		,ContactAgentEmail = ''
		,ContactAgentWebsite = ''
		,CampaignCreatedBy = b.CreatedBy
		,Frequency = Frequency
		,SerializedFilters = SerializedFilters
		,SerializedSearchParameters = SerializedSearchParameters
		,IsProcessed = 0
	FROM ListingAlerts b
	INNER JOIN Campaign_Leads cl ON b.IdCampaign = cl.IdCampaign
	INNER JOIN [ext].[vw_Lead] d ON cl.Idlead = d.IdLead
	INNER JOIN [ext].[vw_Contact] e ON d.IdContact = e.IdContact
	INNER JOIN [ext].[vw_ContactEmails] ce ON e.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN [ext].[vw_AppUser] c ON e.IdAccountGroup = c.IdAccountGroup
		AND e.IdAgent = c.IdRecord
		AND c.Active = 'Y'
	INNER JOIN [ext].[vw_Cache_ParentAccounts] f ON e.IdAccountGroup = f.IdAccountGroup
		AND e.IdAccount = f.IdAccount
	INNER JOIN dbo.vw_CMS_WebsiteURLsPerId g ON f.IdWebsite = g.IdWebsite
		AND g.IsDefault = 1
	LEFT JOIN [ext].[vw_Configuration_UnsubscribedEmails] H ON H.Email = ce.Email
		AND H.IdWebsite = f.IdWebsite
		AND (
			ISNULL(H.IdAgent, '') = ''
			OR H.IdAgent = e.IdAgent
			)
	WHERE b.IdCampaignType = 10
		AND e.Active = 1
		AND e.SubscribedToEmails <> 0
		AND b.active = 1
		AND SerializedSearchParameters NOT LIKE '%d1p1:%'
		AND H.Email IS NULL
		AND ISNULL(b.Idlead, 0) = 0
		AND (
			(
				@ScheduleType = 1
				AND ISNULL(ScheduleType, 1) = 1
				)
			OR (
				@ScheduleType = 2
				AND ScheduleType = 2
				AND Frequency = 0
				)
			);
END
GO
GRANT EXEC
	ON [dbo].usp_ProcessListingAlerts
	TO [crm]