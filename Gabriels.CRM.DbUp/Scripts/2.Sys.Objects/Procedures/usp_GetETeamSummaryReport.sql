SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_GetETeamSummaryReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT = 0
	,@IdOffice VARCHAR(20) = NULL
	,@IdAgent NVARCharTVP ReadOnly
	,@IdLeadType IntTVP ReadOnly
	,@IdAppUserETeamMember INT = NULL
	,@IdContactType IntTVP ReadOnly
	,@IdPropertyType INT = NULL
	,@Country VARCHAR(100) = NULL
	,@HasDeals INT = - 1
	,@IdContactStatus IntTVP ReadOnly
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdAppUserCityRealtyMember INT = NULL
	,@IdDealStatus INT = 0
	,@IdRegion INT = NULL
AS
BEGIN
	IF (
			@StartDate IS NULL
			OR @EndDate IS NULL
			)
	BEGIN
		SELECT '<span style=''display: block;text-align:center''>Date interval must be added in order to see results</span>' Message

		RETURN
	END

	DECLARE @IdAccountGroup1 INT = NULL
		,@IdAccount1 INT = NULL
		,@IdWebsite_Status INT = 0
		,@IdAgentUserCityRealtyMember VARCHAR(30) = NULL
		,@RegionName VARCHAR(300)
	DECLARE @AccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

	SELECT @RegionName = RegionName
	FROM Regions
	WHERE IdRegion = @IdRegion

	INSERT INTO @AccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND B.IdRegion = @IdRegion

	SELECT @IdWebsite_Status = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @IdAgentUserCityRealtyMember = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUserCityRealtyMember
		AND DefaultContext = 1

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_ContactStatus WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite_Status
			)
		SET @IdWebsite_Status = 0

	CREATE TABLE #AccountValues (
		IdNo INT IDENTITY(1, 1)
		,Value VARCHAR(50)
		)

	INSERT INTO #AccountValues (Value)
	SELECT Value
	FROM dbo.Split(@IdOffice, '^')

	SELECT @IdAccountGroup1 = Value
	FROM #AccountValues
	WHERE IdNo = 1

	SELECT @IdAccount1 = Value
	FROM #AccountValues
	WHERE IdNo = 2

	SELECT a.IdContact
		,b.IdLead
		,a.FirstName
		,a.LastName
		,a.AccountHierarchy
		,a.DateCreated
		,a.IdAccountGroup
		,a.IdAccount
		,b.IdLeadType
		,a.IdContactStatus
		,a.IdAgent
		,b.Referral
		,a.IdAppUserConsultant
	INTO #contactreport
	FROM Contact a WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	WHERE A.Active = 1
		AND a.IdAccountGroup = ISNULL(@IdAccountGroup1, @IdAccountGroup)
		AND a.IdAccount = ISNULL(@IdAccount1, a.IdAccount)
		AND B.LeadFlag = 'Company Lead'
		AND CONVERT(VARCHAR, a.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, a.DateCreated, 101) <= @EndDate

	SELECT DISTINCT a.Idcontact
		,a.IdLead
		,ISNULL(a.FirstName, '') + ' ' + ISNULL(a.LastName, '') AS Name
		,ISNULL((CONVERT(MONEY, a.Referral)), de.ReferralAmount) AS 'Referral Value'
		,f.NAME AS 'ContactType'
	INTO #TotalReferrals
	FROM #contactreport a WITH (NOLOCK)
	INNER JOIN ContactTypes e WITH (NOLOCK) ON a.IdContact = e.IdContact
	INNER JOIN Contact_ContactTypes f WITH (NOLOCK) ON e.IdContactType = f.IdContactType
	INNER JOIN dbo.Configuration_ContactStatus ls WITH (NOLOCK) ON a.IdContactStatus = ls.IdContactStatus
		AND ls.IdWebsite = @IdWebsite_Status
	INNER JOIN dbo.Configuration_LeadTypes lt WITH (NOLOCK) ON a.IdLeadType = lt.IdLeadType
	LEFT JOIN dbo.Cache_Agent caa WITH (NOLOCK) ON a.IdAgent = caa.IdAgent
	LEFT JOIN dbo.Cache_ParentAccounts cpa WITH (NOLOCK) ON caa.IdAccountGroup = cpa.IdAccountGroup
		AND caa.IdAccount = cpa.IdAccount
	LEFT JOIN dbo.Appuser apu WITH (NOLOCK) ON a.IdAppUserConsultant = apu.IdAppUser
	LEFT JOIN dbo.ContactTypes cte WITH (NOLOCK) ON a.IdContact = cte.IdContact
	LEFT JOIN dbo.Deal de WITH (NOLOCK) ON a.IdLead = de.IdLead
		AND de.Active = 'Y'
	LEFT JOIN dbo.ContactPropertyType cpt WITH (NOLOCK) ON a.IdContact = cpt.IdContact
	LEFT JOIN (
		SELECT IdContact
			,Country
			,ROW_NUMBER() OVER (
				PARTITION BY IdContact ORDER BY IdContactAddress
				) AS RowNo
		FROM dbo.ContactAddresses WITH (NOLOCK)
		) ca ON a.IdContact = ca.IdContact
		AND RowNo = 1
	LEFT JOIN ContactSecondaryOwners cso WITH (NOLOCK) ON a.IdContact = cso.IdContact
	LEFT JOIN @AccountHierarchy AH ON AH.IdAccountGroup = a.IdAccountGroup
	WHERE (
			a.IdAgent IN (
				SELECT Value
				FROM @IdAgent
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdAgent
				)
			)
		AND (
			lt.IdLeadType IN (
				SELECT Value
				FROM @IdLeadType
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdLeadType
				)
			)
		AND (
			cte.IdContactType IN (
				SELECT Value
				FROM @IdContactType
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdContactType
				)
			)
		AND (
			ls.IdContactStatus IN (
				SELECT Value
				FROM @IdContactStatus
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdContactStatus
				)
			)
		AND (
			(
				@HasDeals = 0
				AND de.IdDeal IS NULL
				)
			OR (
				@HasDeals = 1
				AND de.IdDeal IS NOT NULL
				)
			OR @HasDeals = - 1
			)
		AND (
			ISNULL(@IdPropertyType, '') = ''
			OR (
				ISNULL(@IdPropertyType, '') <> ''
				AND cpt.IdPropertyType = @IdPropertyType
				)
			)
		AND (
			ISNULL(@Country, '') = ''
			OR (
				ISNULL(@Country, '') <> ''
				AND ca.Country = @Country
				)
			)
		AND (
			ISNULL(@IdAgentUserCityRealtyMember, '') = ''
			OR (
				ISNULL(@IdAgentUserCityRealtyMember, '') <> ''
				AND cso.IdAgent = @IdAgentUserCityRealtyMember
				)
			)
		AND (
			ISNULL(@IdAppUserETeamMember, '') = ''
			OR (
				ISNULL(@IdAppUserETeamMember, '') <> ''
				AND cso.IdAppUser = @IdAppUserETeamMember
				)
			)
		AND (
			ISNULL(@IdDealStatus, 0) = 0
			OR (
				ISNULL(@IdDealStatus, 0) <> 0
				AND de.IdDealStatus = @IdDealStatus
				)
			)
		AND (
			ISNULL(@IdRegion, '') = ''
			OR (
				ISNULL(@IdRegion, '') <> ''
				AND a.AccountHierarchy LIKE AH.AccountHierarchy + '%'
				)
			)
		AND CONVERT(VARCHAR, a.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, a.DateCreated, 101) <= @EndDate

	SELECT DISTINCT a.Idcontact
		,b.IdLead
		,d.IdDeal
		,f.NAME AS 'ContactType'
	INTO #TotalDeals
	FROM Deal d WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON d.IdLead = b.IdLead
		AND b.LeadFlag = 'Company Lead'
	INNER JOIN Contact a WITH (NOLOCK) ON b.IdContact = a.IdContact
	INNER JOIN ContactTypes e WITH (NOLOCK) ON a.IdContact = e.IdContact
	INNER JOIN Contact_ContactTypes f WITH (NOLOCK) ON e.IdContactType = f.IdContactType
	INNER JOIN dbo.Configuration_ContactStatus ls WITH (NOLOCK) ON a.IdContactStatus = ls.IdContactStatus
		AND ls.IdWebsite = @IdWebsite_Status
	INNER JOIN dbo.LeadType lt WITH (NOLOCK) ON b.IdLeadType = lt.IdLeadType
	LEFT JOIN dbo.Cache_Agent caa WITH (NOLOCK) ON a.IdAgent = caa.IdAgent
	LEFT JOIN dbo.Cache_ParentAccounts cpa WITH (NOLOCK) ON caa.IdAccountGroup = cpa.IdAccountGroup
		AND caa.IdAccount = cpa.IdAccount
	LEFT JOIN dbo.Appuser apu WITH (NOLOCK) ON a.IdAppUserConsultant = apu.IdAppUser
	LEFT JOIN dbo.ContactTypes cte WITH (NOLOCK) ON a.IdContact = cte.IdContact
	LEFT JOIN dbo.Deal de WITH (NOLOCK) ON b.IdLead = de.IdLead
	LEFT JOIN dbo.ContactPropertyType cpt WITH (NOLOCK) ON a.IdContact = cpt.IdContact
	LEFT JOIN (
		SELECT IdContact
			,Country
			,ROW_NUMBER() OVER (
				PARTITION BY IdContact ORDER BY IdContactAddress
				) AS RowNo
		FROM dbo.ContactAddresses WITH (NOLOCK)
		) ca ON a.IdContact = ca.IdContact
		AND RowNo = 1
	LEFT JOIN ContactSecondaryOwners cso WITH (NOLOCK) ON a.IdContact = cso.IdContact
	LEFT JOIN @AccountHierarchy AH ON AH.IdAccountGroup = a.IdAccountGroup
	WHERE d.IdAccountGroup = ISNULL(@IdAccountGroup1, @IdAccountGroup)
		AND d.IdAccount = ISNULL(@IdAccount1, d.IdAccount)
		AND (
			a.IdAgent IN (
				SELECT Value
				FROM @IdAgent
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdAgent
				)
			)
		AND (
			lt.IdLeadType IN (
				SELECT Value
				FROM @IdLeadType
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdLeadType
				)
			)
		AND (
			cte.IdContactType IN (
				SELECT Value
				FROM @IdContactType
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdContactType
				)
			)
		AND (
			ls.IdContactStatus IN (
				SELECT Value
				FROM @IdContactStatus
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdContactStatus
				)
			)
		AND (
			(
				@HasDeals = 0
				AND de.IdDeal IS NULL
				)
			OR (
				@HasDeals = 1
				AND de.IdDeal IS NOT NULL
				)
			OR @HasDeals = - 1
			)
		AND (
			ISNULL(@IdPropertyType, '') = ''
			OR (
				ISNULL(@IdPropertyType, '') <> ''
				AND cpt.IdPropertyType = @IdPropertyType
				)
			)
		AND (
			ISNULL(@Country, '') = ''
			OR (
				ISNULL(@Country, '') <> ''
				AND ca.Country = @Country
				)
			)
		AND (
			ISNULL(@IdAgentUserCityRealtyMember, '') = ''
			OR (
				ISNULL(@IdAgentUserCityRealtyMember, '') <> ''
				AND cso.IdAgent = @IdAgentUserCityRealtyMember
				)
			)
		AND (
			ISNULL(@IdAppUserETeamMember, '') = ''
			OR (
				ISNULL(@IdAppUserETeamMember, '') <> ''
				AND cso.IdAppUser = @IdAppUserETeamMember
				)
			)
		AND (
			ISNULL(@IdDealStatus, 0) = 0
			OR (
				ISNULL(@IdDealStatus, 0) <> 0
				AND de.IdDealStatus = @IdDealStatus
				)
			)
		AND (
			ISNULL(@IdRegion, '') = ''
			OR (
				ISNULL(@IdRegion, '') <> ''
				AND a.AccountHierarchy LIKE AH.AccountHierarchy + '%'
				)
			)
		AND CONVERT(VARCHAR, d.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, d.DateCreated, 101) <= @EndDate

	SELECT DISTINCT IdContact
		,IdLead
		,[Referral Value]
	INTO #DistinctReferrals
	FROM #TotalReferrals

	DECLARE @TotalReferrals INT
		,@ReferralValue DECIMAL(16, 2)
		,@AverageReferralPrice DECIMAL(16, 2)
		,@NumberofBuyer INT
		,@NumberofRenter INT
		,@NumberofSeller INT
		,@TotalDeals INT
		,@TotalBuyerDeals INT
		,@TotalSales DECIMAL(16, 2)
		,@AverageSales DECIMAL(16, 2)
		,@ConversionRate DECIMAL(16, 4)
		,@DEAgentCommissionbase DECIMAL(16, 2)

	SELECT @TotalReferrals = count(DISTINCT Idcontact)
	FROM #TotalReferrals

	SELECT @ReferralValue = SUM([Referral Value])
	FROM #DistinctReferrals

	IF @TotalReferrals > 1
		SELECT @AverageReferralPrice = ISNULL(@ReferralValue, 0) / ISNULL(@TotalReferrals, 0)
	ELSE
		SET @AverageReferralPrice = 0

	SELECT @NumberofBuyer = Count(DISTINCT IdContact)
	FROM #TotalReferrals
	WHERE ContactType IN (
			'Residential Buyer'
			,'Commercial Buyer'
			,'International Buyer'
			)

	SELECT @NumberofRenter = Count(IdContact)
	FROM #TotalReferrals
	WHERE ContactType IN ('Renter')

	SELECT @NumberofSeller = Count(IdContact)
	FROM #TotalReferrals
	WHERE ContactType IN ('Seller')

	SELECT @TotalDeals = count(DISTINCT IdDeal)
	FROM #TotalDeals

	SELECT @TotalBuyerDeals = Count(DISTINCT IdDeal)
	FROM #TotalDeals
	WHERE ContactType IN (
			'Residential Buyer'
			,'Commercial Buyer'
			,'International Buyer'
			)

	SELECT @TotalSales = Sum(ContractPrice)
		,@AverageSales = Sum(ContractPrice) / count(a.IdDeal)
		,@DEAgentCommissionbase = sum(CommissionBuy + CommissionList)
	FROM Deal a
	INNER JOIN #TotalDeals b ON a.IdDeal = b.IdDeal
	WHERE IdDealStatus = 20

	IF @TotalReferrals > 0
		SET @ConversionRate = ISNULL(@TotalDeals, 0) / ISNULL(CAST(@TotalReferrals AS DECIMAL), 0)
	ELSE
		SET @ConversionRate = 0

	SELECT CASE 
			WHEN ISNULL(@IdRegion, '') <> ''
				THEN @RegionName + '</br>' + CAST(@TotalReferrals AS VARCHAR)
			ELSE CAST(@TotalReferrals AS VARCHAR)
			END AS 'Total # Unique Contacts'
		,ISNULL(@ReferralValue, 0) AS 'Referral Amount'
		,@NumberofBuyer AS 'Number of Buyer'
		,@NumberofRenter AS 'Number of Renter'
		,@NumberofSeller AS 'Number of Seller'
		,@TotalDeals AS 'Total Deals'
		,@TotalBuyerDeals AS 'Total Buyer Deals'
		,ISNULL(@TotalSales, 0) AS 'Total Sales'
		,ISNULL(@AverageSales, 0) AS 'Average $'
		,@ConversionRate AS 'Conversion Rate'
		,ISNULL(@DEAgentCommissionbase, 0) AS 'DE Agent Commission'
END
GO

GRANT EXEC
	ON [dbo].usp_GetETeamSummaryReport
	TO [crm]