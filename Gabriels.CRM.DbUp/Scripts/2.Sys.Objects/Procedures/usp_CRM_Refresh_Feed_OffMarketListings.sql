SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_Refresh_Feed_OffMarketListings]
AS
BEGIN
	
	DROP TABLE IF EXISTS #TEMP
	
	DROP TABLE IF EXISTS #Photos
	
	SELECT DISTINCT IdListing
	INTO #Listings
	FROM [EnterListings_ManuallyEntered]
	WHERE IdAccountGroup = 756
		AND IsDeleted = 0
		AND IsFeed = 1

	DELETE
	FROM [EnterListings_ManuallyEntered]
	WHERE IdAccountGroup = 756
		AND IsDeleted = 0
		AND IsFeed = 1
		AND IdListing IN (
			SELECT IdListing
			FROM #Listings
			)

	DELETE
	FROM [EnterListings_ManuallyEntered_Agents]
	WHERE IdListing IN (
			SELECT IdListing
			FROM #Listings
			)

	DELETE
	FROM [EnterListings_ManuallyEntered_Amenities]
	WHERE IdListing IN (
			SELECT IdListing
			FROM #Listings
			)

	DELETE
	FROM [EnterListings_Multimedia_ManuallyEntered]
	WHERE IdListing IN (
			SELECT IdListing
			FROM #Listings
			)

	SELECT *
	INTO #TEMP
	FROM [172.18.1.26].[RE_Independent_Brokers].dbo.[DP_WFP_OffmarketListing_PrevModel]

	CREATE TABLE #Photos(Id INT Identity(1,1), IdListing NVARCHAR(300), [Photos] NVARCHAR(300), DateNewGts DateTIME)

	INSERT INTO #Photos(IdListing, [Photos], DateNewGts)
	SELECT IdListing, [Value], DateNewGts
	FROM #TEMP
	CROSS APPLY dbo.Split(Photos, '^')
	WHERE ISNULL([value],'') <> ''

	INSERT INTO [dbo].[EnterListings_ManuallyEntered] (
		[IdAccountGroup]
		,[IdAccount]
		,[IdListingType]
		,[IdListingStatus]
		,[IdPropertyType]
		,[IdListing]
		,[IdMLS]
		,[IdLanguage]
		,[BuiltYear]
		,[BuildingName]
		,[Address]
		,[UnitAptId]
		,[AddrDisplay]
		,[AddrCountry]
		,[AddrCity]
		,[AddrState]
		,[AddrZip]
		,[AddrNeighborhood]
		,[Subdivision]
		,[Price]
		,[RealEstateTaxAnnual]
		,[RealEstateTaxMonthly]
		,[ListedPrice]
		,[SoldPrice]
		,[SoldDate]
		,[Bedroom]
		,[BathsFull]
		,[BathsPartial]
		,[SqFeetInterior]
		,[LotAcreage]
		,[RoomsTotal]
		,[AreaDescription]
		,[SchoolDistrictId]
		,[SchoolElementary]
		,[SchoolHigh]
		,[SchoolMiddle]
		,[IdFinancialTimePeriod]
		,[ProcessStatus]
		,[DateCreated]
		,[IdAppuserContext]
		,[PropertyWebsiteURL]
		,[AddrStateAbbr]
		,[IsDeleted]
		,[SqMeterLotSize]
		,[IsFeed]
		)
	SELECT 756
		,774
		,CASE 
			WHEN [Listing Type] = 'Sales'
				THEN 1
			WHEN [Listing Type] = 'Rent'
				THEN 2
			WHEN [Listing Type] = 'Sold'
				THEN 3
			WHEN [Listing Type] = 'Rented'
				THEN 4
			ELSE ''
			END
		,3
		,CASE 
			WHEN [Property Type] = 'Apartments'
				THEN 10
			WHEN [Property Type] = 'Commercial'
				THEN 32
			WHEN [Property Type] = 'Cooperative'
				THEN 49
					--WHEN [Property Type] = 'Farm' THEN 59
					--WHEN [Property Type] = 'Land' THEN 91
			WHEN [Property Type] = 'Manufactured'
				THEN 106
			WHEN [Property Type] = 'Mobile Homes'
				THEN 115
			WHEN [Property Type] = 'Multi Family'
				THEN 123
					--WHEN [Property Type] = 'Other' THEN 130
			WHEN [Property Type] = 'Single Family'
				THEN 177
			WHEN [Property Type] = 'Townhouse'
				THEN 191
			WHEN [Property Type] = 'Condop'
				THEN 1974
			WHEN [Property Type] = 'Condo'
				THEN 1978 ELSE ''
			END
		,IdListing
		,ListingId
		,1
		,[Year Built]
		,[CommunityName]
		,[Street Address]
		,[Unit]
		,[Display Address]
		,[AddrCountry]
		,[AddrCity]
		,[AddrState]
		,[AddrZip]
		,[AddrNeighborhood]
		,[Subdivision]
		,[Price]
		,[Annual Property Tax]
		,[Monthly Fees]
		,''
		,''
		,''
		,[Bedroom]
		,[BathsFull]
		,[BathsPartial]
		,[Square Feet]
		,[LotAcreage]
		,[Total Rooms]
		,[CommentsLong]
		,[School District]
		,[Elementary School]
		,[High School]
		,[Middle School]
		,''
		,1
		,DateNewGts
		,21104
		,''
		,[AddrStateAbbr]
		,0
		,[LotSize]
		,1
	FROM #TEMP WITH (NOLOCK)


	INSERT INTO EnterListings_ManuallyEntered_Agents (
		IdListing
		,IdAgent
		,AgentName
		,Phone1
		,Phone2
		,IdPhone1Type
		,IdPhone2Type
		,Email
		,IdRepresentation
		,[Primary]
		)
	SELECT IdListing
		,AgentId
		,[Agent Name]
		,[Agent Phone]
		,''
		,1
		,''
		,[Agent Email]
		,NULL
		,1
	FROM #TEMP

	INSERT INTO EnterListings_Multimedia_ManuallyEntered (
		IdAccountGroup
		,IdAccount
		,IdListing
		,OrderNo
		,[Path]
		,Caption
		,[Type]
		,UploaderAppUserId
		,Title
		,UploadedDate
		)
	SELECT 756
		,774
		,IdListing
		,ROW_NUMBER() OVER(Partition by IdListing Order by Id)
		,[Photos]
		,NULL
		,1
		,21961
		,''
		,DateNewGts
	FROM #Photos

	INSERT INTO EnterListings_Multimedia_ManuallyEntered (
		IdAccountGroup
		,IdAccount
		,IdListing
		,OrderNo
		,[Path]
		,Caption
		,[Type]
		,UploaderAppUserId
		,Title
		,UploadedDate
		)
	SELECT 756
		,774
		,IdListing
		,1
		,[Floorplan]
		,NULL
		,4
		,21961
		,''
		,DateNewGts
	FROM #TEMP

	INSERT INTO EnterListings_Multimedia_ManuallyEntered (
		IdAccountGroup
		,IdAccount
		,IdListing
		,OrderNo
		,[Path]
		,Caption
		,[Type]
		,UploaderAppUserId
		,Title
		,UploadedDate
		)
	SELECT 756
		,774
		,IdListing
		,1
		,[Video URL]
		,NULL
		,32
		,21961
		,''
		,DateNewGts
	FROM #TEMP

	INSERT INTO EnterListings_Multimedia_ManuallyEntered (
		IdAccountGroup
		,IdAccount
		,IdListing
		,OrderNo
		,[Path]
		,Caption
		,[Type]
		,UploaderAppUserId
		,Title
		,UploadedDate
		)
	SELECT 756
		,774
		,IdListing
		,1
		,[Virtual Tour URL]
		,NULL
		,16
		,21961
		,''
		,DateNewGts
	FROM #TEMP

	INSERT INTO EnterListings_Multimedia_ManuallyEntered (
		IdAccountGroup
		,IdAccount
		,IdListing
		,OrderNo
		,[Path]
		,Caption
		,[Type]
		,UploaderAppUserId
		,Title
		,UploadedDate
		)
	SELECT 756
		,774
		,IdListing
		,1
		,[3D Tour URL]
		,NULL
		,16
		,21961
		,''
		,DateNewGts
	FROM #TEMP

	INSERT INTO EnterListings_ManuallyEntered_Amenities (
		IdAccountGroup
		,IdAccount
		,IdListing
		,IdCode
		)
	SELECT 756
		,774
		,IdListing
		,[value]
	FROM #TEMP
	CROSS APPLY dbo.Split(Amenities, ',')
	WHERE ISNULL([value],'') <> '' 
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_Refresh_Feed_OffMarketListings
	TO [crm]