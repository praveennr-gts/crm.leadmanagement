SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_RefreshRentalsPipelineInfo') IS NOT NULL
	DROP PROCEDURE usp_CRM_RefreshRentalsPipelineInfo
GO

CREATE PROCEDURE [dbo].[usp_CRM_RefreshRentalsPipelineInfo] @IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50) = NULL
		,@IdAppUser INT
		,@TotalAmountOfRentersBudgets DECIMAL(14, 2)
		,@TotalRepresentedRenters INT
		,@TotalAmountOfLandlordsHomePrices DECIMAL(14, 2)
		,@TotalRepresentedLandlordsListings INT
		,@TotalAmountOfLandlordsPocketListingPrices DECIMAL(14, 2)
		,@TotalRepresentedLandlordsPocketListings INT
		,@TotalAmountOfPendingHomeSalesForRenters DECIMAL(14, 2)
		,@TotalPendingSalesForRenters INT
		,@TotalAmountOfPendingHomeSalesForLandlords DECIMAL(14, 2)
		,@TotalPendingSalesForLandlords INT
		,@TotalAmountOfClosedHomeSalesForRenters DECIMAL(14, 2)
		,@TotalClosedListingsForRenters INT
		,@TotalAmountOfClosedHomeSalesForLandlords DECIMAL(14, 2)
		,@TotalClosedListingsForLandlords INT
		,@Commission DECIMAL(14, 2)
		,@IdWebsite INT
		,@AccountHierarchy VARCHAR(400)
		,@ClientIdWebsite INT

	SELECT @IdAccountGroup = b.IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount)
		,@IdAgent = CASE 
			WHEN b.RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@IdAppUser = b.IdAppUser
		,@AccountHierarchy = b.AccountHierarchy
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
		,@ClientIdWebsite = ClientIdWebSite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT IdContactType
		,CASE 
			WHEN NAME = 'Renter'
				THEN 'R'
			ELSE 'L'
			END AS ContactType
	INTO #BuyerType
	FROM dbo.Contact_ContactTypes WITH (NOLOCK)
	WHERE NAME IN (
			'Renter'
			,'Landlord'
			)

	SELECT a.Idcontact
		,d.Budget
	INTO #RenterContacts
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.ContactTypes b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.#BuyerType c WITH (NOLOCK) ON b.IdContactType = c.IdContactType
	LEFT JOIN dbo.RenterPreference d WITH (NOLOCK) ON a.IdContact = d.IdContact
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.Active = 1
		AND c.ContactType = 'R'
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)

	SELECT a.Idcontact
		,ISNULL(d.MaxPrice, 0) AS 'Budget'
	INTO #LandLordContacts
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.ContactTypes b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.#BuyerType c WITH (NOLOCK) ON b.IdContactType = c.IdContactType
	LEFT JOIN dbo.LandlordPreference d WITH (NOLOCK) ON a.IdContact = d.IdContact
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.Active = 1
		AND c.ContactType = 'L'
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)

	SELECT @TotalAmountOfRentersBudgets = SUM(ISNULL(a.Budget, 0))
	FROM dbo.#RenterContacts a WITH (NOLOCK)

	SELECT @TotalRepresentedRenters = Count(DISTINCT a.IdContact)
	FROM dbo.#RenterContacts a WITH (NOLOCK)

	SELECT @TotalAmountOfLandlordsPocketListingPrices = SUM(Convert(DECIMAL, ISNULL(dbo.[udf_CRM_GetExtraInfoKeyValue_Price](ListingInfo, 'Price'), 0)))
	FROM dbo.Listing_PocketListing WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			OR AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND Active = 1
		AND dbo.[udf_CRM_GetExtraInfoKeyValue_Channel](ListingInfo, 'Channel') = '119604|Rentals'
		AND IdAgent = ISNULL(@IdAgent, IdAgent)

	SELECT @TotalRepresentedLandlordsPocketListings = Count(*)
	FROM dbo.Listing_PocketListing WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			OR AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND Active = 1
		AND IdAgent = ISNULL(@IdAgent, IdAgent)
		AND dbo.[udf_CRM_GetExtraInfoKeyValue_Channel](ListingInfo, 'Channel') = '119604|Rentals'

	SELECT d.IdLead
		,d.ContractPrice
		,d.IdDealType
		,d.IdDealStatus
		,'R' AS 'ContactType'
		,ISNULL(d.CommissionBuy, 0) + ISNULL(d.CommissionList, 0) AS Commision
		,d.IdAgentBuy
		,d.IdAgentList
	INTO #Deals
	FROM dbo.Deal d WITH (NOLOCK)
	INNER JOIN dbo.Lead c WITH (NOLOCK) ON c.IdLead = d.IdLead
	INNER JOIN dbo.Contact a WITH (NOLOCK) ON a.IdContact = c.IdContact
	INNER JOIN dbo.ContactTypes b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.#BuyerType e ON b.IdContactType = e.IdContactType
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.Active = 1
		AND d.DateCreated >= @StartDate
		AND d.DateCreated <= @EndDate
		AND e.ContactType = 'R'
		AND d.IdDealType IN (
			20
			,35
			,40
			,45
			)
		AND d.IdDealStatus IN (
			10
			,20
			,40
			,70
			,50
			,60
			,80
			,90
			,95
			)
		AND d.Active = 'Y'
		AND (
			',' + d.IdAgentBuy + ',' LIKE '%,' + @IdAgent + ',%'
			OR ',' + d.IdAgentList + ',' LIKE '%,' + @IdAgent + ',%'
			OR d.CreatedBy = ISNULL(@IdAppUser, d.CreatedBy)
			OR @IdAgent IS NULL
			)
	
	UNION
	
	SELECT d.IdLead
		,d.ContractPrice
		,d.IdDealType
		,d.IdDealStatus
		,'L' AS 'ContactType'
		,ISNULL(d.CommissionBuy, 0) + ISNULL(d.CommissionList, 0) AS Commision
		,d.IdAgentBuy
		,d.IdAgentList
	FROM dbo.Deal d WITH (NOLOCK)
	INNER JOIN dbo.Lead c WITH (NOLOCK) ON c.IdLead = d.IdLead
	INNER JOIN dbo.Contact a WITH (NOLOCK) ON a.IdContact = c.IdContact
	INNER JOIN dbo.ContactTypes b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.#BuyerType e ON b.IdContactType = e.IdContactType
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.Active = 1
		AND d.DateCreated >= @StartDate
		AND d.DateCreated <= @EndDate
		AND e.ContactType = 'L'
		AND d.IdDealType IN (
			20
			,35
			,40
			,45
			)
		AND d.IdDealStatus IN (
			10
			,20
			,40
			,70
			,50
			,60
			,80
			,90
			,95
			)
		AND d.Active = 'Y'
		AND (
			',' + d.IdAgentBuy + ',' LIKE '%,' + @IdAgent + ',%'
			OR ',' + d.IdAgentList + ',' LIKE '%,' + @IdAgent + ',%'
			OR d.CreatedBy = ISNULL(@IdAppUser, d.CreatedBy)
			OR @IdAgent IS NULL
			)

	SELECT @TotalAmountOfPendingHomeSalesForRenters = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE d.ContactType = 'R'
		AND d.IdDealType IN (
			20
			,35
			,40
			,45
			)
		AND d.IdDealStatus IN (
			10
			,40
			,50
			,60
			,80
			,95
			)

	SELECT @TotalPendingSalesForRenters = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE d.ContactType = 'R'
		AND d.IdDealType IN (
			20
			,35
			,40
			,45
			)
		AND d.IdDealStatus IN (
			10
			,40
			,50
			,60
			,80
			,95
			)

	SELECT @TotalAmountOfPendingHomeSalesForLandlords = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'L'
		AND d.IdDealType IN (
			20
			,35
			,40
			,45
			)
		AND d.IdDealStatus IN (
			10
			,40
			,50
			,60
			,80
			,95
			)

	SELECT @TotalPendingSalesForLandlords = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'L'
		AND d.IdDealType IN (
			20
			,35
			,40
			,45
			)
		AND d.IdDealStatus IN (
			10
			,40
			,50
			,60
			,80
			,95
			)

	SELECT @TotalAmountOfClosedHomeSalesForRenters = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'R'
		AND d.IdDealType IN (
			20
			,35
			,40
			,45
			)
		AND d.IdDealStatus IN (
			20
			,70
			,90
			)

	SELECT @TotalClosedListingsForRenters = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'R'
		AND d.IdDealType IN (
			20
			,35
			,40
			,45
			)
		AND d.IdDealStatus IN (
			20
			,70
			,90
			)

	SELECT @TotalAmountOfClosedHomeSalesForLandlords = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'L'
		AND d.IdDealType IN (
			20
			,35
			,40
			,45
			)
		AND d.IdDealStatus IN (
			20
			,70
			,90
			)

	SELECT @TotalClosedListingsForLandlords = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'L'
		AND d.IdDealType IN (
			20
			,35
			,40
			,45
			)
		AND d.IdDealStatus IN (
			20
			,70
			,90
			)

	SELECT @Commission = SUM(d.Commision)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE d.IdDealType IN (
			20
			,35
			,40
			,45
			)
		AND d.IdDealStatus IN (
			20
			,70
			,90
			)

	SELECT @TotalRepresentedLandlordsListings = RentalListingCount
	FROM ClientBrokerListingCount WITH (NOLOCK)
	WHERE IdWebSite = CASE 
			WHEN @IdAccountGroup = 170
				THEN @ClientIdWebsite
			ELSE @IdWebsite
			END
		AND IdAgent = ISNULL(@IdAgent, '')

	SELECT @TotalAmountOfLandlordsHomePrices = SUM(ISNULL(e.price, ISNULL(b.MaxPrice, 0)))
	FROM dbo.#LandLordContacts a WITH (NOLOCK)
	INNER JOIN dbo.LandlordPreference b WITH (NOLOCK) ON a.Idcontact = b.IdContact
	LEFT JOIN dbo.ListingDetails_MarketPulse e WITH (NOLOCK) ON b.IdListing = e.IdListing
		AND e.CodeListingType IN (
			'R'
			,'V'
			)

	INSERT INTO Cache_RentalsPipelineInfo
	SELECT @IdWebsite AS IdWebsite
		,ISNULL(@IdAgent, '') AS IdAgent
		,@IdAccountGroup AS IdAccountGroup
		,@IdAccount AS IdAccount
		,@StartDate AS StartDate
		,@EndDate AS EndDate
		,ISNULL(@TotalAmountOfRentersBudgets, 0) AS TotalAmountOfRentersBudgets
		,@TotalRepresentedRenters AS TotalRepresentedRenters
		,ISNULL(@TotalAmountOfLandlordsHomePrices, 0) AS TotalAmountOfLandlordsHomePrices
		,@TotalRepresentedLandlordsListings AS TotalRepresentedLandlordsListings
		,ISNULL(@TotalAmountOfLandlordsPocketListingPrices, 0) AS TotalAmountOfLandlordsPocketListingPrices
		,@TotalRepresentedLandlordsPocketListings AS TotalRepresentedLandlordsPocketListings
		,ISNULL(@TotalAmountOfPendingHomeSalesForRenters, 0) AS TotalAmountOfPendingHomeSalesForRenters
		,@TotalPendingSalesForRenters AS TotalPendingSalesForRenters
		,ISNULL(@TotalAmountOfPendingHomeSalesForLandlords, 0) AS TotalAmountOfPendingHomeSalesForLandlords
		,@TotalPendingSalesForLandlords AS TotalPendingSalesForLandlords
		,ISNULL(@TotalAmountOfClosedHomeSalesForRenters, 0) AS TotalAmountOfClosedHomeSalesForRenters
		,@TotalClosedListingsForRenters AS TotalClosedListingsForRenters
		,ISNULL(@TotalAmountOfClosedHomeSalesForLandlords, 0) AS TotalAmountOfClosedHomeSalesForLandlords
		,@TotalClosedListingsForLandlords AS TotalClosedListingsForLandlords
		,ISNULL(@Commission, 0) AS Commission
		,GetDate()
		,@AccountHierarchy
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_RefreshRentalsPipelineInfo
	TO [crm]