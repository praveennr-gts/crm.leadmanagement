SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Listing_GetPocketListingsByIdListing] @IdListing NVARCHAR(300)
	,@IdWebsite INT
	,@IsSiteCreate BIT = 0
	,@IsPocket BIT = 0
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
					SELECT '^' + [Path]
					FROM EnterListings_Multimedia_ManuallyEntered b WITH (NOLOCK)
					WHERE b.IdListing = a.IdListing
					FOR XML PATH('')
					), 1, 1, '') [Path]
		INTO #Photos
		FROM EnterListings_Multimedia_ManuallyEntered a WITH (NOLOCK)
		WHERE a.IdListing = @IdListing
		GROUP BY IdListing

		SELECT IdListing
			,[Path]
		INTO #VideoTour
		FROM EnterListings_Multimedia_ManuallyEntered WITH (NOLOCK)
		WHERE IdListing = @IdListing
			AND [Type] = 32

		SELECT IdListing
			,CONVERT(VARCHAR(22), OpenhouseDate, 101) AS OpenhouseDate
		INTO #Openhouses
		FROM EnterListings_ManuallyEntered_OpenHouses a WITH (NOLOCK)
		WHERE a.IdListing = @IdListing

		SELECT IdListing
			,STUFF((
					SELECT '^' + CAST(IdAgent AS VARCHAR)
					FROM EnterListings_ManuallyEntered_Agents b WITH (NOLOCK)
					WHERE b.IdListing = a.IdListing
					FOR XML PATH('')
					), 1, 1, '') IdAgents
		INTO #IdAgents
		FROM EnterListings_ManuallyEntered_Agents a WITH (NOLOCK)
		WHERE a.IdListing = @IdListing
		GROUP BY IdListing

		SELECT b.IdAgent AS AgentId
			,b.Idlisting
			,c.AgentPhoto AS AgentPhoto
			,c.AgentDesignation AS AgentDestination
			,c.AgentProfile AS AgentProfile
			,c.AgentTitle AS AgentTitle
			,c.AgentUrl AS AgentUrl
			,c.AgentPhoneOffice AS AgentPhoneOffice
			,c.AgentPhoneMobile AS AgentPhoneMobile
			,c.AgentPhonePrimary AS AgentPhonePrimary
			,ISNULL(NULLIF(AgentPhonePrimary, ''), NULLIF(AgentPhoneOffice, '')) AS AgentDirectoryPhonePrimaries
			,ISNULL(NULLIF(AgentPhoneMobile, ''), '') AS AgentDirectoryPhoneSecondaries
		INTO #AgentsInfo
		FROM EnterListings_ManuallyEntered_Agents b WITH (NOLOCK)
		LEFT JOIN Cache_Agent c WITH (NOLOCK) ON b.IdAgent = c.IdAgent
			AND IdWebsite = @IdWebsite
		WHERE b.IdListing = @IdListing

		SELECT c.AgentNameFirst + ' ' + c.AgentNameLast AS AgentName
			,c.AgentEmail
			,a.IdListing
		INTO #AgentDetails
		FROM EnterListings_ManuallyEntered_Agents a WITH (NOLOCK)
		LEFT JOIN Cache_Agent c WITH (NOLOCK) ON a.IdAgent = c.IdAgent
			AND IdWebsite = @IdWebsite
		WHERE a.IdListing = @IdListing

		SELECT IdListing
			,STUFF((
					SELECT '^' + CAST(AgentName AS VARCHAR)
					FROM #AgentDetails b WITH (NOLOCK)
					WHERE b.IdListing = a.IdListing
					FOR XML PATH('')
					), 1, 1, '') ContactName
		INTO #ContactName
		FROM #AgentDetails a WITH (NOLOCK)
		WHERE a.IdListing = @IdListing
		GROUP BY IdListing

		SELECT IdListing
			,STUFF((
					SELECT '^' + CAST(AgentEmail AS VARCHAR)
					FROM #AgentDetails b WITH (NOLOCK)
					WHERE b.IdListing = a.IdListing
					FOR XML PATH('')
					), 1, 1, '') ContactEmail
		INTO #ContactEmail
		FROM #AgentDetails a WITH (NOLOCK)
		WHERE a.IdListing = @IdListing
		GROUP BY IdListing

		SELECT IdListing
			,STUFF((
					SELECT '^' + CAST(AgentDirectoryPhonePrimaries AS VARCHAR)
					FROM #Agentsinfo b WITH (NOLOCK)
					WHERE b.IdListing = a.IdListing
					FOR XML PATH('')
					), 1, 1, '') AgentDirectoryPhonePrimaries
		INTO #AgentPhonePrimary
		FROM #AgentsInfo a WITH (NOLOCK)
		WHERE a.IdListing = @IdListing
		GROUP BY IdListing

		SELECT IdListing
			,STUFF((
					SELECT '^' + CAST(AgentDirectoryPhoneSecondaries AS VARCHAR)
					FROM #Agentsinfo b WITH (NOLOCK)
					WHERE b.IdListing = a.IdListing
					FOR XML PATH('')
					), 1, 1, '') AgentDirectoryPhoneSecondaries
		INTO #AgentPhoneSecondary
		FROM #AgentsInfo a WITH (NOLOCK)
		WHERE a.IdListing = @IdListing
		GROUP BY IdListing

		SELECT DISTINCT a.AddrDisplay
			,a.UnitAptId
			,a.[Address]
			,a.AddrCity
			,a.AddrStateAbbr
			,a.AddrZip
			,CASE 
				WHEN (RIGHT(CN.ContactName, 1) = '^')
					THEN SUBSTRING(CN.ContactName, 1, LEN(CN.ContactName) - 1)
				ELSE CN.ContactName
				END AS ContactNames
			,CASE 
				WHEN (RIGHT(CE.ContactEmail, 1) = '^')
					THEN SUBSTRING(CE.ContactEmail, 1, LEN(CE.ContactEmail) - 1)
				ELSE CE.ContactEmail
				END AS ContactEmails
			,@ClientName AS AdvertiserName
			,@ClientName AS BrokerName
			,CASE 
				WHEN (RIGHT(b.IdAgents, 1) = '^')
					THEN SUBSTRING(b.IdAgents, 1, LEN(b.IdAgents) - 1)
				ELSE b.IdAgents
				END AS IdAgents
			,CASE 
				WHEN (RIGHT(APP.AgentDirectoryPhonePrimaries, 1) = '^')
					THEN SUBSTRING(APP.AgentDirectoryPhonePrimaries, 1, LEN(APP.AgentDirectoryPhonePrimaries) - 1)
				ELSE APP.AgentDirectoryPhonePrimaries
				END AS AgentDirectoryPhonePrimaries
			,CASE 
				WHEN (RIGHT(APS.AgentDirectoryPhoneSecondaries, 1) = '^')
					THEN SUBSTRING(APS.AgentDirectoryPhoneSecondaries, 1, LEN(APS.AgentDirectoryPhoneSecondaries) - 1)
				ELSE APS.AgentDirectoryPhoneSecondaries
				END AS AgentDirectoryPhoneSecondaries
			,CASE 
				WHEN (RIGHT(ISNULL(e.[Path], ''), 1) = '^')
					THEN SUBSTRING(ISNULL(e.[Path], ''), 1, LEN(ISNULL(e.[Path], '')) - 1)
				ELSE ISNULL(e.[Path], '')
				END AS Photos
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
			,'' AS StatusFlags
			,'"OpenHouse":' + REPLACE(REPLACE(REPLACE(REPLACE(JSON_QUERY('[' + ISNULL((
										SELECT OpenHouseDate
										FROM #Openhouses
										FOR JSON PATH
											,WITHOUT_ARRAY_WRAPPER
										), '') + ']'), '"OpenHouseDate"', ''), '{', ''), '}', ''), ':', '') AS OpenHouse
		INTO #Finalresults
		FROM EnterListings_ManuallyEntered a WITH (NOLOCK)
		LEFT JOIN #IdAgents b ON a.IdListing = b.IdListing
		LEFT JOIN [Configuration_PropertyType] d WITH (NOLOCK) ON a.IdPropertyType = d.IdPropertyType
		LEFT JOIN #Photos e WITH (NOLOCK) ON a.IdListing = e.IdListing
		LEFT JOIN #VideoTour f WITH (NOLOCK) ON a.IdListing = f.IdListing
		LEFT JOIN #ContactName CN WITH (NOLOCK) ON a.IdListing = CN.IdListing
		LEFT JOIN #ContactEmail CE WITH (NOLOCK) ON a.IdListing = CE.IdListing
		LEFT JOIN #AgentPhonePrimary APP WITH (NOLOCK) ON a.IdListing = APP.IdListing
		LEFT JOIN #AgentPhoneSecondary APS WITH (NOLOCK) ON a.IdListing = APS.IdListing
		WHERE a.IdListing = @IdListing

		DECLARE @res AS NVARCHAR(max)

		SET @res = (
				SELECT a.*
					,ContactListingAgentInfo.AgentId
					,ContactListingAgentInfo.AgentPhoto
					,ContactListingAgentInfo.AgentDestination
					,ContactListingAgentInfo.AgentProfile
					,ContactListingAgentInfo.AgentTitle
					,ContactListingAgentInfo.AgentUrl
					,ContactListingAgentInfo.AgentPhoneOffice
					,ContactListingAgentInfo.AgentPhoneMobile
				FROM #Finalresults a
				LEFT JOIN #AgentsInfo ContactListingAgentInfo WITH (NOLOCK) ON a.IdListing = ContactListingAgentInfo.IdListing
				FOR JSON AUTO
				)

		SELECT '{"Data":' + REPLACE(@res, '\"OpenHouse\":', '') + ',"Message":"1",' + '"Success":true' + '}' AS Result
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_GetPocketListingsByIdListing
	TO [crm]