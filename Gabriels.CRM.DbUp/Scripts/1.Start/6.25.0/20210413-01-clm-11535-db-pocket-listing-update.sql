IF OBJECT_ID(N'Listing_PocketListing_BK_CLM_10400', N'U') IS NULL
BEGIN
	SELECT *
	INTO Listing_PocketListing_BK_CLM_10400
	FROM Listing_PocketListing
END
GO

IF OBJECT_ID(N'Listing_PocketListing', N'U') IS NOT NULL
BEGIN
	DROP TABLE Listing_PocketListing
END
GO

IF OBJECT_ID(N'Listing_PocketListing', N'U') IS NULL
BEGIN
	CREATE TABLE Listing_PocketListing (
		[IdPocketListing] [int] IDENTITY(10305080, 7) NOT NULL
		,IdAccountGroup INT NOT NULL
		,IdAccount INT NOT NULL
		,IdAgent VARCHAR(50) NOT NULL
		,AccountHierarchy NVARCHAR(400)
		,Active BIT NOT NULL
		,Address NVARCHAR(600)
		,AddrCity NVARCHAR(400)
		,AddrState NVARCHAR(400)
		,AddrCounty NVARCHAR(400)
		,AddrZip NVARCHAR(50)
		,AddrCountry NVARCHAR(400)
		,AddrDisplay NVARCHAR(600)
		,AddrNeighborhood NVARCHAR(4000)
		,AddrNeighborhoodPrimary NVARCHAR(4000)
		,AddrStateAbbr NVARCHAR(100)
		,Title NVARCHAR(200)
		,Channel VARCHAR(20)
		,PropertyType NVARCHAR(200)
		,Bedroom INT
		,BathsFull INT
		,BathsPartial INT
		,SqFeetInterior NVARCHAR(100)
		,CommentsLong NVARCHAR(MAX)
		,Price VARCHAR(100)
		,PricePer VARCHAR(100)
		,ExpirationDate NVARCHAR(300)
		,Category NVARCHAR(MAX)
		,ContactName VARCHAR(100)
		,ContactEmail VARCHAR(150)
		,ContactPhone VARCHAR(100)
		,PropertyThumbnail NVARCHAR(600)
		,IdWeb NVARCHAR(200)
		,DataSourceType VARCHAR(200)
		,LifeStyle NVARCHAR(4000)
		,Latitude DECIMAL(8, 6)
		,Longitude DECIMAL(9, 6)
		,DateCreated DATETIME
		,DateLastUpdated DATETIME
		,CommentsAlternative VARCHAR(MAX)
		,AdvertiserName NVARCHAR(200)
		,LotSize NVARCHAR(100)
		,OpenHouseDate NVARCHAR(300)  
		,OpenHouseDate2 NVARCHAR(300)
        ,UnitAptId NVARCHAR(300)  		
		)
END
GO

IF OBJECT_ID(N'Archive_Listing_PocketListing', N'U') IS NULL
BEGIN
	CREATE TABLE Archive_Listing_PocketListing (
		IdPocketListing INT
		,IdAccountGroup INT
		,IdAccount INT
		,IdAgent VARCHAR(50)
		,AccountHierarchy NVARCHAR(400)
		,Active BIT
		,Address NVARCHAR(600)
		,AddrCity NVARCHAR(400)
		,AddrState NVARCHAR(400)
		,AddrCounty NVARCHAR(400)
		,AddrZip NVARCHAR(50)
		,AddrCountry NVARCHAR(400)
		,AddrDisplay NVARCHAR(600)
		,AddrNeighborhood NVARCHAR(4000)
		,AddrNeighborhoodPrimary NVARCHAR(4000)
		,AddrStateAbbr NVARCHAR(100)
		,Title NVARCHAR(200)
		,Channel VARCHAR(20)
		,PropertyType NVARCHAR(200)
		,Bedroom INT
		,BathsFull INT
		,BathsPartial INT
		,SqFeetInterior NVARCHAR(100)
		,CommentsLong NVARCHAR(MAX)
		,Price VARCHAR(100)
		,PricePer VARCHAR(100)
		,ExpirationDate NVARCHAR(300)
		,Category NVARCHAR(MAX)
		,ContactName VARCHAR(100)
		,ContactEmail VARCHAR(150)
		,ContactPhone VARCHAR(100)
		,PropertyThumbnail NVARCHAR(600)
		,IdWeb NVARCHAR(200)
		,DataSourceType VARCHAR(200)
		,LifeStyle NVARCHAR(4000)
		,Latitude DECIMAL(8, 6)
		,Longitude DECIMAL(9, 6)
		,DateCreated DATETIME
		,DateLastUpdated DATETIME
		,CommentsAlternative VARCHAR(MAX)
		,AdvertiserName NVARCHAR(200)
		,LotSize NVARCHAR(100)
		,OpenHouseDate NVARCHAR(300)  
		,OpenHouseDate2 NVARCHAR(300)
        ,UnitAptId NVARCHAR(300)
		,DeletedBy INT
		,DateDeleted DATETIME
		)
END
GO


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Listing_PocketListing]
		)
BEGIN
	SET IDENTITY_INSERT Listing_PocketListing ON

	INSERT INTO Listing_PocketListing (
		IdPocketListing
		,IdAccountGroup
		,IdAccount
		,IdAgent
		,AccountHierarchy
		,Active
		,Address
		,AddrCity
		,AddrState
		,AddrCounty
		,AddrZip
		,AddrCountry
		,AddrDisplay
		,AddrNeighborhood
		,AddrNeighborhoodPrimary
		,AddrStateAbbr
		,Title
		,Channel
		,PropertyType
		,Bedroom
		,BathsFull
		,BathsPartial
		,SqFeetInterior
		,CommentsLong
		,Price
		,PricePer
		,ExpirationDate
		,Category
		,ContactName
		,ContactEmail
		,ContactPhone
		,PropertyThumbnail
		,IdWeb
		,DataSourceType
		,LifeStyle
		,Latitude
		,Longitude
		,DateCreated
		,DateLastUpdated
		)
	SELECT IdPocketListing
		,IdAccountGroup
		,IdAccount
		,ISNULL(IdAgent, '')
		,AccountHierarchy
		,ISNULL(Active, 0)
		,Address
		,AddrCity
		,AddrState
		,AddrCounty
		,AddrZip
		,AddrCountry
		,AddrDisplay
		,AddrNeighborhood
		,AddrNeighborhoodPrimary
		,AddrStateAbbr
		,Title
		,Channel
		,PropertyType
		,Bedroom
		,BathsFull
		,BathsPartial
		,SqFeetInterior
		,CommentsLong
		,Price
		,PricePer
		,ExpirationDate
		,Category
		,ContactName
		,ContactEmail
		,ContactPhone
		,(
			SELECT c.value
			FROM (
				SELECT DISTINCT A.IdPocketListing
					,B.[Value]
					,ROW_NUMBER() OVER (
						PARTITION BY A.IdPocketListing ORDER BY B.value ASC
						) AS [RowNo]
				FROM [Pocket_Listings_CLM_10400] A
				CROSS APPLY dbo.fn_split(A.photos, '^') B
				WHERE ISNULL(A.photos, '') <> ''
					AND A.IdPocketListing = D.IdPocketListing
				) C
			WHERE c.[RowNo] = 1
			)
		,IdWeb
		,DataSourceType
		,LifeStyle
		,Latitude
		,Longitude
		,DATEADD(DAY, - 120, GETDATE())
		,GETDATE()
	FROM [Pocket_Listings_CLM_10400] D

	SET IDENTITY_INSERT Listing_PocketListing OFF
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM [Pocket_Listings_CLM_10400]
		)
BEGIN
	INSERT INTO [$ListingsDatabase$].dbo.Enhanced_ListingsMultimedia (
		IdAccountGroup
		,IdListing
		,OrderNo
		,Path
		,IdAccount
		,Type
		)
	SELECT DISTINCT A.IdAccountGroup
		,CAST(CAST(A.IdPocketListing AS INT) AS NVARCHAR(200))
		,ROW_NUMBER() OVER (
			PARTITION BY A.IdPocketListing ORDER BY B.value ASC
			) AS [RowNo]
		,B.[Value]
		,A.IdAccount
		,1
	FROM [Pocket_Listings_CLM_10400] A
	CROSS APPLY dbo.fn_split(A.photos, '^') B
	WHERE ISNULL(A.photos, '') <> ''
END
GO