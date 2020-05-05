SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetETeamReferralReport') IS NOT NULL
	DROP PROCEDURE usp_GetETeamReferralReport
GO

CREATE PROCEDURE [dbo].[usp_GetETeamReferralReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT = 0
	,@IdLeadType IntTVP ReadOnly
	,@IdAgent NVARCharTVP ReadOnly
	,@IdOffice VARCHAR(20) = NULL
	,@IdAppUserETeamMember INT = NULL
	,@IdContactType IntTVP ReadOnly
	,@IdPropertyType INT = NULL
	,@Country VARCHAR(100) = NULL
	,@HasDeals INT = - 1
	,@IdContactStatus IntTVP ReadOnly
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdAppUserCityRealtyMember INT = NULL
	,@IdDealStatus INT = NULL
	,@IdRegion INT = NULL
AS
BEGIN
	SET NOCOUNT ON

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

	SELECT @IdWebsite_Status = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @IdAgentUserCityRealtyMember = CASE 
			WHEN RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
	FROM AppUser
	WHERE IdAppUser = @IdAppUserCityRealtyMember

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
	WHERE IdNo = 2;

	WITH CTE
	AS (
		SELECT DISTINCT ISNULL(a.Firstname, '') + ' ' + ISNULL(a.LastName, '') AS 'Contact Name'
			,a.IdContact
			,STUFF((
					SELECT ',' + CTT.NAME
					FROM dbo.ContactTypes CT WITH (NOLOCK)
					INNER JOIN dbo.Contact_ContactTypes CTT WITH (NOLOCK) ON CT.IdContactType = CTT.IdContactType
					WHERE CT.IdContact = a.IdContact
					FOR XML PATH('')
					), 1, 1, '') AS 'Client Type'
			,'' AS 'Property purpose'
			,PT.Name AS 'Property Type'
			,cp.Bedrooms
			,cp.ResidentialBudget AS 'Budget'
			,ls.NAME AS 'Status'
			,CASE 
				WHEN lt.NAME = 'web'
					THEN 'elliman.com'
				ELSE lt.NAME
				END AS 'Source'
			,caa.AgentNameFirst + ' ' + caa.AgentNameLast AS 'Assigned Broker'
			,ISNULL(CAL.AccountAddress1 + ', ' + CAL.AccountAddressCity, '') AS 'DE Office'
			,'' AS 'DE Region'
			,apu.FirstName + ' ' + apu.LastName AS 'Consultant'
			,a.DateCreated AS 'Referral Date'
		FROM Contact a WITH (NOLOCK)
		LEFT JOIN dbo.ContactPreference cp WITH (NOLOCK) ON a.IdContact = cp.idcontact
		INNER JOIN dbo.Lead l WITH (NOLOCK) ON a.IdContact = l.IdContact
			AND l.LeadFlag = 'Company Lead'
		INNER JOIN dbo.Configuration_ContactStatus ls WITH (NOLOCK) ON a.IdContactStatus = ls.IdContactStatus
			AND ls.IdWebsite = @IdWebsite_Status
		INNER JOIN dbo.LeadType lt WITH (NOLOCK) ON l.IdLeadType = lt.IdLeadType
		LEFT JOIN dbo.Cache_Agent caa WITH (NOLOCK) ON a.IdAgent = caa.IdAgent
		LEFT JOIN dbo.Cache_ParentAccounts cpa WITH (NOLOCK) ON caa.IdAccountGroup = cpa.IdAccountGroup
			AND caa.IdAccount = cpa.IdAccount
		LEFT JOIN dbo.Cache_Accounts_LocationInfo CAL ON CPA.IdAccountGroup = CAL.IdAccountGroup
			AND CPA.IdAccount = CAL.IdAccount
		LEFT JOIN dbo.ContactTypes cte WITH (NOLOCK) ON a.IdContact = cte.IdContact
		LEFT JOIN dbo.Deal de WITH (NOLOCK) ON l.IdLead = de.IdLead
		LEFT JOIN dbo.ContactPropertyType cpt WITH (NOLOCK) ON a.IdContact = cpt.IdContact
		LEFT JOIN dbo.Configuration_PropertyType PT WITH (NOLOCK) ON cpt.IdPropertyType = PT.IdPropertyType
		LEFT JOIN ContactSecondaryOwners cso WITH (NOLOCK) ON a.IdContact = cso.IdContact
		LEFT JOIN dbo.Appuser apu WITH (NOLOCK) ON cso.IdAppUser = apu.IdAppUser
		WHERE a.IdAccountGroup = ISNULL(@IdAccountGroup1, @IdAccountGroup)
			AND a.IdAccount = ISNULL(@IdAccount1, a.IdAccount)
			AND a.Active = 1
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
				ISNULL(@IdAppUserETeamMember, '') = ''
				OR (
					ISNULL(@IdAppUserETeamMember, '') <> ''
					AND cso.IdAppUser = @IdAppUserETeamMember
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
				ISNULL(@IdAgentUserCityRealtyMember, '') = ''
				OR (
					ISNULL(@IdAgentUserCityRealtyMember, '') <> ''
					AND cso.IdAgent = @IdAgentUserCityRealtyMember
					)
				)
			AND (
				ISNULL(@IdDealStatus, '') = ''
				OR (
					ISNULL(@IdDealStatus, '') <> ''
					AND de.IdDealStatus = @IdDealStatus
					)
				)
			AND (
				ISNULL(@IdRegion, '') = ''
				OR (
					ISNULL(@IdRegion, '') <> ''
					AND a.AccountHierarchy LIKE '%/' + Convert(VARCHAR, @IdRegion) + '/%'
					)
				)
			AND a.DateCreated >= @StartDate
			AND a.DateCreated <= @EndDate
		)
	SELECT [Contact Name]
		,[Client Type]
		,[Property purpose]
		,[Property Type]
		,ca.Country
		,Bedrooms
		,Budget
		,STATUS
		,Source
		,[Assigned Broker]
		,[DE Office]
		,[DE Region]
		,[Consultant]
		,[Referral Date]
	FROM cte a
	LEFT JOIN (
		SELECT IdContact
			,Country
			,ROW_NUMBER() OVER (
				PARTITION BY IdContact ORDER BY IdContactAddress
				) AS RowNo
		FROM dbo.ContactAddresses WITH (NOLOCK)
		) ca ON a.IdContact = ca.IdContact
		AND RowNo = 1
	WHERE ISNULL(@Country, '') = ''
		OR (
			ISNULL(@Country, '') <> ''
			AND ca.Country = @Country
			)
END

GRANT EXEC
	ON [dbo].usp_GetETeamReferralReport
	TO [crm]