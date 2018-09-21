IF OBJECT_ID('usp_CRM_GetRentalsPipelineInfo') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRentalsPipelineInfo
GO

CREATE PROCEDURE usp_CRM_GetRentalsPipelineInfo @IdAppUserContext INT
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

	SELECT @IdAccountGroup = b.IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount)
		,@IdAgent = CASE 
			WHEN b.RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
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
		,a.Budget
	INTO #RenterContacts
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.ContactTypes b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.#BuyerType c WITH (NOLOCK) ON b.IdContactType = c.IdContactType
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND a.Active = 1
		AND a.DateCreated >= @StartDate
		AND a.DateCreated <= @EndDate
		AND c.ContactType = 'R'

	SELECT @TotalAmountOfRentersBudgets = SUM(ISNULL(a.Budget, 0))
	FROM dbo.#RenterContacts a WITH (NOLOCK)

	SELECT @TotalRepresentedRenters = Count(DISTINCT a.IdContact)
	FROM dbo.#RenterContacts a WITH (NOLOCK)

	SELECT @TotalAmountOfLandlordsHomePrices = SUM(ISNULL(b.MaxPrice, 0))
	FROM dbo.#RenterContacts a WITH (NOLOCK)
	INNER JOIN dbo.RenterPreference b WITH (NOLOCK) ON a.Idcontact = b.IdContact

	SELECT @TotalAmountOfLandlordsPocketListingPrices = SUM(Convert(DECIMAL, ISNULL(dbo.[udf_CRM_GetExtraInfoKeyValue_Price](ListingInfo, 'Price'), 0)))
	FROM dbo.Listing_PocketListing WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND Active = 'Y'
		AND dbo.[udf_CRM_GetExtraInfoKeyValue_Channel](ListingInfo, 'Channel') = '119604|Rentals'

	SELECT @TotalRepresentedLandlordsPocketListings = Count(*)
	FROM dbo.Listing_PocketListing WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND Active = 'Y'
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
			)
		AND a.Active = 1
		AND d.DateCreated >= @StartDate
		AND d.DateCreated <= @EndDate
		AND e.ContactType = 'R'
		AND d.IdDealType = 20
		AND d.IdDealStatus IN (
			10
			,20
			)
		AND d.Active = 'Y'
	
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
			)
		AND a.Active = 1
		AND d.DateCreated >= @StartDate
		AND d.DateCreated <= @EndDate
		AND e.ContactType = 'L'
		AND d.IdDealType = 20
		AND d.IdDealStatus IN (
			10
			,20
			)
		AND d.Active = 'Y'

	SELECT @TotalAmountOfPendingHomeSalesForRenters = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE d.ContactType = 'R'
		AND d.IdDealType = 20
		AND d.IdDealStatus = 10

	SELECT @TotalPendingSalesForRenters = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE d.ContactType = 'R'
		AND d.IdDealType = 20
		AND d.IdDealStatus = 10
		AND (
			d.IdAgentBuy = ISNULL(@IdAgent, d.IdAgentBuy)
			OR d.IdAgentList = ISNULL(@IdAgent, d.IdAgentList)
			)

	SELECT @TotalAmountOfPendingHomeSalesForLandlords = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'L'
		AND d.IdDealType = 20
		AND d.IdDealStatus = 10

	SELECT @TotalPendingSalesForLandlords = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'L'
		AND d.IdDealType = 20
		AND d.IdDealStatus = 10
		AND (
			d.IdAgentBuy = ISNULL(@IdAgent, d.IdAgentBuy)
			OR d.IdAgentList = ISNULL(@IdAgent, d.IdAgentList)
			)

	SELECT @TotalAmountOfClosedHomeSalesForRenters = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'R'
		AND d.IdDealType = 20
		AND d.IdDealStatus = 20

	SELECT @TotalClosedListingsForRenters = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'R'
		AND d.IdDealType = 20
		AND d.IdDealStatus = 20
		AND (
			d.IdAgentBuy = ISNULL(@IdAgent, d.IdAgentBuy)
			OR d.IdAgentList = ISNULL(@IdAgent, d.IdAgentList)
			)

	SELECT @TotalAmountOfClosedHomeSalesForLandlords = SUM(ISNULL(d.ContractPrice, 0))
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'L'
		AND d.IdDealType = 20
		AND d.IdDealStatus = 20

	SELECT @TotalClosedListingsForLandlords = count(d.IdLead)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE ContactType = 'L'
		AND d.IdDealType = 20
		AND d.IdDealStatus = 20
		AND (
			d.IdAgentBuy = ISNULL(@IdAgent, d.IdAgentBuy)
			OR d.IdAgentList = ISNULL(@IdAgent, d.IdAgentList)
			)

	SELECT @Commission = SUM(d.Commision)
	FROM dbo.#Deals d WITH (NOLOCK)
	WHERE d.IdDealType = 20
		AND d.IdDealStatus = 20

	IF @IdAccountGroup = 10
	BEGIN
		SELECT @TotalRepresentedLandlordsListings = Count(a.IdListing)
		FROM [ext].[vw_SIR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		INNER JOIN [ext].[vw_SIR_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_SIR_Endeca_ListingsAgents] c WITH (NOLOCK) ON a.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE IdWebSite = @IdWebsite
			AND DataSourceType = 640
			AND (
				c.Value LIKE '%' + @IdAgent + '%'
				OR @IdAgent IS NULL
				)
			AND b.CodeListingType = 'R'
	END
	ELSE IF @IdAccountGroup = 170
	BEGIN
		SELECT @TotalRepresentedLandlordsListings = Count(a.IdListing)
		FROM [ext].[vw_CIRE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		INNER JOIN [ext].[vw_CIRE_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_CIRE_Endeca_ListingsAgents] c WITH (NOLOCK) ON a.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE IdWebSite = @IdWebsite
			AND DataSourceType = 640
			AND (
				c.Value LIKE '%' + @IdAgent + '%'
				OR @IdAgent IS NULL
				)
			AND b.CodeListingType = 'R'
	END
	ELSE IF @IdAccountGroup = 526
	BEGIN
		SELECT @TotalRepresentedLandlordsListings = Count(a.IdListing)
		FROM [ext].[vw_DE_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		INNER JOIN [ext].[vw_DE_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_DE_Endeca_ListingsAgents] c WITH (NOLOCK) ON a.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE IdWebSite = @IdWebsite
			AND DataSourceType = 640
			AND (
				c.Value LIKE '%' + @IdAgent + '%'
				OR @IdAgent IS NULL
				)
			AND b.CodeListingType = 'R'
	END
	ELSE IF @IdAccountGroup = 279
	BEGIN
		SELECT @TotalRepresentedLandlordsListings = Count(a.IdListing)
		FROM [ext].[vw_TTR_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		INNER JOIN [ext].[vw_TTR_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_TTR_Endeca_ListingsAgents] c WITH (NOLOCK) ON a.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE IdWebSite = @IdWebsite
			AND DataSourceType = 640
			AND (
				c.Value LIKE '%' + @IdAgent + '%'
				OR @IdAgent IS NULL
				)
			AND b.CodeListingType = 'R'
	END
	ELSE
	BEGIN
		SELECT @TotalRepresentedLandlordsListings = Count(a.IdListing)
		FROM [ext].[vw_IB_Endeca_ListingsByIdWebsite] a WITH (NOLOCK)
		INNER JOIN [ext].[vw_IB_Endeca_Listings] b WITH (NOLOCK) ON a.IdListing = b.IdListing
		LEFT JOIN [ext].[vw_IB_Endeca_ListingsAgents] c WITH (NOLOCK) ON a.IdListing_Web = c.IdListing_Web
			AND c.FieldName = 'IdAgents'
		WHERE IdWebSite = @IdWebsite
			AND DataSourceType = 640
			AND (
				c.Value LIKE '%' + @IdAgent + '%'
				OR @IdAgent IS NULL
				)
			AND b.CodeListingType = 'R'
	END

	SELECT ISNULL(@TotalAmountOfRentersBudgets, 0) AS TotalAmountOfRentersBudgets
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
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRentalsPipelineInfo
	TO [crm]