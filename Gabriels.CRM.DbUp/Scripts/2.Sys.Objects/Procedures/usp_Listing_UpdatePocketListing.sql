SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Listing_UpdatePocketListing] @IdAppUserContext INT
	,@IdListing INT
	,@Active BIT = NULL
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
	,@UnitAptId NVARCHAR(300)  = NULL
	,@BuiltYear INT = NULL
AS
BEGIN
	--06/17/15: CLM-1194 - Mauritius SIR would like Agents to be able to access Pocket Listings created by Brokers also
	----------------------------------------------------------------
	-- Temporary Variables
	----------------------------------------------------------------
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@AllowBrokerListingAccess INT = 0
		,@AccountHierarchy NVARCHAR(200)
		,@RecordType INT
		,@IdWebsite INT

	----------------------------------------------------------------
	-- Get Account Details
	----------------------------------------------------------------
	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = IdAgent
		,@RecordType = RecordType
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @IdWebsite = ClientIdWebSite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @RecordType = 2
	BEGIN
		SET @IdAgent = CAST(@IdWebsite AS VARCHAR(10)) + '-a-' + @IdAgent
	END
	ELSE
	BEGIN
		SET @IdAgent = ''
	END

	----------------------------------------------------------------
	-- Get Broker Pocket Listing Access Setting
	----------------------------------------------------------------
	SELECT @AllowBrokerListingAccess = 1
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND IdWebsite IN (487) --Mauritius SIR
		----------------------------------------------------------------
		-- Update Pocket Listing
		----------------------------------------------------------------

	IF @IdAccount IS NOT NULL
	BEGIN
		UPDATE dbo.Listing_PocketListing
		SET Active = ISNULL(@Active, Active)
			,Address = ISNULL(@Address, Address)
			,AddrCity = ISNULL(@AddrCity, AddrCity)
			,AddrState = ISNULL(@AddrState, AddrState)
			,AddrCounty = ISNULL(@AddrCounty, AddrCounty)
			,AddrZip = ISNULL(@AddrZip, AddrZip)
			,AddrCountry = ISNULL(@AddrCountry, AddrCountry)
			,AddrDisplay = ISNULL(@AddrDisplay, AddrDisplay)
			,AddrNeighborhood = ISNULL(@AddrNeighborhood, AddrNeighborhood)
			,AddrNeighborhoodPrimary = ISNULL(@AddrNeighborhoodPrimary, AddrNeighborhoodPrimary)
			,AddrStateAbbr = ISNULL(@AddrStateAbbr, AddrStateAbbr)
			,Title = ISNULL(@Title, Title)
			,Channel = ISNULL(@Channel, Channel)
			,PropertyType = ISNULL(@PropertyType, PropertyType)
			,Bedroom = ISNULL(@Bedroom, Bedroom)
			,BathsFull = ISNULL(@BathsFull, BathsFull)
			,BathsPartial = ISNULL(@BathsPartial, BathsPartial)
			,SqFeetInterior = ISNULL(@SqFeetInterior, SqFeetInterior)
			,CommentsLong = ISNULL(@CommentsLong, CommentsLong)
			,Price = ISNULL(@Price, Price)
			,PricePer = ISNULL(@PricePer, PricePer)
			,ExpirationDate = ISNULL(@ExpirationDate, ExpirationDate)
			,Category = ISNULL(@Category, Category)
			,ContactName = ISNULL(@ContactName, ContactName)
			,ContactEmail = ISNULL(@ContactEmail, ContactEmail)
			,ContactPhone = ISNULL(@ContactPhone, ContactPhone)
			,PropertyThumbnail = ISNULL(@PropertyThumbnail, PropertyThumbnail)
			,IdWeb = ISNULL(@IdWeb, IdWeb)
			,DataSourceType = ISNULL(@DataSourceType, DataSourceType)
			,LifeStyle = ISNULL(@LifeStyle, LifeStyle)
			,DateLastUpdated = GETDATE()
			,CommentsAlternative = ISNULL(@CommentsAlternative, CommentsAlternative)
			,AdvertiserName = ISNULL(@AdvertiserName, AdvertiserName)
			,LotSize = ISNULL(@LotSize, LotSize)
			,OpenHouseDate = ISNULL(@OpenHouseDate, OpenHouseDate)
			,OpenHouseDate2 = ISNULL(@OpenHouseDate2, OpenHouseDate2)
			,UnitAptId = ISNULL(@UnitAptId, UnitAptId)
			,BuiltYear = ISNULL(@BuiltYear, BuiltYear)
		WHERE (
				IdAccount = @IdAccount
				OR @IdAccount = 0
				OR AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND IdAccountGroup = @IdAccountGroup
			AND (
				IdAgent = ISNULL(@IdAgent, IdAgent) --Brokers access all listings and Agents access their own only
				OR (
					@AllowBrokerListingAccess = 1
					AND ISNULL(IdAgent, '') = ''
					)
				) --Agents can access Broker listings if setting is enabled
			AND IdPocketListing = @IdListing

	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_UpdatePocketListing
	TO [crm]