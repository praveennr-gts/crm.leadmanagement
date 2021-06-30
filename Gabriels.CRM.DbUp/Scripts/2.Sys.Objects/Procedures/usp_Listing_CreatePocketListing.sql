SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_CreatePocketListing] @IdAppUserContext INT
	,@AddrCity NVARCHAR(400) = NULL
	,@AddrCountry NVARCHAR(400) = NULL
	,@AddrCounty NVARCHAR(400) = NULL
	,@AddrDisplay NVARCHAR(600) = NULL
	,@Title NVARCHAR(200) = NULL
	,@AddrState NVARCHAR(400) = NULL
	,@AddrStateAbbr NVARCHAR(100) = NULL
	,@AddrZip NVARCHAR(50) = NULL
	,@Address NVARCHAR(600) = NULL
	,@AddrNeighborhood NVARCHAR(4000) = NULL
	,@AddrNeighborhoodPrimary NVARCHAR(4000) = NULL
	,@BathsFull INT = NULL
	,@BathsPartial INT = NULL
	,@Bedroom INT = NULL
	,@Category NVARCHAR(MAX) = NULL
	,@Channel VARCHAR(20) = NULL
	,@CommentsLong NVARCHAR(MAX) = NULL
	,@ContactEmail VARCHAR(150) = NULL
	,@ContactName VARCHAR(100) = NULL
	,@ContactPhone VARCHAR(100) = NULL
	,@LifeStyle NVARCHAR(4000) = NULL
	,@DataSourceType VARCHAR(200) = NULL
	,@PropertyType NVARCHAR(200) = NULL
	,@ExpirationDate NVARCHAR(300) = NULL
	,@IdWeb NVARCHAR(200) = NULL
	,@Price VARCHAR(100) = NULL
	,@PricePer VARCHAR(100) = NULL
	,@PropertyThumbnail NVARCHAR(600) = NULL
	,@SqFeetInterior NVARCHAR(100) = NULL
	,@CommentsAlternative VARCHAR(MAX) = NULL
	,@AdvertiserName NVARCHAR(200) = NULL
	,@LotSize NVARCHAR(100) = NULL
	,@OpenHouseDate NVARCHAR(300) = NULL
	,@OpenHouseDate2 NVARCHAR(300) = NULL
	,@UnitAptId NVARCHAR(300) = NULL
	,@BuiltYear INT = NULL
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@RecordType INT
		,@IdWebsite INT
		,@IdPocketIdlisting INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = IdAgent
		,@RecordType = RecordType
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @AccountHierarchy = AccountHierarchy
		,@IdWebsite = ClientIdWebSite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @RecordType = 2
	BEGIN
		SET @IdAgent = CONVERT(VARCHAR, @IdWebsite) + '-a-' + @IdAgent
	END
	ELSE
	BEGIN
		SET @IdAgent = ''
	END

	INSERT INTO dbo.Listing_PocketListing (
		IdAccountGroup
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
		,DateCreated
		,DateLastUpdated
		,CommentsAlternative
		,AdvertiserName
		,LotSize
		,OpenHouseDate
		,OpenHouseDate2
		,UnitAptId
		,BuiltYear
		)
	VALUES (
		@IdAccountGroup
		,@IdAccount
		,ISNULL(@IdAgent, '')
		,@AccountHierarchy
		,1
		,@Address
		,@AddrCity
		,@AddrState
		,@AddrCounty
		,@AddrZip
		,@AddrCountry
		,@AddrDisplay
		,@AddrNeighborhood
		,@AddrNeighborhoodPrimary
		,@AddrStateAbbr
		,@Title
		,@Channel
		,@PropertyType
		,@Bedroom
		,@BathsFull
		,@BathsPartial
		,@SqFeetInterior
		,@CommentsLong
		,@Price
		,@PricePer
		,@ExpirationDate
		,@Category
		,@ContactName
		,@ContactEmail
		,@ContactPhone
		,@PropertyThumbnail
		,@IdWeb
		,@DataSourceType
		,@LifeStyle
		,GETDATE()
		,GETDATE()
		,@CommentsAlternative
		,@AdvertiserName
		,@LotSize
		,@OpenHouseDate
		,@OpenHouseDate2
		,@UnitAptId
		,ISNULL(@BuiltYear,'')
		)

	SELECT SCOPE_IDENTITY() AS IdListing
END
GO
GRANT EXEC
	ON [dbo].[usp_Listing_CreatePocketListing]
	TO [CRM]