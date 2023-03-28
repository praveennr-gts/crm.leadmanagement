
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_Listing_GetPocketListingsByIdListing] @IdListing INT
	,@IdWebsite INT
	,@IsSiteCreate BIT = 0
AS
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
GO

GRANT EXEC
	ON [dbo].[usp_Listing_GetPocketListingsByIdListing]
	TO [crm]