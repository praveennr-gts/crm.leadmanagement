SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Listing_GetPocketListingsByIdListing] @IdListing NVARCHAR(300)
	,@IdWebsite INT
	,@IsSiteCreate BIT = 0
	,@IsPocket INT = 0
AS
BEGIN
	DECLARE @ClientName NVARCHAR(300)

	SET @ClientName = (
			SELECT TOP 1 WebsiteName
			FROM Cache_ParentAccounts
			WHERE IdWebsite = @IdWebsite
			)

	IF (@IsPocket = 1)
	BEGIN
		IF @IsSiteCreate = 0
		BEGIN
			SELECT IdPocketListing AS IdListing
				,ISNULL(IdAgent, '') AS IdAgents
				,ISNULL(AccountHierarchy, '') AS Account
				,ISNULL([Address], '') AS [Address]
				,ISNULL(AddrCity, '') AS AddrCity
				,ISNULL(AddrState, '') AS AddrState
				,ISNULL(AddrCounty, '') AS AddrCountyPrimary
				,ISNULL(AddrZip, '') AS AddrZip
				,ISNULL(AddrCountry, '') AS AddrCountry
				,ISNULL(AddrDisplay, '') AS AddrDisplay
				,ISNULL(AddrNeighborhoodPrimary, '') AS AddrNeighborhoodPrimary
				,ISNULL(AddrStateAbbr, '') AS AddrStateAbbr
				,ISNULL(Channel, '') AS Channel
				,ISNULL(PropertyType, '') AS DecodePropertyType
				,ISNULL(Bedroom, '') AS Bedroom
				,ISNULL(BathsFull, '') AS BathsFull
				,ISNULL(BathsPartial, '') AS BathsPartial
				,ISNULL(SqFeetInterior, '') AS SqFeetInteriorDisplay
				,ISNULL(CommentsLong, '') AS CommentsLong
				,ISNULL(Price, '') AS Price
				,ISNULL(ContactName, '') AS ContactNames
				,ISNULL(ContactEmail, '') AS ContactEmails
				,ISNULL(PropertyThumbnail, '') AS Photos
				,ISNULL(IdWeb, '') AS IdWeb
				,ISNULL(CAST(Latitude AS VARCHAR) + ',' + CAST(Longitude AS VARCHAR), '') AS GeoLatLng
				,ISNULL(CommentsAlternative, '') AS CommentsShort
				,ISNULL(UnitAptId, '') AS UnitAptId
				,ISNULL(BuiltYear, '') AS BuiltYear
				,'' AS VirtualTour3D
				,'' AS StatusFlags
				,'' AS DaysOnMarket
				,'' AS LandTenure
				,'' AS DecodeParking
				,'' AS NoOfParkingPlaces
				,'' AS RealEstateTaxAnnual
				,'' AS RealEstateTaxAnnualUnformatted
				,'' AS RealEstateTaxMonthly
				,'' AS RealEstateTaxMonthlyUnformatted
				,'' AS MonthlyCCMaintenance
				,'' AS Floorplans
				,'' AS PriceDisplay
				,'' AS BathsHalf
				,'' AS LotAcreage
				,'' AS IdMLS
				,'' AS CodeListingType
				,'' AS AdvertiserName
				,'' AS BrokerName
				,'' AS AgentDirectoryPhonePrimaries
				,'' AS AgentDirectoryAddress1s
				,'' AS AgentDirectoryAddress2s
				,'' AS AgentDirectoryPhoneSecondaries
				,'' AS ContactLogos
				,'' AS AreaDescription
				,'' AS VideoEmbedCode
				,'' AS VideoTour
				,'' AS AgentDirectorySubDomains
				,'' AS ContactListingAgentInfo
			FROM Listing_PocketListing WITH (NOLOCK)
			WHERE IdPocketListing = @IdListing
		END
		ELSE
		BEGIN
			SELECT ISNULL([Address], '') AS [Address]
				,ISNULL(AddrCity, '') AS AddrCity
				,ISNULL(AddrStateAbbr, '') AS AddrStateAbbr
				,ISNULL(AddrZip, '') AS AddrZip
				,ISNULL(Channel, '') AS Channel
			FROM Listing_PocketListing WITH (NOLOCK)
			WHERE IdPocketListing = @IdListing
		END
	END
	ELSE
	BEGIN
		SELECT IdListing
			,STUFF((
					SELECT '^ ' + [Path]
					FROM EnterListings_Multimedia_ManuallyEntered b WITH (NOLOCK)
					WHERE b.IdListing = a.IdListing
					FOR XML PATH('')
					), 1, 2, '') [Path]
		INTO #Photos
		FROM EnterListings_Multimedia_ManuallyEntered a
		WHERE a.IdListing = @IdListing
		GROUP BY IdListing

		SELECT IdListing
			,[Path]
		INTO #VideoTour
		FROM EnterListings_Multimedia_ManuallyEntered WITH (NOLOCK)
		WHERE IdListing = @IdListing
			AND [Type] = 32

		SELECT IdListing
			,STUFF((
					SELECT ', ' + CAST(OpenHouseDate AS VARCHAR)
					FROM EnterListings_ManuallyEntered_OpenHouses b WITH (NOLOCK)
					WHERE b.IdListing = a.IdListing
					FOR XML PATH('')
					), 1, 2, '') OpenHouseDate
		INTO #Openhouses
		FROM EnterListings_ManuallyEntered_OpenHouses a
		WHERE a.IdListing = @IdListing
		GROUP BY IdListing

		SELECT DISTINCT a.AddrDisplay
			,a.UnitAptId
			,a.[Address]
			,a.AddrCity
			,a.AddrStateAbbr
			,a.AddrZip
			,'' AS ContactNames
			,'' AS ContactEmails
			,@ClientName AS AdvertiserName
			,@ClientName AS BrokerName
			,b.IdAgent AS AgentId
			,c.AgentPhoto AS AgentPhoto
			,c.AgentDesignation AS AgentDestination
			,c.AgentProfile AS AgentProfile
			,c.AgentTitle AS AgentTitle
			,c.AgentUrl AS AgentUrl
			,c.AgentPhoneOffice AS AgentPhoneOffice
			,c.AgentPhoneMobile AS AgentPhoneMobile
			,b.IdAgent AS IdAgents
			,'' AS AgentDirectoryPhonePrimaries
			,'' AS AgentDirectoryPhoneSecondaries
			,ISNULL(e.[Path], '') AS Photos
			,a.Price
			,d.[Name] AS DecodePropertyType
			,a.Bedroom
			,a.BathsFull
			,a.BathsPartial
			,a.SqFeetInterior AS SqFeetInteriorDisplay
			,a.LotAcreage
			,a.RealEstateTaxAnnual
			,a.BuiltYear
			,a.RealEstateTaxMonthly AS MonthlyCCMaintenance
			,a.AreaDescription AS CommentsLong
			,a.Idlisting AS IdListing
			,'' AS GeoLatLng
			,ISNULL(f.[Path], '') AS VideoTour
			,ISNULL(g.OpenHouseDate, '') AS OpenHouse
		FROM EnterListings_ManuallyEntered a WITH (NOLOCK)
		LEFT JOIN EnterListings_ManuallyEntered_Agents b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN Cache_Agent c WITH (NOLOCK) ON b.IdAgent = c.IdAgent
			AND IdWebsite = @IdWebsite
		LEFT JOIN [Configuration_PropertyType] d WITH (NOLOCK) ON a.IdPropertyType = d.IdPropertyType
		LEFT JOIN #Photos e WITH (NOLOCK) ON a.IdListing = e.IdListing
		LEFT JOIN #VideoTour f WITH (NOLOCK) ON a.IdListing = f.IdListing
		LEFT JOIN #Openhouses g WITH (NOLOCK) ON a.IdListing = g.IdListing
		WHERE a.IdListing = @IdListing
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_GetPocketListingsByIdListing
	TO [crm]