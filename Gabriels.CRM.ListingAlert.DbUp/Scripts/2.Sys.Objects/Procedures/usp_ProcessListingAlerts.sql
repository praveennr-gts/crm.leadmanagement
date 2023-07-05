SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE  [dbo].[usp_ProcessListingAlerts]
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
		,UnitAptId 
		,DecodePropertyType
		,SqFeetInteriorDisplay
		,SqFootAveragePrice
		,AddrNeighborhoodPrimary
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
		,UnitAptId 
		,DecodePropertyType
		,SqFeetInteriorDisplay
		,SqFootAveragePrice
		,AddrNeighborhoodPrimary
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
		,MatchListing
		,IdListing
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
		,MatchListing
		,IdListing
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
		,MatchListing
		,IdListing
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
		,b.MatchListing
		,b.IdListing
	FROM ListingAlerts b
	INNER JOIN Campaign_Leads cl ON b.IdCampaign = cl.IdCampaign
	INNER JOIN [ext].[vw_Lead] d ON cl.Idlead = d.IdLead
	INNER JOIN [ext].[vw_Contact] e ON d.IdContact = e.IdContact
	INNER JOIN [ext].[vw_ContactEmails] ce ON e.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN [ext].[vw_AppUser_AppUserContexts] c ON e.IdAccountGroup = c.IdAccountGroup
		AND e.IdAgent = c.IdAgent
		AND c.Active = 'Y'
		AND c.DefaultContext = 1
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
		AND ISNULL(b.IsAgentAlert, 0) = 0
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

	SELECT *
	INTO #RegionWebsites
	FROM (
		SELECT RegionIdWebsite
			,Idwebsite
		FROM ext.VW_Regions
		WHERE IdWebsite = 170
		
		UNION ALL
		
		SELECT 170
			,170
		) T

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
		,ContactIdagent
		,ContactAgentName
		,ContactAgentEmail
		,ContactAgentWebsite
		,CampaignCreatedBy
		,Frequency
		,SerializedFilters
		,SerializedSearchParameters
		,IsProcessed
		,MatchListing
		,IdListing
		)
	SELECT P.DateProcessed
		,P.IdCampaign
		,T1.RegionIdWebsite
		,P.WebsiteUrl
		,P.IdAccountGroup
		,P.IdAccount
		,P.IdContact
		,P.Idlead
		,P.ContactName
		,P.ContactEmail
		,P.ContactIdagent
		,P.ContactAgentName
		,P.ContactAgentEmail
		,P.ContactAgentWebsite
		,P.CampaignCreatedBy
		,P.Frequency
		,P.SerializedFilters
		,P.SerializedSearchParameters
		,P.IsProcessed
		,P.MatchListing
		,P.IdListing
	FROM Process_ListingAlert P
	INNER JOIN #RegionWebsites T1 ON 1 = 1
	INNER JOIN #RegionWebsites T2 ON T2.RegionIdWebsite = P.IdWebsite
	LEFT JOIN Process_ListingAlert TM ON P.IdCampaign = TM.IdCampaign
		AND T1.RegionIdWebsite = TM.IdWebsite
	WHERE TM.IdCampaign IS NULL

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
		,MatchListing
		,IdListing
		)
	SELECT DISTINCT DateProcessed = GETDATE()
		,IdCampaign = b.IdCampaign
		,IdWebsite = CASE 
			WHEN CW.RegionIdWebsite IS NOT NULL
				THEN CW.RegionIdWebsite
			ELSE f.ClientIdWebsite
			END
		,WebsiteUrl = CASE 
			WHEN b.IdAccountGroup = 526
				THEN 'www.elliman.com'
			ELSE g.WebsiteUrl
			END
		,IdAccountGroup = b.IdAccountGroup
		,IdAccount = f.IdAccount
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
		,b.MatchListing
		,b.IdListing
	FROM ListingAlerts b
	LEFT JOIN ext.vw_AppUser_AppUserContexts a ON a.IdAppUser = b.IdAppUser
		AND a.DefaultContext = 1
	LEFT JOIN [ext].[vw_Cache_ParentAccounts] f ON b.IdAccountGroup = f.IdAccountGroup
		AND f.IdAccount = CASE 
			WHEN b.IdAccount IS NULL
				THEN a.IdAccount
			ELSE b.IdAccount
			END
	LEFT JOIN dbo.vw_CMS_WebsiteURLsPerId g ON f.IdWebsite = g.IdWebsite
		AND g.IsDefault = 1
	LEFT JOIN CRM.dbo.Configuration_CorpRegionWebsiteMapping CW ON CW.CorpIdWebsite = f.ClientIdWebsite
	WHERE b.IdCampaignType = 10
		AND b.active = 1
		AND SerializedSearchParameters NOT LIKE '%d1p1:%'
		AND ISNULL(b.IsAgentAlert, 0) = 1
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
