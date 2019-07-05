SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetETeamSummaryReport') IS NOT NULL
	DROP PROCEDURE usp_GetETeamSummaryReport
GO

CREATE PROCEDURE [dbo].[usp_GetETeamSummaryReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT = 0
	,@IdOffice VARCHAR(20) = NULL
	,@IdAgent VARCHAR(50) = NULL
	,@IdLeadType INT = NULL
	,@IdAppUserETeamMember INT = NULL
	,@IdContactType INT = NULL
	,@IdPropertyType INT = NULL
	,@Country VARCHAR(100) = NULL
	,@HasDeals BIT = 0
	,@IdLeadStatus INT = NULL
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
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

	SELECT @IdWebsite_Status = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
	
	IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.Configuration_LeadStatus WITH (NOLOCK)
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

	SELECT DISTINCT a.Idcontact
		,b.IdLead
		,a.NAME
		,b.Referral AS 'Referral Value'
		,f.NAME AS 'ContactType'
	INTO #TotalReferrals
	FROM Contact a WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN ContactTypes e WITH (NOLOCK) ON a.IdContact = e.IdContact
	INNER JOIN Contact_ContactTypes f WITH (NOLOCK) ON e.IdContactType = f.IdContactType
	INNER JOIN dbo.Configuration_LeadStatus ls WITH (NOLOCK) ON b.IdLeadStatus = ls.IdLeadStatus AND ls.IdWebsite = @IdWebsite_Status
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
				PARTITION BY IdContactAddress ORDER BY IdContactAddress
				) AS RowNo
		FROM dbo.ContactAddresses WITH (NOLOCK)
		) ca ON a.IdContact = ca.IdContact
		AND RowNo = 1
	WHERE a.IdAccountGroup = ISNULL(@IdAccountGroup1, @IdAccountGroup)
		AND a.IdAccount = ISNULL(@IdAccount1, @IdAccount)
		AND a.Active = 1
		AND a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
		AND lt.IdLeadType = ISNULL(@IdLeadType, lt.IdLeadType)
		AND ISNULL(a.IdAppUserConsultant, '') = ISNULL(@IdAppUserETeamMember, ISNULL(a.IdAppUserConsultant, ''))
		AND cte.IdContactType = ISNULL(@IdContactType, cte.IdContactType)
		AND ls.IdLeadStatus = ISNULL(@IdLeadStatus, ls.IdLeadStatus)
		AND (
			@HasDeals = 0
			OR (
				@HasDeals = 1
				AND de.IdDeal IS NOT NULL
				)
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
		AND a.DateCreated >= @StartDate
		AND a.DateCreated <= @EndDate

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

	SELECT @TotalDeals = Count(IdDeal)
	FROM Deal
	WHERE IdAccountGroup = ISNULL(@IdAccountGroup1, @IdAccountGroup)
		AND IdAccount = ISNULL(@IdAccount1, @IdAccount)
		AND DateCreated >= @StartDate
		AND DateCreated <= @EndDate

	SELECT @TotalBuyerDeals = Count(DISTINCT a.IdContact)
	FROM lead a
	INNER JOIN Deal b ON a.idlead = b.idlead
	INNER JOIN ContactTypes c ON a.idcontact = c.IdContact
	INNER JOIN Contact_ContactTypes d ON c.IdContactType = d.IdContactType
	WHERE b.IdAccountGroup = ISNULL(@IdAccountGroup1, @IdAccountGroup)
		AND b.IdAccount = 537
		AND d.NAME IN (
			'Residential Buyer'
			,'Commercial Buyer'
			,'International Buyer'
			)
		AND b.DateCreated >= @StartDate
		AND b.DateCreated <= @EndDate

	SELECT @TotalSales = Sum(ContractPrice)
		,@AverageSales = Sum(ContractPrice) / count(IdDeal)
		,@DEAgentCommissionbase = sum(CommissionBuy + CommissionList)
	FROM Deal
	WHERE IdAccountGroup = ISNULL(@IdAccountGroup1, @IdAccountGroup)
		AND IdAccount = ISNULL(@IdAccount1, @IdAccount)
		AND IdDealStatus = 20
		AND DateCreated >= @StartDate
		AND DateCreated <= @EndDate

	IF @TotalReferrals > 0
		SET @ConversionRate = ISNULL(@TotalDeals, 0) / ISNULL(@TotalReferrals, 0)
	ELSE
		SET @ConversionRate = 0

	SELECT @TotalReferrals AS 'Total # of Referrals'
		,@ReferralValue AS 'Referral Value'
		,@AverageReferralPrice AS 'Average Referral Price'
		,@NumberofBuyer AS 'Number of Buyer'
		,@NumberofRenter AS 'Number of Renter'
		,@NumberofSeller AS 'Number of Seller'
		,@TotalDeals AS 'Total Deals'
		,@TotalBuyerDeals AS 'Total Buyer Deals'
		,@TotalSales AS 'Total Sales'
		,@AverageSales AS 'Average $'
		,@ConversionRate AS 'Conversion Rate'
		,@DEAgentCommissionbase AS 'DE Agent Commission'
END
GO

GRANT EXEC
	ON [dbo].usp_GetETeamSummaryReport
	TO [crm]