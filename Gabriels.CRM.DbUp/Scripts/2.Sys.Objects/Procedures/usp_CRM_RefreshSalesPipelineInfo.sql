SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_RefreshSalesPipelineInfo] @IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50) = NULL
		,@IdAppUser INT
		,@TotalAmountOfBuyersBudgets DECIMAL(14, 2)
		,@TotalRepresentedBuyers INT
		,@TotalAmountOfSellersHomePrices DECIMAL(14, 2)
		,@TotalRepresentedSellersListings INT
		,@TotalAmountOfSellersPocketListingPrices DECIMAL(14, 2)
		,@TotalRepresentedSellersPocketListings INT
		,@TotalAmountOfPendingHomeSalesForBuyers DECIMAL(14, 2)
		,@TotalPendingSalesForBuyers INT
		,@TotalAmountOfPendingHomeSalesForSellers DECIMAL(14, 2)
		,@TotalPendingSalesForSellers INT
		,@TotalAmountOfClosedHomeSalesForBuyers DECIMAL(14, 2)
		,@TotalClosedListingsForBuyers INT
		,@TotalAmountOfClosedHomeSalesForSellers DECIMAL(14, 2)
		,@TotalClosedListingsForSellers INT
		,@Commission DECIMAL(14, 2)
		,@IdWebsite INT
		,@AccountHierarchy VARCHAR(400)
		,@ClientIdWebsite INT
		,@TotalSellersWithListings INT

	SELECT @IdAccountGroup = a.IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount)
		,@IdAgent = CASE 
			WHEN a.RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
		,@IdAppUser = a.IdAppUser
		,@AccountHierarchy = a.AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts a
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
		,@ClientIdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT IdContactType
		,CASE 
			WHEN NAME = 'Seller'
				THEN 'S'
			ELSE 'B'
			END AS ContactType
	INTO #BuyerType
	FROM dbo.Contact_ContactTypes WITH (NOLOCK)
	WHERE NAME IN (
			'Residential Buyer'
			,'Commercial Buyer'
			,'International Buyer'
			,'Seller'
			,'Parents Buying'
			)

	SELECT a.IdContact
		,ISNULL(d.ResidentialBudget, d.CommercialBudget) AS 'Budget'
	INTO #Buyers
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.ContactTypes b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.#BuyerType c WITH (NOLOCK) ON b.IdContactType = c.IdContactType
	LEFT JOIN dbo.BuyerPreference d WITH (NOLOCK) ON a.IdContact = d.IdContact
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.Active = 1
		AND c.ContactType = 'B'
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)

	SELECT @TotalAmountOfBuyersBudgets = SUM(ISNULL(a.Budget, 0))
	FROM dbo.#Buyers a WITH (NOLOCK)

	SELECT @TotalRepresentedBuyers = Count(DISTINCT a.IdContact)
	FROM dbo.#Buyers a WITH (NOLOCK)

	SELECT @TotalAmountOfSellersPocketListingPrices = SUM(Convert(DECIMAL, ISNULL(replace(dbo.[udf_CRM_GetExtraInfoKeyValue_Price](ListingInfo, 'Price'), ',', ''), 0)))
	FROM dbo.Listing_PocketListing WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			OR AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND Active = 1
		AND dbo.[udf_CRM_GetExtraInfoKeyValue_Channel](ListingInfo, 'Channel') = '119603|Sales'
		AND IdAgent = ISNULL(@IdAgent, IdAgent)

	SELECT @TotalRepresentedSellersPocketListings = Count(*)
	FROM dbo.Listing_PocketListing WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			OR AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND Active = 1
		AND IdAgent = ISNULL(@IdAgent, IdAgent)
		AND dbo.[udf_CRM_GetExtraInfoKeyValue_Channel](ListingInfo, 'Channel') = '119603|Sales'

	SELECT d.IdLead
		,d.ContractPrice
		,d.IdDealType
		,d.IdDealStatus
		,'B' AS 'ContactType'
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
		AND e.ContactType = 'B'
		AND d.IdDealType IN (
			10
			,15
			,25
			,30
			)
		AND d.IdDealStatus NOT IN (30)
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
		,'S' AS 'ContactType'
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
		AND e.ContactType = 'S'
		AND d.IdDealType IN (
			10
			,15
			,25
			,30
			)
		AND d.IdDealStatus NOT IN (30)
		AND d.Active = 'Y'
		AND (
			',' + d.IdAgentBuy + ',' LIKE '%,' + @IdAgent + ',%'
			OR ',' + d.IdAgentList + ',' LIKE '%,' + @IdAgent + ',%'
			OR d.CreatedBy = ISNULL(@IdAppUser, d.CreatedBy)
			OR @IdAgent IS NULL
			)

	SELECT @TotalAmountOfPendingHomeSalesForBuyers = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE d.ContactType = 'B'
		AND d.IdDealType IN (
			10
			,15
			,25
			,30
			)
		AND d.IdDealStatus <> 20

	SELECT @TotalPendingSalesForBuyers = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE d.ContactType = 'B'
		AND d.IdDealType IN (
			10
			,15
			,25
			,30
			)
		AND d.IdDealStatus <> 20

	SELECT @TotalAmountOfPendingHomeSalesForSellers = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'S'
		AND d.IdDealType IN (
			10
			,15
			,25
			,30
			)
		AND d.IdDealStatus <> 20

	SELECT @TotalPendingSalesForSellers = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'S'
		AND d.IdDealType IN (
			10
			,15
			,25
			,30
			)
		AND d.IdDealStatus <> 20

	SELECT @TotalAmountOfClosedHomeSalesForBuyers = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'B'
		AND d.IdDealType IN (
			10
			,15
			,25
			,30
			)
		AND d.IdDealStatus = 20

	SELECT @TotalClosedListingsForBuyers = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'B'
		AND d.IdDealType IN (
			10
			,15
			,25
			,30
			)
		AND d.IdDealStatus = 20

	SELECT @TotalAmountOfClosedHomeSalesForSellers = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'S'
		AND d.IdDealType IN (
			10
			,15
			,25
			,30
			)
		AND d.IdDealStatus = 20

	SELECT @TotalClosedListingsForSellers = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'S'
		AND d.IdDealType IN (
			10
			,15
			,25
			,30
			)
		AND d.IdDealStatus = 20

	SELECT @Commission = SUM(d.Commision)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE d.IdDealType IN (
			10
			,15
			,25
			,30
			)
		AND d.IdDealStatus = 20

	-------
	SELECT @TotalRepresentedSellersListings = SalesListingCount
	FROM ClientBrokerListingCount WITH (NOLOCK)
	WHERE IdWebsite = CASE 
			WHEN @IdAccountGroup = 170
				THEN @ClientIdWebsite
			ELSE @IdWebsite
			END
		AND IdAgent = ISNULL(@IdAgent, '')

	SELECT a.IdContact
		,ISNULL(e.price, ISNULL(c.MaxPrice, 0)) AS 'Price'
	INTO #Sellers
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.ContactTypes b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.SellerListingPreference c WITH (NOLOCK) ON a.Idcontact = c.IdContact
	INNER JOIN dbo.#BuyerType d WITH (NOLOCK) ON b.IdContactType = d.IdContactType
	INNER JOIN dbo.ListingDetails_MarketPulse e WITH (NOLOCK) ON c.IdListing = e.IdListing
		AND e.CodeListingType = 'S'
		AND e.IdWebsite = @ClientIdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND a.Active = 1
		AND d.ContactType = 'S'
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)

	SELECT @TotalAmountOfSellersHomePrices = SUM(ISNULL(Price, 0))
	FROM dbo.#Sellers WITH (NOLOCK)

	SELECT @TotalSellersWithListings = Count(DISTINCT IdContact)
	FROM dbo.#Sellers WITH (NOLOCK)

	INSERT INTO Cache_SalesPipelineInfo
	SELECT @IdWebsite AS IdWebsite
		,ISNULL(@IdAgent, '') AS IdAgent
		,@IdAccountGroup AS IdAccountGroup
		,@IdAccount AS IdAccount
		,@StartDate AS StartDate
		,@EndDate AS EndDate
		,ISNULL(@TotalAmountOfBuyersBudgets, 0) AS TotalAmountOfBuyersBudgets
		,@TotalRepresentedBuyers AS TotalRepresentedBuyers
		,ISNULL(@TotalAmountOfSellersHomePrices, 0) AS TotalAmountOfSellersHomePrices
		,@TotalRepresentedSellersListings AS TotalRepresentedSellersListings
		,ISNULL(@TotalAmountOfSellersPocketListingPrices, 0) AS TotalAmountOfSellersPocketListingPrices
		,@TotalRepresentedSellersPocketListings AS TotalRepresentedSellersPocketListings
		,ISNULL(@TotalAmountOfPendingHomeSalesForBuyers, 0) AS TotalAmountOfPendingHomeSalesForBuyers
		,@TotalPendingSalesForBuyers AS TotalPendingSalesForBuyers
		,ISNULL(@TotalAmountOfPendingHomeSalesForSellers, 0) AS TotalAmountOfPendingHomeSalesForSellers
		,@TotalPendingSalesForSellers AS TotalPendingSalesForSellers
		,ISNULL(@TotalAmountOfClosedHomeSalesForBuyers, 0) AS TotalAmountOfClosedHomeSalesForBuyers
		,@TotalClosedListingsForBuyers AS TotalClosedListingsForBuyers
		,ISNULL(@TotalAmountOfClosedHomeSalesForSellers, 0) AS TotalAmountOfClosedHomeSalesForSellers
		,@TotalClosedListingsForSellers AS TotalClosedListingsForSellers
		,@Commission AS Commission
		,GetDate()
		,@AccountHierarchy
		,@TotalSellersWithListings AS TotalSellersWithListings
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_RefreshSalesPipelineInfo
	TO [crm]