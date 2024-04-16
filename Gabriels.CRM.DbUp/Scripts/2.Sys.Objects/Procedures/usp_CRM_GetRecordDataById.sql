SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetRecordDataById] -- 510-l-527-72_a10243560
	@IdRecord NVARCHAR(50)
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAccountGroup INT

	IF ISNULL(@IdRecord, '') <> ''
	BEGIN
		SELECT @IdWebsite = LEFT(@IdRecord, CHARINDEX('-', @IdRecord) - 1)
	END

	SET @IdAccountGroup = (
			SELECT TOP 1 IdAccountGroup
			FROM Cache_ParentAccounts
			WHERE ClientIdWebSite = @IdWebsite
			)

	IF @IdRecord LIKE '%-l-%'
	BEGIN
		IF @IdAccountGroup = 526
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'V'
						THEN 'VacationRentals'
					WHEN B.CodeListingType = 'R'
						THEN 'Rentals'
					ELSE 'Sales'
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,D.[Name] AS [PropertyType]
				,E.PropertyThumbnail
				,B.Price
				,B.Bedroom AS [Bedrooms]
				,B.BathsFull AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_IndBrokersG2_Endeca_ListingsByIdWebsite] A
			INNER JOIN [ext].[vw_IndBrokersG2_Endeca_Listings] B ON A.IdListing = B.IdListing
			LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_ListingsAgents] C ON A.IdListing_Web = C.IdListing_Web
			LEFT JOIN Configuration_PropertyType D ON B.CodePropertyType = d.IdPropertyType
			LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_ListingsMultimedia] E ON B.IdListing = E.IdListing
			LEFT JOIN [ext].[vw_IndBrokersG2_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdListing_Web = @IdRecord
		END
		ELSE IF @IdAccountGroup = 170
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'V'
						AND @IdWebsite = 529
						THEN 'Rentals'
					WHEN B.CodeListingType = 'V'
						AND @IdWebsite <> 529
						THEN 'VacationRentals'
					WHEN B.CodeListingType = 'R'
						THEN 'Rentals'
					ELSE 'Sales'
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,D.[Name] AS [PropertyType]
				,E.PropertyThumbnail
				,B.Price
				,B.Bedroom AS [Bedrooms]
				,B.BathsFull AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] A
			INNER JOIN [ext].[vw_CIRE_Endeca_Listings] B ON A.IdListing = B.IdListing
			LEFT JOIN [ext].[vw_CIRE_Endeca_ListingsAgents] C ON A.IdListing_Web = C.IdListing_Web
			LEFT JOIN Configuration_PropertyType D ON B.CodePropertyType = d.IdPropertyType
			LEFT JOIN [ext].[vw_CIRE_Endeca_ListingsMultimedia] E ON B.IdListing = E.IdListing
			LEFT JOIN [ext].[vw_CIRE_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdListing_Web = @IdRecord
		END
		ELSE IF @IdAccountGroup = 10
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'V'
						THEN 'VacationRentals'
					WHEN B.CodeListingType = 'R'
						THEN 'Rentals'
					ELSE 'Sales'
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,D.[Name] AS [PropertyType]
				,E.PropertyThumbnail
				,B.Price
				,B.Bedroom AS [Bedrooms]
				,B.BathsFull AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] A
			INNER JOIN [ext].[vw_SIR_Endeca_Listings] B ON A.IdListing = B.IdListing
			LEFT JOIN [ext].[vw_SIR_Endeca_ListingsAgents] C ON A.IdListing_Web = C.IdListing_Web
			LEFT JOIN Configuration_PropertyType D ON B.CodePropertyType = d.IdPropertyType
			LEFT JOIN [ext].[vw_SIR_Endeca_ListingsMultimedia] E ON B.IdListing = E.IdListing
			LEFT JOIN [ext].[vw_SIR_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdListing_Web = @IdRecord
		END
		ELSE IF @IdAccountGroup = 680
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'V'
						THEN 'VacationRentals'
					WHEN B.CodeListingType = 'R'
						THEN 'Rentals'
					ELSE 'Sales'
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,D.[Name] AS [PropertyType]
				,E.PropertyThumbnail
				,B.Price
				,B.Bedroom AS [Bedrooms]
				,B.BathsFull AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_CityHomes_Endeca_ListingsByIdWebsite] A
			INNER JOIN [ext].[vw_CityHomes_Endeca_Listings] B ON A.IdListing = B.IdListing
			LEFT JOIN [ext].[vw_CityHomes_Endeca_ListingsAgents] C ON A.IdListing_Web = C.IdListing_Web
			LEFT JOIN Configuration_PropertyType D ON B.CodePropertyType = d.IdPropertyType
			LEFT JOIN [ext].[vw_CityHomes_Endeca_ListingsMultimedia] E ON B.IdListing = E.IdListing
			LEFT JOIN [ext].[vw_CityHomes_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdListing_Web = @IdRecord
		END
		ELSE IF @IdAccountGroup IN (
				524
				,584
				,605
				,695
				)
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'V'
						THEN 'VacationRentals'
					WHEN B.CodeListingType = 'R'
						THEN 'Rentals'
					ELSE 'Sales'
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,D.[Name] AS [PropertyType]
				,E.PropertyThumbnail
				,B.Price
				,B.Bedroom AS [Bedrooms]
				,B.BathsFull AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_IndBrokersG3_Endeca_ListingsByIdWebsite] A
			INNER JOIN [ext].[vw_IndBrokersG3_Endeca_Listings] B ON A.IdListing = B.IdListing
			LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_ListingsAgents] C ON A.IdListing_Web = C.IdListing_Web
			LEFT JOIN Configuration_PropertyType D ON B.CodePropertyType = d.IdPropertyType
			LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_ListingsMultimedia] E ON B.IdListing = E.IdListing
			LEFT JOIN [ext].[vw_IndBrokersG3_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdListing_Web = @IdRecord
		END
		ELSE
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'V'
						THEN 'VacationRentals'
					WHEN B.CodeListingType = 'R'
						THEN 'Rentals'
					ELSE 'Sales'
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,D.[Name] AS [PropertyType]
				,E.PropertyThumbnail
				,B.Price
				,B.Bedroom AS [Bedrooms]
				,B.BathsFull AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_IndBrokers_Endeca_ListingsByIdWebsite] A
			INNER JOIN [ext].[vw_IndBrokers_Endeca_Listings] B ON A.IdListing = B.IdListing
			LEFT JOIN [ext].[vw_IndBrokers_Endeca_ListingsAgents] C ON A.IdListing_Web = C.IdListing_Web
			LEFT JOIN Configuration_PropertyType D ON B.CodePropertyType = d.IdPropertyType
			LEFT JOIN [ext].[vw_IndBrokers_Endeca_ListingsMultimedia] E ON B.IdListing = E.IdListing
			LEFT JOIN [ext].[vw_IndBrokers_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdListing_Web = @IdRecord
		END
	END

	IF @IdRecord LIKE '%-c-%'
	BEGIN
		IF @IdAccountGroup = 526
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'C'
						THEN 'Sales'
					WHEN B.CodeListingType = 'A'
						THEN 'VacationRentals'
					ELSE B.CodeListingType
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,B.[DecodePropertyType] AS [PropertyType]
				,E.PropertyThumbnail
				,A.Price
				,A.BedroomsMax AS [Bedrooms]
				,A.BathsMax AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_IndBrokersG2_Endeca_CommunityByIdWebsite] A
			INNER JOIN [ext].[vw_IndBrokersG2_Endeca_Community] B ON A.IdCommunity = B.IdCommunity
			LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_CommunityAgents] C ON A.IdCommunity_Web = C.IdCommunity_Web
			LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_CommunityMultimedia] E ON B.IdCommunity = E.IdCommunity
			LEFT JOIN [ext].[vw_IndBrokersG2_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdCommunity_Web = @IdRecord
		END
		ELSE IF @IdAccountGroup = 170
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'C'
						THEN 'Sales'
					WHEN B.CodeListingType = 'A'
						THEN 'VacationRentals'
					ELSE B.CodeListingType
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,B.[DecodePropertyType] AS [PropertyType]
				,E.PropertyThumbnail
				,A.Price
				,A.BedroomsMax AS [Bedrooms]
				,A.BathsMax AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_CIRE_Endeca_CommunityByIdWebsite] A
			INNER JOIN [ext].[vw_CIRE_Endeca_Community] B ON A.IdCommunity = B.IdCommunity
			LEFT JOIN [ext].[vw_CIRE_Endeca_CommunityAgents] C ON A.IdCommunity_Web = C.IdCommunity_Web
			LEFT JOIN [ext].[vw_CIRE_Endeca_CommunityMultimedia] E ON B.IdCommunity = E.IdCommunity
			LEFT JOIN [ext].[vw_CIRE_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdCommunity_Web = @IdRecord
		END
		ELSE IF @IdAccountGroup = 10
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'C'
						THEN 'Sales'
					WHEN B.CodeListingType = 'A'
						THEN 'VacationRentals'
					ELSE B.CodeListingType
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,B.[DecodePropertyType] AS [PropertyType]
				,E.PropertyThumbnail
				,A.Price
				,A.BedroomsMax AS [Bedrooms]
				,A.BathsMax AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_SIR_Endeca_CommunityByIdWebsite] A
			INNER JOIN [ext].[vw_SIR_Endeca_Community] B ON A.IdCommunity = B.IdCommunity
			LEFT JOIN [ext].[vw_SIR_Endeca_CommunityAgents] C ON A.IdCommunity_Web = C.IdCommunity_Web
			LEFT JOIN [ext].[vw_SIR_Endeca_CommunityMultimedia] E ON B.IdCommunity = E.IdCommunity
			LEFT JOIN [ext].[vw_SIR_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdCommunity_Web = @IdRecord
		END
		ELSE IF @IdAccountGroup = 680
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'C'
						THEN 'Sales'
					WHEN B.CodeListingType = 'A'
						THEN 'VacationRentals'
					ELSE B.CodeListingType
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,B.[DecodePropertyType] AS [PropertyType]
				,E.PropertyThumbnail
				,A.Price
				,A.BedroomsMax AS [Bedrooms]
				,A.BathsMax AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_CityHomes_Endeca_CommunityByIdWebsite] A
			INNER JOIN [ext].[vw_CityHomes_Endeca_Community] B ON A.IdCommunity = B.IdCommunity
			LEFT JOIN [ext].[vw_CityHomes_Endeca_CommunityAgents] C ON A.IdCommunity_Web = C.IdCommunity_Web
			LEFT JOIN [ext].[vw_CityHomes_Endeca_CommunityMultimedia] E ON B.IdCommunity = E.IdCommunity
			LEFT JOIN [ext].[vw_CityHomes_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdCommunity_Web = @IdRecord
		END
		ELSE IF @IdAccountGroup IN (
				524
				,584
				,605
				,695
				)
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'C'
						THEN 'Sales'
					WHEN B.CodeListingType = 'A'
						THEN 'VacationRentals'
					ELSE B.CodeListingType
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,B.[DecodePropertyType] AS [PropertyType]
				,E.PropertyThumbnail
				,A.Price
				,A.BedroomsMax AS [Bedrooms]
				,A.BathsMax AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_IndBrokersG3_Endeca_CommunityByIdWebsite] A
			INNER JOIN [ext].[vw_IndBrokersG3_Endeca_Community] B ON A.IdCommunity = B.IdCommunity
			LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_CommunityAgents] C ON A.IdCommunity_Web = C.IdCommunity_Web
			LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_CommunityMultimedia] E ON B.IdCommunity = E.IdCommunity
			LEFT JOIN [ext].[vw_IndBrokersG3_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdCommunity_Web = @IdRecord
		END
		ELSE
		BEGIN
			SELECT CASE 
					WHEN B.CodeListingType = 'C'
						THEN 'Sales'
					WHEN B.CodeListingType = 'A'
						THEN 'VacationRentals'
					ELSE B.CodeListingType
					END AS Channel
				,CASE 
					WHEN ISNULL(B.AddrDisplay, '') <> ''
						THEN B.AddrDisplay + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrCity, '') <> ''
						THEN CASE 
								WHEN B.AddrCity LIKE '%:%'
									THEN LEFT(B.AddrCity, CHARINDEX(':', B.AddrCity) - 1)
								ELSE B.AddrCity
								END + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(B.AddrStateAbbr, '') <> ''
						THEN B.AddrStateAbbr + ', '
					ELSE ''
					END + CASE 
					WHEN ISNULL(b.AddrZip, '') <> ''
						THEN B.AddrZip
					ELSE ''
					END AS [Address]
				,B.[DecodePropertyType] AS [PropertyType]
				,E.PropertyThumbnail
				,A.Price
				,A.BedroomsMax AS [Bedrooms]
				,A.BathsMax AS [Baths]
				,B.AdvertiserName
				,F.AgentNameFirst + ' ' + F.AgentNameLast AS AgentName
			FROM [ext].[vw_IndBrokers_Endeca_CommunityByIdWebsite] A
			INNER JOIN [ext].[vw_IndBrokers_Endeca_Community] B ON A.IdCommunity = B.IdCommunity
			LEFT JOIN [ext].[vw_IndBrokers_Endeca_CommunityAgents] C ON A.IdCommunity_Web = C.IdCommunity_Web
			LEFT JOIN [ext].[vw_IndBrokers_Endeca_CommunityMultimedia] E ON B.IdCommunity = E.IdCommunity
			LEFT JOIN [ext].[vw_IndBrokers_Agents] F ON CONVERT(VARCHAR, @IdWebsite) + '-a-' + F.IdAgent = CASE 
					WHEN ISNULL(C.[Value], '') <> ''
						THEN CASE 
								WHEN C.[Value] LIKE '%^%'
									THEN LEFT(C.[Value], CHARINDEX('^', C.[Value]) - 1)
								ELSE C.[Value]
								END
					ELSE ''
					END
			WHERE A.IdCommunity_Web = @IdRecord
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRecordDataById
	TO [crm]