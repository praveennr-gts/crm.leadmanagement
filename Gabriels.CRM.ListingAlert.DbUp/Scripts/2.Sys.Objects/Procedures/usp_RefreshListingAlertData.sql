SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_RefreshListingAlertData]
AS
BEGIN
	SELECT *
	INTO #ListingAlert_Data
	FROM ListingAlert_Data
	WHERE 1 = 0;

	INSERT INTO #ListingAlert_Data (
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
		)
	SELECT DISTINCT DateAdded = GETDATE()
		,IdCampaign = SubscriptionId
		,IdListing = ListingId
		,Address = Address
		,AddrCity = AddrCity
		,AddrStateAbbr = AddrStateAbbr
		,AddressFormatted = AddressFormatted
		,AddrZip = AddrZip
		,PropertyThumbnail = PropertyThumbnail
		,Photos = LPhotoURL
		,NameCountryISO3 = CountryAbbr
		,OpenHouseDate = OhDate1
		,OpenHouseTime = OhTime1
		,Bedroom = BedRooms
		,BathsFull = BathRooms
		,BathsPartial = BathsPartial
		,Price = Price
		,CommentsShort = CommentsShort
		,CommentsLong = CommentsLong
		,PostedDaysAgo = DaysOnMarket
		,CBSAName = CBSAName
		,AgentPhoto = AgentPhoto
		,AgentName = AgentName
		,AgentTitle = AgentTitle
		,AgentDesignation = AgentDesignation
		,AgentPhoneMobile = AgentPhoneMobile
		,AgentPhonePrimary = AgentPhonePrimary
		,AgentPhoneOffice = AgentPhoneOffice
		,AgentEmail1 = AgentEmail1
		,ListingType = CASE 
			WHEN RoS = 'S'
				THEN 'Sales'
			WHEN RoS = 'R'
				THEN 'Rental'
			ELSE ''
			END
		,ListingUrl = DetailsUrl
		,ListingTitle = ISNULL(Address, '') + ISNULL(', ' + AddrCity, '') + ISNULL(', ' + AddrStateAbbr, '') + ISNULL(', ' + AddrZip, '')
		,Latitude = Latitude
		,Longitude = Longitude
		,AddressDisplay = STUFF(COALESCE(', ' + NULLIF(Address, ''), '') + COALESCE(', ' + NULLIF(AddrCity, ''), '') + COALESCE(', ' + NULLIF(AddrState, ''), '') + COALESCE(', ' + NULLIF(AddrZip, ''), ''), 1, 1, '')
		,ListingAlertType = ListingType
		,DisplayAddress = DisplayAddress
		,AddrNeighborhood = AddrNeighborhood
		,Agent1Name = a.Agent1Name
		,Agent1Email = a.Agent1Email
		,Agent1PhoneMobile = a.Agent1PhoneMobile
		,Agent1PhoneOffice = a.Agent1PhoneOffice
		,Agent2Name = a.Agent2Name
		,Agent2Email = a.Agent2Email
		,Agent2PhoneMobile = a.Agent2PhoneMobile
		,Agent2PhoneOffice = a.Agent2PhoneOffice
		,Agent3Name = a.Agent3Name
		,Agent3Email = a.Agent3Email
		,Agent3PhoneMobile = a.Agent3PhoneMobile
		,Agent3PhoneOffice = a.Agent3PhoneOffice
		,Agent4Name = a.Agent4Name
		,Agent4Email = a.Agent4Email
		,Agent4PhoneMobile = a.Agent4PhoneMobile
		,Agent4PhoneOffice = a.Agent4PhoneOffice
	FROM [ext].[vw_NSCurrentNotifications_SaveSearches_Daily_V2] a
	INNER JOIN Process_ListingAlert b ON a.SubscriptionId = b.IdCampaign
		AND b.Frequency = 0
	
	UNION
	
	SELECT DISTINCT DateAdded = GETDATE()
		,IdCampaign = SubscriptionId
		,IdListing = ListingId
		,Address = Address
		,AddrCity = AddrCity
		,AddrStateAbbr = AddrStateAbbr
		,AddressFormatted = AddressFormatted
		,AddrZip = AddrZip
		,PropertyThumbnail = PropertyThumbnail
		,Photos = LPhotoURL
		,NameCountryISO3 = CountryAbbr
		,OpenHouseDate = OhDate1
		,OpenHouseTime = OhTime1
		,Bedroom = BedRooms
		,BathsFull = BathRooms
		,BathsPartial = BathsPartial
		,Price = Price
		,CommentsShort = CommentsShort
		,CommentsLong = CommentsLong
		,PostedDaysAgo = DaysOnMarket
		,CBSAName = CBSAName
		,AgentPhoto = AgentPhoto
		,AgentName = AgentName
		,AgentTitle = AgentTitle
		,AgentDesignation = AgentDesignation
		,AgentPhoneMobile = AgentPhoneMobile
		,AgentPhonePrimary = AgentPhonePrimary
		,AgentPhoneOffice = AgentPhoneOffice
		,AgentEmail1 = AgentEmail1
		,ListingType = CASE 
			WHEN RoS = 'S'
				THEN 'Sales'
			WHEN RoS = 'R'
				THEN 'Rental'
			ELSE ''
			END
		,ListingUrl = DetailsUrl
		,ListingTitle = ISNULL(Address, '') + ISNULL(', ' + AddrCity, '') + ISNULL(', ' + AddrStateAbbr, '') + ISNULL(', ' + AddrZip, '')
		,Latitude = Latitude
		,Longitude = Longitude
		,AddressDisplay = STUFF(COALESCE(', ' + NULLIF(Address, ''), '') + COALESCE(', ' + NULLIF(AddrCity, ''), '') + COALESCE(', ' + NULLIF(AddrState, ''), '') + COALESCE(', ' + NULLIF(AddrZip, ''), ''), 1, 1, '')
		,ListingAlertType = ListingType
		,DisplayAddress = DisplayAddress
		,AddrNeighborhood = AddrNeighborhood
		,Agent1Name = a.Agent1Name
		,Agent1Email = a.Agent1Email
		,Agent1PhoneMobile = a.Agent1PhoneMobile
		,Agent1PhoneOffice = a.Agent1PhoneOffice
		,Agent2Name = a.Agent2Name
		,Agent2Email = a.Agent2Email
		,Agent2PhoneMobile = a.Agent2PhoneMobile
		,Agent2PhoneOffice = a.Agent2PhoneOffice
		,Agent3Name = a.Agent3Name
		,Agent3Email = a.Agent3Email
		,Agent3PhoneMobile = a.Agent3PhoneMobile
		,Agent3PhoneOffice = a.Agent3PhoneOffice
		,Agent4Name = a.Agent4Name
		,Agent4Email = a.Agent4Email
		,Agent4PhoneMobile = a.Agent4PhoneMobile
		,Agent4PhoneOffice = a.Agent4PhoneOffice
	FROM [ext].[vw_NSCurrentNotifications_SaveSearches_Weekly_V2] a
	INNER JOIN Process_ListingAlert b ON a.SubscriptionId = b.IdCampaign
		AND b.Frequency = 1
	
	UNION
	
	SELECT DISTINCT DateAdded = GETDATE()
		,IdCampaign = SubscriptionId
		,IdListing = ListingId
		,Address = Address
		,AddrCity = AddrCity
		,AddrStateAbbr = AddrStateAbbr
		,AddressFormatted = AddressFormatted
		,AddrZip = AddrZip
		,PropertyThumbnail = PropertyThumbnail
		,Photos = LPhotoURL
		,NameCountryISO3 = CountryAbbr
		,OpenHouseDate = OhDate1
		,OpenHouseTime = OhTime1
		,Bedroom = BedRooms
		,BathsFull = BathRooms
		,BathsPartial = BathsPartial
		,Price = Price
		,CommentsShort = CommentsShort
		,CommentsLong = CommentsLong
		,PostedDaysAgo = DaysOnMarket
		,CBSAName = CBSAName
		,AgentPhoto = AgentPhoto
		,AgentName = AgentName
		,AgentTitle = AgentTitle
		,AgentDesignation = AgentDesignation
		,AgentPhoneMobile = AgentPhoneMobile
		,AgentPhonePrimary = AgentPhonePrimary
		,AgentPhoneOffice = AgentPhoneOffice
		,AgentEmail1 = AgentEmail1
		,ListingType = CASE 
			WHEN RoS = 'S'
				THEN 'Sales'
			WHEN RoS = 'R'
				THEN 'Rental'
			ELSE ''
			END
		,ListingUrl = DetailsUrl
		,ListingTitle = ISNULL(Address, '') + ISNULL(', ' + AddrCity, '') + ISNULL(', ' + AddrStateAbbr, '') + ISNULL(', ' + AddrZip, '')
		,Latitude = Latitude
		,Longitude = Longitude
		,AddressDisplay = STUFF(COALESCE(', ' + NULLIF(Address, ''), '') + COALESCE(', ' + NULLIF(AddrCity, ''), '') + COALESCE(', ' + NULLIF(AddrState, ''), '') + COALESCE(', ' + NULLIF(AddrZip, ''), ''), 1, 1, '')
		,ListingAlertType = ListingType
		,DisplayAddress = DisplayAddress
		,AddrNeighborhood = AddrNeighborhood
		,Agent1Name = a.Agent1Name
		,Agent1Email = a.Agent1Email
		,Agent1PhoneMobile = a.Agent1PhoneMobile
		,Agent1PhoneOffice = a.Agent1PhoneOffice
		,Agent2Name = a.Agent2Name
		,Agent2Email = a.Agent2Email
		,Agent2PhoneMobile = a.Agent2PhoneMobile
		,Agent2PhoneOffice = a.Agent2PhoneOffice
		,Agent3Name = a.Agent3Name
		,Agent3Email = a.Agent3Email
		,Agent3PhoneMobile = a.Agent3PhoneMobile
		,Agent3PhoneOffice = a.Agent3PhoneOffice
		,Agent4Name = a.Agent4Name
		,Agent4Email = a.Agent4Email
		,Agent4PhoneMobile = a.Agent4PhoneMobile
		,Agent4PhoneOffice = a.Agent4PhoneOffice
	FROM [ext].[vw_NSCurrentNotifications_SaveSearches_Monthly_V2] a
	INNER JOIN Process_ListingAlert b ON a.SubscriptionId = b.IdCampaign
		AND b.Frequency = 2

	INSERT INTO ListingAlert_Data (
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
		,ListingType
		,ListingUrl
		,ListingTitle
		,AgentUrl
		,Latitude
		,Longitude
		,AgentAddressHTML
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
		)
	SELECT DISTINCT DateAdded = GETDATE()
		,IdCampaign = a.IdCampaign
		,IdListing = IdListing
		,Address = Address
		,AddrCity = AddrCity
		,AddrStateAbbr = AddrStateAbbr
		,AddressFormatted = AddressFormatted
		,AddrZip = AddrZip
		,PropertyThumbnail = PropertyThumbnail
		,Photos = Photos
		,NameCountryISO3 = NameCountryISO3
		,OpenHouseDate = OpenHouseDate
		,OpenHouseTime = OpenHouseTime
		,Bedroom = Bedroom
		,BathsFull = BathsFull
		,BathsPartial = BathsPartial
		,Price = Price
		,CommentsShort = CommentsShort
		,CommentsLong = CommentsLong
		,PostedDaysAgo = PostedDaysAgo
		,CBSAName = CBSAName
		,AgentPhoto = COALESCE(d.AgentPhoto, e.BrokerPhoto, f.AccountLogo, '')
		,AgentName = ISNULL(d.AgentNameFirst + ' ' + d.AgentNameLast, f.AccountName)
		,AgentTitle = d.AgentTitle
		,AgentDesignation = CASE 
			WHEN b.IdAccountGroup = 10
				AND b.IdAccount = 724
				THEN 'REALTOR Associate'
			ELSE d.AgentDesignation
			END
		,AgentPhoneMobile = COALESCE(d.AgentPhoneMobile, d.AgentPhonePrimary, f.PrimaryContactPhone1, f.PrimaryContactPhone2, '')
		,AgentPhonePrimary = COALESCE(d.AgentPhonePrimary, d.AgentPhoneMobile, f.PrimaryContactPhone1, f.PrimaryContactPhone2, '')
		,AgentPhoneOffice = COALESCE(d.AgentPhoneOffice, f.PrimaryContactPhone1, f.PrimaryContactPhone2, '')
		,AgentEmail = ISNULL(d.AgentEmail, f.PrimaryContactEmail)
		,ListingType = ListingType
		,ListingUrl = CASE 
			WHEN c.IdAccountGroup = 279
				AND ISNULL(d.IdAgent, '') <> ''
				AND IdListing LIKE '279-l-2106%'
				THEN ListingUrl + '?idagent=279-a-' + d.IdAgent
			ELSE ListingUrl
			END
		,ListingTitle = ListingTitle
		,AgentUrl = CASE 
			WHEN d.IdAgent IS NULL
				THEN 'http://' + b.websiteurl
			ELSE (
					CASE 
						WHEN d.AgentUrl LIKE '%http://%'
							THEN d.AgentUrl
						ELSE 'http://' + b.websiteurl + '/associate/' + CONVERT(VARCHAR, b.IdWebsite) + '-a-' + d.IdAgent
						END
					)
			END
		,Latitude = Latitude
		,Longitude = Longitude
		,AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(CI.AccountAddress1 + ' ', '') + ISNULL(CI.AccountAddress2 + ' ', '') + dbo.InitCap(ISNULL(CI.AccountAddressCity + ', ', '')) + ISNULL(CI.AccountAddressState + ' ', ' ') + ISNULL(CI.AccountAddressZip, ''), ', ,', ','), ',.', '.'), '  ', ' ')
		,AddressDisplay = AddressDisplay
		,ListingAlertType = ListingAlertType
		,DisplayAddress = DisplayAddress
		,AddrNeighborhood = AddrNeighborhood
		,Agent1Name = a.Agent1Name
		,Agent1Email = a.Agent1Email
		,Agent1PhoneMobile = a.Agent1PhoneMobile
		,Agent1PhoneOffice = a.Agent1PhoneOffice
		,Agent2Name = a.Agent2Name
		,Agent2Email = a.Agent2Email
		,Agent2PhoneMobile = a.Agent2PhoneMobile
		,Agent2PhoneOffice = a.Agent2PhoneOffice
		,Agent3Name = a.Agent3Name
		,Agent3Email = a.Agent3Email
		,Agent3PhoneMobile = a.Agent3PhoneMobile
		,Agent3PhoneOffice = a.Agent3PhoneOffice
		,Agent4Name = a.Agent4Name
		,Agent4Email = a.Agent4Email
		,Agent4PhoneMobile = a.Agent4PhoneMobile
		,Agent4PhoneOffice = a.Agent4PhoneOffice
	FROM #ListingAlert_Data a
	INNER JOIN Process_ListingAlert b ON a.IdCampaign = b.IdCampaign
	INNER JOIN ListingAlerts la ON b.IdCampaign = la.IdCampaign
	INNER JOIN [ext].[vw_Contact] c ON b.IdContact = c.IdContact
	LEFT JOIN [ext].[vw_Cache_Agent] d ON c.IdAgent = d.IdAgent
		AND b.IdWebsite = d.IdWebsite
	INNER JOIN [ext].[vw_Configuration_Feature] e ON (
			b.IdAccount = e.IdAccount
			OR e.IdAccount = 0
			)
		AND b.IdAccountGroup = e.IdAccountGroup
	INNER JOIN [ext].[vw_Cache_ParentAccounts] f ON b.IdAccount = f.IdAccount
		AND b.IdAccountGroup = e.IdAccountGroup
		AND (
			b.IdWebsite = f.IdWebsite
			OR b.IdWebsite = f.ClientIdWebsite
			)
	LEFT JOIN [ext].[vw_Cache_Agent_ContactInfo] CI ON c.IdAgent = CI.IdAgent
		AND b.Idwebsite = CI.IdWebsite
	WHERE ISNULL(la.Idlead, 0) > 0

	INSERT INTO ListingAlert_Data (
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
		,ListingType
		,ListingUrl
		,ListingTitle
		,AgentUrl
		,Latitude
		,Longitude
		,AgentAddressHTML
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
		)
	SELECT DISTINCT DateAdded = GETDATE()
		,IdCampaign = a.IdCampaign
		,IdListing = IdListing
		,Address = Address
		,AddrCity = AddrCity
		,AddrStateAbbr = AddrStateAbbr
		,AddressFormatted = AddressFormatted
		,AddrZip = AddrZip
		,PropertyThumbnail = PropertyThumbnail
		,Photos = Photos
		,NameCountryISO3 = NameCountryISO3
		,OpenHouseDate = OpenHouseDate
		,OpenHouseTime = OpenHouseTime
		,Bedroom = Bedroom
		,BathsFull = BathsFull
		,BathsPartial = BathsPartial
		,Price = Price
		,CommentsShort = CommentsShort
		,CommentsLong = CommentsLong
		,PostedDaysAgo = PostedDaysAgo
		,CBSAName = CBSAName
		,AgentPhoto = COALESCE(d.AgentPhoto, e.BrokerPhoto, f.AccountLogo, '')
		,AgentName = ISNULL(d.AgentNameFirst + ' ' + d.AgentNameLast, f.AccountName)
		,AgentTitle = d.AgentTitle
		,AgentDesignation = CASE 
			WHEN b.IdAccountGroup = 10
				AND b.IdAccount = 724
				THEN 'REALTOR Associate'
			ELSE d.AgentDesignation
			END
		,AgentPhoneMobile = COALESCE(d.AgentPhoneMobile, d.AgentPhonePrimary, f.PrimaryContactPhone1, f.PrimaryContactPhone2, '')
		,AgentPhonePrimary = COALESCE(d.AgentPhonePrimary, d.AgentPhoneMobile, f.PrimaryContactPhone1, f.PrimaryContactPhone2, '')
		,AgentPhoneOffice = COALESCE(d.AgentPhoneOffice, f.PrimaryContactPhone1, f.PrimaryContactPhone2, '')
		,AgentEmail = ISNULL(d.AgentEmail, f.PrimaryContactEmail)
		,ListingType = ListingType
		,ListingUrl = CASE 
			WHEN la.IdAccountGroup = 279
				AND ISNULL(d.IdAgent, '') <> ''
				AND IdListing LIKE '279-l-2106%'
				THEN ListingUrl + '?idagent=279-a-' + d.IdAgent
			ELSE ListingUrl
			END
		,ListingTitle = ListingTitle
		,AgentUrl = CASE 
			WHEN d.IdAgent IS NULL
				THEN 'http://' + b.websiteurl
			ELSE (
					CASE 
						WHEN d.AgentUrl LIKE '%http://%'
							THEN d.AgentUrl
						ELSE 'http://' + b.websiteurl + '/associate/' + CONVERT(VARCHAR, b.IdWebsite) + '-a-' + d.IdAgent
						END
					)
			END
		,Latitude = Latitude
		,Longitude = Longitude
		,AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(CI.AccountAddress1 + ' ', '') + ISNULL(CI.AccountAddress2 + ' ', '') + dbo.InitCap(ISNULL(CI.AccountAddressCity + ', ', '')) + ISNULL(CI.AccountAddressState + ' ', ' ') + ISNULL(CI.AccountAddressZip, ''), ', ,', ','), ',.', '.'), '  ', ' ')
		,AddressDisplay = AddressDisplay
		,ListingAlertType = ListingAlertType
		,DisplayAddress = DisplayAddress
		,AddrNeighborhood = AddrNeighborhood
		,Agent1Name = a.Agent1Name
		,Agent1Email = a.Agent1Email
		,Agent1PhoneMobile = a.Agent1PhoneMobile
		,Agent1PhoneOffice = a.Agent1PhoneOffice
		,Agent2Name = a.Agent2Name
		,Agent2Email = a.Agent2Email
		,Agent2PhoneMobile = a.Agent2PhoneMobile
		,Agent2PhoneOffice = a.Agent2PhoneOffice
		,Agent3Name = a.Agent3Name
		,Agent3Email = a.Agent3Email
		,Agent3PhoneMobile = a.Agent3PhoneMobile
		,Agent3PhoneOffice = a.Agent3PhoneOffice
		,Agent4Name = a.Agent4Name
		,Agent4Email = a.Agent4Email
		,Agent4PhoneMobile = a.Agent4PhoneMobile
		,Agent4PhoneOffice = a.Agent4PhoneOffice
	FROM #ListingAlert_Data a
	INNER JOIN Process_ListingAlert b ON a.IdCampaign = b.IdCampaign
	INNER JOIN ListingAlerts la ON b.IdCampaign = la.IdCampaign
	LEFT JOIN [ext].[vw_Cache_Agent] d ON b.CampaignCreatedBy = d.IdAgent
		AND b.IdWebsite = d.IdWebsite
	INNER JOIN [ext].[vw_Configuration_Feature] e ON (
			b.IdAccount = e.IdAccount
			OR e.IdAccount = 0
			)
		AND b.IdAccountGroup = e.IdAccountGroup
	INNER JOIN [ext].[vw_Cache_ParentAccounts] f ON b.IdAccount = f.IdAccount
		AND b.IdAccountGroup = e.IdAccountGroup
		AND (
			b.IdWebsite = f.IdWebsite
			OR b.IdWebsite = f.ClientIdWebsite
			)
	LEFT JOIN [ext].[vw_Cache_Agent_ContactInfo] CI ON d.IdAgent = CI.IdAgent
		AND b.Idwebsite = CI.IdWebsite
	WHERE ISNULL(la.Idlead, 0) <= 0;;

	WITH CTE
	AS (
		SELECT IdCampaign
			,ROW_NUMBER() OVER (
				PARTITION BY IdCampaign
				,IdListing ORDER BY IdNo
				) RowNumber
		FROM ListingAlert_Data
		)
	DELETE
	FROM CTE
	WHERE RowNumber > 1

	UPDATE a
	SET a.IdMLS = RIGHT(a.IdListing, CHARINDEX('_', REVERSE(a.IdListing)) - 1)
	FROM ListingAlert_Data a
	INNER JOIN Process_ListingAlert b ON a.IdCampaign = b.IdCampaign
	WHERE b.IdAccountGroup = 526;

	UPDATE a
	SET a.Region = b.RegionName
	FROM ListingAlert_Data a
	INNER JOIN ext.VW_Regions b ON LEFT(a.IdListing, CHARINDEX('-', a.IdListing) - 1) = b.RegionIdWebsite
	WHERE b.Idwebsite = 526;

	SELECT A.IdCampaign
		,COUNT(A.IdCampaign) CNT
	INTO #Campaign
	FROM Process_ListingAlert A
	INNER JOIN ext.VW_Regions B ON A.IdWebsite = B.Idwebsite
		AND ISNULL(RegionIdWebsite, '') <> ''
	GROUP BY A.IdCampaign
	HAVING COUNT(*) > 1

	DELETE A
	FROM Process_ListingAlert A
	INNER JOIN #Campaign C ON A.IdCampaign = C.IdCampaign
	LEFT JOIN ext.VW_Regions b ON A.IdWebsite = B.Idwebsite
		AND A.IdWebsite != RegionIdWebsite
		AND ISNULL(RegionIdWebsite, '') <> ''
	WHERE B.Idwebsite IS NULL

	TRUNCATE TABLE ListingAlert_Data_ListingCount_ByListingAlertType

	INSERT INTO ListingAlert_Data_ListingCount_ByListingAlertType (
		IdCampaign
		,ListingAlertType
		,ListingCount
		)
	SELECT IdCampaign
		,ListingAlertType
		,Count(*)
	FROM ListingAlert_Data
	GROUP BY IdCampaign
		,ListingAlertType

	EXEC usp_LogMessage 'Daily Refresh'
		,'CRM Alerts'
		,'Alerts Data Refresh Completed';
END
GO

GRANT EXEC
	ON [dbo].usp_RefreshListingAlertData
	TO [crm]