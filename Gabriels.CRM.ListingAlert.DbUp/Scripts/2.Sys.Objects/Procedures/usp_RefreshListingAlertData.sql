SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_RefreshListingAlertData') IS NOT NULL
	DROP PROCEDURE usp_RefreshListingAlertData
GO

CREATE PROCEDURE [dbo].[usp_RefreshListingAlertData]
AS
BEGIN
	--EXEC usp_LogMessage 'Daily Refresh', 'CRM Alerts', 'Alerts Data Refresh Started'	
	--	INSERT INTO Archive_ListingAlert_Data(DateAdded,IdCampaign,IdListing,Address,AddrCity,AddrStateAbbr,AddressFormatted,
	--	AddrZip,PropertyThumbnail,Photos,NameCountryISO3,OpenHouseDate,OpenHouseTime,Bedroom,BathsFull,BathsPartial,Price,
	--	CommentsShort,CommentsLong,PostedDaysAgo,CBSAName,AgentPhoto,AgentName,AgentTitle,AgentDesignation,AgentPhoneMobile,
	--	AgentPhonePrimary,AgentPhoneOffice,AgentEmail,AgentUrl,ListingType,ListingUrl,ListingTitle,Latitude,Longitude)
	--	SELECT DateAdded,IdCampaign,IdListing,Address,AddrCity,AddrStateAbbr,AddressFormatted,
	--	AddrZip,PropertyThumbnail,Photos,NameCountryISO3,OpenHouseDate,OpenHouseTime,Bedroom,BathsFull,BathsPartial,Price,
	--	CommentsShort,CommentsLong,PostedDaysAgo,CBSAName,AgentPhoto,AgentName,AgentTitle,AgentDesignation,AgentPhoneMobile,
	--	AgentPhonePrimary,AgentPhoneOffice,AgentEmail,AgentUrl,ListingType,ListingUrl,ListingTitle,Latitude,Longitude
	--	FROM ListingAlert_Data  WITH(NOLOCK)
	--	Truncate table ListingAlert_Data
	SELECT *
	INTO #ListingAlert_Data
	FROM ListingAlert_Data
	WHERE 1 = 0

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
		)
	SELECT DISTINCT getdate()
		,subscriptionid
		,ListingId
		,Address
		,AddrCity
		,AddrStateAbbr
		,AddressFormatted
		,AddrZip
		,PropertyThumbnail
		,LPhotoURL
		,CountryAbbr
		,OhDate1
		,OhTime1
		,BedRooms
		,BathRooms
		,BathsPartial
		,Price
		,CommentsShort
		,CommentsLong
		,DaysOnMarket
		,CBSAName
		,AgentPhoto
		,AgentName
		,AgentTitle
		,AgentDesignation
		,AgentPhoneMobile
		,AgentPhonePrimary
		,AgentPhoneOffice
		,AgentEmail1
		,CASE 
			WHEN Ros = 'S'
				THEN 'Sales'
			WHEN ROS = 'R'
				THEN 'Rental'
			ELSE ''
			END
		,DetailsUrl
		,ISNULL(Address, '') + ISNULL(', ' + AddrCity, '') + ISNULL(', ' + AddrStateAbbr, '') + ISNULL(', ' + AddrZip, '')
		,Latitude
		,Longitude
		,stuff(coalesce(', ' + nullif(Address, ''), '') + coalesce(', ' + nullif(AddrCity, ''), '') + coalesce(', ' + nullif(AddrState, ''), '') + coalesce(', ' + nullif(AddrZip, ''), ''), 1, 1, '')
		,ListingType
		,DisplayAddress
		,AddrNeighborhood
	FROM [10.80.0.127].CRM_AlertNS.dbo.NSCurrentNotifications_SaveSearches_Daily_V2 a WITH (NOLOCK)
	INNER JOIN Process_ListingAlert b WITH (NOLOCK) ON a.subscriptionid = b.idcampaign
		AND b.frequency = 0
	
	UNION
	
	SELECT DISTINCT getdate()
		,subscriptionid
		,ListingId
		,Address
		,AddrCity
		,AddrStateAbbr
		,AddressFormatted
		,AddrZip
		,PropertyThumbnail
		,LPhotoURL
		,CountryAbbr
		,OhDate1
		,OhTime1
		,BedRooms
		,BathRooms
		,BathsPartial
		,Price
		,CommentsShort
		,CommentsLong
		,DaysOnMarket
		,CBSAName
		,AgentPhoto
		,AgentName
		,AgentTitle
		,AgentDesignation
		,AgentPhoneMobile
		,AgentPhonePrimary
		,AgentPhoneOffice
		,AgentEmail1
		,CASE 
			WHEN Ros = 'S'
				THEN 'Sales'
			WHEN ROS = 'R'
				THEN 'Rental'
			ELSE ''
			END
		,DetailsUrl
		,ISNULL(Address, '') + ISNULL(', ' + AddrCity, '') + ISNULL(', ' + AddrStateAbbr, '') + ISNULL(', ' + AddrZip, '')
		,Latitude
		,Longitude
		,stuff(coalesce(', ' + nullif(Address, ''), '') + coalesce(', ' + nullif(AddrCity, ''), '') + coalesce(', ' + nullif(AddrState, ''), '') + coalesce(', ' + nullif(AddrZip, ''), ''), 1, 1, '')
		,ListingType
		,DisplayAddress
		,AddrNeighborhood
	FROM [10.80.0.127].CRM_AlertNS.dbo.NSCurrentNotifications_SaveSearches_Weekly_V2 a WITH (NOLOCK)
	INNER JOIN Process_ListingAlert b WITH (NOLOCK) ON a.subscriptionid = b.idcampaign
		AND b.frequency = 1
	
	UNION
	
	SELECT DISTINCT getdate()
		,subscriptionid
		,ListingId
		,Address
		,AddrCity
		,AddrStateAbbr
		,AddressFormatted
		,AddrZip
		,PropertyThumbnail
		,LPhotoURL
		,CountryAbbr
		,OhDate1
		,OhTime1
		,BedRooms
		,BathRooms
		,BathsPartial
		,Price
		,CommentsShort
		,CommentsLong
		,DaysOnMarket
		,CBSAName
		,AgentPhoto
		,AgentName
		,AgentTitle
		,AgentDesignation
		,AgentPhoneMobile
		,AgentPhonePrimary
		,AgentPhoneOffice
		,AgentEmail1
		,CASE 
			WHEN Ros = 'S'
				THEN 'Sales'
			WHEN ROS = 'R'
				THEN 'Rental'
			ELSE ''
			END
		,DetailsUrl
		,ISNULL(Address, '') + ISNULL(', ' + AddrCity, '') + ISNULL(', ' + AddrStateAbbr, '') + ISNULL(', ' + AddrZip, '')
		,Latitude
		,Longitude
		,stuff(coalesce(', ' + nullif(Address, ''), '') + coalesce(', ' + nullif(AddrCity, ''), '') + coalesce(', ' + nullif(AddrState, ''), '') + coalesce(', ' + nullif(AddrZip, ''), ''), 1, 1, '')
		,ListingType
		,DisplayAddress
		,AddrNeighborhood
	FROM [10.80.0.127].CRM_AlertNS.dbo.NSCurrentNotifications_SaveSearches_Monthly_V2 a WITH (NOLOCK)
	INNER JOIN Process_ListingAlert b WITH (NOLOCK) ON a.subscriptionid = b.idcampaign
		AND b.frequency = 2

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
		)
	SELECT DISTINCT getdate()
		,a.IdCampaign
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
		,AgentPhoto = COALESCE(d.AgentPhoto, e.BrokerPhoto, f.AccountLogo, '')
		,AgentName = ISNULL(d.AgentNameFirst + ' ' + d.AgentNameLast, f.AccountName)
		,d.AgentTitle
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
		,ListingType
		,CASE 
			WHEN c.IdAccountGroup = 279
				AND ISNULL(d.IdAgent, '') <> ''
				AND IdListing LIKE '279-l-2106%'
				THEN ListingUrl + '?idagent=279-a-' + d.IdAgent
			ELSE ListingUrl
			END AS ListingUrl
		,ListingTitle
		,AgentUrl = CASE ---WHEN b.IdAccountGroup=10 AND b.IdAccount IN(887,517,689,3001,83246,4033) AND (ap.ContactWebsite LIKE 'http://%' OR ap.ContactWebsite LIKE 'www.%' OR ap.ContactWebsite LIKE 'https://%')  THEN ap.ContactWebsite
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
		,Latitude
		,Longitude
		,AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(CI.AccountAddress1 + ' ', '') + ISNULL(CI.AccountAddress2 + ' ', '') + dbo.InitCap(ISNULL(CI.AccountAddressCity + ', ', '')) + ISNULL(CI.AccountAddressState + ' ', ' ') + ISNULL(CI.AccountAddressZip, ''), ', ,', ','), ',.', '.'), '  ', ' ')
		,AddressDisplay
		,ListingAlertType
		,DisplayAddress
		,AddrNeighborhood
	FROM #ListingAlert_Data a WITH (NOLOCK)
	INNER JOIN Process_ListingAlert b WITH (NOLOCK) ON a.idcampaign = b.idcampaign --and b.frequency=1
	INNER JOIN ListingAlerts la WITH (NOLOCK) ON b.IdCampaign = la.IdCampaign
	INNER JOIN [172.20.21.21].CRM.dbo.Contact c WITH (NOLOCK) ON b.Idcontact = c.Idcontact
	LEFT JOIN [172.20.21.21].CRM.dbo.Cache_Agent d WITH (NOLOCK) ON c.Idagent = d.idagent
		AND b.idwebsite = d.idwebsite
	INNER JOIN [172.20.21.21].CRM.dbo.Configuration_Feature e WITH (NOLOCK) ON (
			b.IdAccount = e.IdAccount
			OR e.IdAccount = 0
			)
		AND b.IdAccountGroup = e.IdAccountGroup
	INNER JOIN [172.20.21.21].CRM.dbo.Cache_ParentAccounts f WITH (NOLOCK) ON b.IdAccount = f.IdAccount
		AND b.IdAccountGroup = e.IdAccountGroup
		AND (
			b.idwebsite = f.idwebsite
			OR b.IdWebsite = f.clientidwebsite
			)
	LEFT JOIN [172.20.21.21].CRM.dbo.Cache_Agent_ContactInfo CI WITH (NOLOCK) ON c.IdAgent = CI.IdAgent
		AND b.Idwebsite = CI.IdWebsite
	-- LEFT JOIN [172.20.21.21].CRM.dbo.AppUser ap with(nolock)
	--ON d.IdAccountGroup = ap.IdAccountGroup AND d.IdAccount = ap.IdAccount AND d.IdAgent = ap.IdRecord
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
		)
	SELECT DISTINCT getdate()
		,a.IdCampaign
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
		,AgentPhoto = COALESCE(d.AgentPhoto, e.BrokerPhoto, f.AccountLogo, '')
		,AgentName = ISNULL(d.AgentNameFirst + ' ' + d.AgentNameLast, f.AccountName)
		,d.AgentTitle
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
		,ListingType
		,CASE 
			WHEN la.IdAccountGroup = 279
				AND ISNULL(d.IdAgent, '') <> ''
				AND IdListing LIKE '279-l-2106%'
				THEN ListingUrl + '?idagent=279-a-' + d.IdAgent
			ELSE ListingUrl
			END AS ListingUrl
		,ListingTitle
		,AgentUrl = CASE ---WHEN b.IdAccountGroup=10 AND b.IdAccount IN(887,517,689,3001,83246,4033) AND (ap.ContactWebsite LIKE 'http://%' OR ap.ContactWebsite LIKE 'www.%' OR ap.ContactWebsite LIKE 'https://%')  THEN ap.ContactWebsite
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
		,Latitude
		,Longitude
		,AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(CI.AccountAddress1 + ' ', '') + ISNULL(CI.AccountAddress2 + ' ', '') + dbo.InitCap(ISNULL(CI.AccountAddressCity + ', ', '')) + ISNULL(CI.AccountAddressState + ' ', ' ') + ISNULL(CI.AccountAddressZip, ''), ', ,', ','), ',.', '.'), '  ', ' ')
		,AddressDisplay
		,ListingAlertType
		,DisplayAddress
		,AddrNeighborhood
	FROM #ListingAlert_Data a WITH (NOLOCK)
	INNER JOIN Process_ListingAlert b WITH (NOLOCK) ON a.idcampaign = b.idcampaign --and b.frequency=1
	INNER JOIN ListingAlerts la WITH (NOLOCK) ON b.IdCampaign = la.IdCampaign
	LEFT JOIN [172.20.21.21].CRM.dbo.Cache_Agent d WITH (NOLOCK) ON b.CampaignCreatedBy = d.idagent
		AND b.idwebsite = d.idwebsite
	INNER JOIN [172.20.21.21].CRM.dbo.Configuration_Feature e WITH (NOLOCK) ON (
			b.IdAccount = e.IdAccount
			OR e.IdAccount = 0
			)
		AND b.IdAccountGroup = e.IdAccountGroup
	INNER JOIN [172.20.21.21].CRM.dbo.Cache_ParentAccounts f WITH (NOLOCK) ON b.IdAccount = f.IdAccount
		AND b.IdAccountGroup = e.IdAccountGroup
		AND (
			b.idwebsite = f.idwebsite
			OR b.IdWebsite = f.clientidwebsite
			)
	LEFT JOIN [172.20.21.21].CRM.dbo.Cache_Agent_ContactInfo CI WITH (NOLOCK) ON d.IdAgent = CI.IdAgent
		AND b.Idwebsite = CI.IdWebsite
	-- LEFT JOIN [172.20.21.21].CRM.dbo.AppUser ap with(nolock)
	--ON d.IdAccountGroup = ap.IdAccountGroup AND d.IdAccount = ap.IdAccount AND d.IdAgent = ap.IdRecord
	WHERE ISNULL(la.Idlead, 0) <= 0

	UPDATE a
	SET a.IdMLS = RIGHT(a.IdListing, CHARINDEX('_', REVERSE(a.IdListing)) - 1)
	FROM ListingAlert_Data a
	INNER JOIN Process_ListingAlert b WITH (NOLOCK) ON a.IdCampaign = b.IdCampaign
	WHERE b.IdAccountGroup = 526

	------Will get the data provided by the Data team for the campaign and add to the table. Will check the Log_ListingAlert table and see if the alert is already sent for the listing and exclude it
	EXEC usp_LogMessage 'Daily Refresh'
		,'CRM Alerts'
		,'Alerts Data Refresh Completed'
END
GRANT EXEC
	ON [dbo].usp_RefreshListingAlertData
	TO [crm]