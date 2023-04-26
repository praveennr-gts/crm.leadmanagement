SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_GetETeamReferralReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT = 0
	,@IdLeadType IntTVP ReadOnly
	,@IdAgent NVARCharTVP ReadOnly
	,@IdOffice VARCHAR(20) = NULL
	,@IdAppUserETeamMember INT = NULL
	,@IdContactType IntTVP ReadOnly
	,@IdPropertyType INT = NULL
	,@HasDeals INT = - 1
	,@IdContactStatus IntTVP ReadOnly
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdAppUserCityRealtyMember INT = NULL
	,@IdDealStatus INT = NULL
	,@IdRegion INT = NULL
	,@City NVARCHAR(200) = NULL
	,@State NVARCHAR(200) = NULL
	,@IsDownload BIT = 0
AS
BEGIN
	SET NOCOUNT ON

	DECLARE @TotalCounts INT
		,@IsRecord INT = 2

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
	DECLARE @AccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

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
	WHERE IdNo = 2;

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
	INTO #contactreport
	FROM Contact a WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	WHERE A.Active = 1
		AND a.IdAccountGroup = ISNULL(@IdAccountGroup1, @IdAccountGroup)
		AND a.IdAccount = ISNULL(@IdAccount1, a.IdAccount)
		AND B.LeadFlag = 'Company Lead'
		AND CONVERT(VARCHAR, a.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, a.DateCreated, 101) <= @EndDate

	SELECT cso.Idcontact
		,cso.IdAppuser
		,cso.IdAgent
		,CASE 
			WHEN R.RoleName = 'City Realty Consultant'
				THEN 1
			WHEN R.RoleName = 'Clearing Center Consultant'
				THEN 2
			WHEN R.RoleName = 'City Realty Manager'
				THEN 3
			WHEN R.RoleName = 'Clearing Center Manager'
				THEN 4
			ELSE 0
			END RoleOrder
		,A.FirstName + ISNULL(' ' + A.LastName, '') ConsultantName
	INTO #ContactSecondaryOwners
	FROM #contactreport cr
	INNER JOIN ContactSecondaryOwners cso WITH (NOLOCK) ON cr.IdContact = cso.IdContact
	INNER JOIN dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK) ON A.IdAppUser = cso.IdAppUser
		AND A.DefaultContext = 1
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON A.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Roles R WITH (NOLOCK) ON R.IdRole = ACR.IdRole
	WHERE (
			(
				1 = CASE 
					WHEN ISNULL(@IdAppUserETeamMember, '') <> ''
						THEN 1
					END
				AND cso.IdAppUser = @IdAppUserETeamMember
				)
			OR 1 = CASE 
				WHEN ISNULL(@IdAppUserETeamMember, '') = ''
					THEN 1
				ELSE 0
				END
			);

	WITH CTE
	AS (
		SELECT *
			,ROW_NUMBER() OVER (
				PARTITION BY IdContact ORDER BY RoleOrder
				) RN
		FROM #ContactSecondaryOwners
		)
	DELETE
	FROM CTE
	WHERE RN > 1

	SELECT AgentNameFirst
		,AgentNameLast
		,IdAgent
	INTO #Cache_agent
	FROM cache_agent
	WHERE idaccountgroup = 526;

	WITH cte
	AS (
		SELECT DISTINCT IdAccountgroup
			,IdAccount
		FROM #contactreport
		)
	SELECT DISTINCT a.IdAccountGroup
		,a.IdAccount
		,b.IdParentAccount
		,ISNULL(c.AccountAddress1 + ', ' + c.AccountAddressCity, '') AS 'DE Office'
	INTO #AccountDetails
	FROM cte a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN Cache_Accounts_LocationInfo c ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount

	SELECT DISTINCT ISNULL(a.Firstname, '') + ' ' + ISNULL(a.LastName, '') AS 'Contact Name'
		,a.IdContact
		,a.IdLead
		,STUFF((
				SELECT ',' + CTT.NAME
				FROM ContactTypes CT WITH (NOLOCK)
				INNER JOIN dbo.Contact_ContactTypes CTT WITH (NOLOCK) ON CT.IdContactType = CTT.IdContactType
				WHERE CT.IdContact = a.IdContact
				FOR XML PATH('')
				), 1, 1, '') AS 'Client Type'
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
		,CASE 
			WHEN R.RegionName = 'New York City'
				THEN 'DE Office, New York City'
			ELSE CPA.[DE Office]
			END AS 'DE Office'
		,R.RegionName AS 'DE Region'
		,cso.IdAppUser AS 'Consultant'
		,cso.RoleOrder
		,cso.ConsultantName
		,a.DateCreated AS 'Referral Date'
		,CASE 
			WHEN cpa.IdAccount = RA.IdAccount
				THEN 1
			WHEN cpa.IdParentAccount = RA.IdAccount
				THEN 2
			ELSE 3
			END RegionAccount
		,ce.Email
		,cph.Phone
	INTO #Report
	FROM #contactreport a WITH (NOLOCK)
	LEFT JOIN dbo.BuyerPreference cp WITH (NOLOCK) ON a.IdContact = cp.idcontact
	INNER JOIN dbo.Configuration_ContactStatus ls WITH (NOLOCK) ON a.IdContactStatus = ls.IdContactStatus
		AND ls.IdWebsite = @IdWebsite_Status
	INNER JOIN dbo.LeadType lt WITH (NOLOCK) ON a.IdLeadType = lt.IdLeadType
	LEFT JOIN #Cache_agent caa WITH (NOLOCK) ON a.IdAgent = caa.IdAgent
	LEFT JOIN #AccountDetails cpa ON a.IdAccountGroup = cpa.IdAccountGroup
		AND a.IdAccount = cpa.IdAccount
	LEFT JOIN RegionAccountsLink RA ON (
			cpa.IdAccount = RA.IdAccount
			OR cpa.IdParentAccount = RA.IdAccount
			)
		AND CPA.IdAccountGroup = RA.IdAccountGroup
	LEFT JOIN Regions R ON R.IdRegion = RA.IdRegion
	LEFT JOIN dbo.ContactTypes cte WITH (NOLOCK) ON a.IdContact = cte.IdContact
	LEFT JOIN dbo.Deal de WITH (NOLOCK) ON de.IdAccountGroup = 526
		AND a.IdLead = de.IdLead
	LEFT JOIN dbo.ContactPropertyType cpt WITH (NOLOCK) ON a.IdContact = cpt.IdContact
	LEFT JOIN dbo.Configuration_PropertyType PT WITH (NOLOCK) ON cpt.IdPropertyType = PT.IdPropertyType
	LEFT JOIN dbo.ContactEmails ce WITH (NOLOCK) ON a.IdContact = ce.IdContact
		AND ce.[PRIMARY] = 1
	LEFT JOIN dbo.ContactPhones cph WITH (NOLOCK) ON a.IdContact = cph.IdContact
		AND cph.[PRIMARY] = 1
	LEFT JOIN #ContactSecondaryOwners cso WITH (NOLOCK) ON a.IdContact = cso.IdContact
	LEFT JOIN @AccountHierarchy AH ON AH.IdAccountGroup = a.IdAccountGroup
	WHERE (
			NOT EXISTS (
				SELECT TOP 1 1
				FROM @IdAgent
				)
			OR a.IdAgent IN (
				SELECT Value
				FROM @IdAgent
				)
			)
		AND (
			NOT EXISTS (
				SELECT TOP 1 1
				FROM @IdLeadType
				)
			OR lt.IdLeadType IN (
				SELECT Value
				FROM @IdLeadType
				)
			)
		AND (
			ISNULL(@IdAppUserETeamMember, '') = ''
			OR cso.IdAppUser = @IdAppUserETeamMember
			)
		AND (
			NOT EXISTS (
				SELECT TOP 1 1
				FROM @IdContactType
				)
			OR cte.IdContactType IN (
				SELECT Value
				FROM @IdContactType
				)
			)
		AND (
			NOT EXISTS (
				SELECT TOP 1 1
				FROM @IdContactStatus
				)
			OR ls.IdContactStatus IN (
				SELECT Value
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
			OR cso.IdAgent = @IdAgentUserCityRealtyMember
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
				AND (
					a.AccountHierarchy LIKE AH.AccountHierarchy + '/%'
					OR a.AccountHierarchy = AH.AccountHierarchy
					)
				AND (
					(
						cpa.IdAccount = RA.IdAccount
						AND ISNULL(R.RegionIdWebsite, '') = ''
						AND R.IdRegion = @IdRegion
						)
					OR (
						cpa.IdParentAccount = RA.IdAccount
						AND ISNULL(R.RegionIdWebsite, '') <> ''
						AND R.IdRegion = @IdRegion
						)
					)
				)
			);

	WITH CTE
	AS (
		SELECT *
			,ROW_NUMBER() OVER (
				PARTITION BY IdContact ORDER BY RegionAccount
				) RN
		FROM #Report
		)
	DELETE
	FROM CTE
	WHERE RN > 1

	IF (
			ISNULL(@IdAppUserCityRealtyMember, '') = ''
			AND ISNULL(@IdAppUserETeamMember, '') = ''
			)
	BEGIN
			;

		WITH LRA
		AS (
			SELECT IdLead
				,City
				,STATE
				,ROW_NUMBER() OVER (
					PARTITION BY IdLead ORDER BY IdLeadRecordAssociation
					) AS RowNo
			FROM dbo.LeadRecordAssociation WITH (NOLOCK)
			)
		SELECT '<a href="https://studio.elliman.com/ContactDetail/' + convert(VARCHAR, IdContact) + '" target="_blank">' + [Contact Name] + '</a>' AS [Contact Name]
			,Email
			,Phone
			,[Client Type]
			,[Property Type]
			,LRA.City
			,LRA.STATE
			,Bedrooms
			,Budget
			,STATUS
			,Source
			,[Assigned Broker]
			,[DE Office]
			,[DE Region]
			,[ConsultantName] [Consultant]
			,[Referral Date]
		INTO #ReportTemp
		FROM #Report a
		LEFT JOIN LRA ON a.IdLead = LRA.IdLead
			AND RowNo = 1
		WHERE (
				ISNULL(@City, '') = ''
				OR (
					ISNULL(@City, '') <> ''
					AND LRA.City = @City
					)
				)
			AND (
				ISNULL(@State, '') = ''
				OR (
					ISNULL(@State, '') <> ''
					AND LRA.STATE = @State
					)
				)
	END
	ELSE
	BEGIN
			;

		WITH LRA
		AS (
			SELECT IdLead
				,City
				,STATE
				,ROW_NUMBER() OVER (
					PARTITION BY IdLead ORDER BY IdLeadRecordAssociation
					) AS RowNo
			FROM dbo.LeadRecordAssociation WITH (NOLOCK)
			)
		SELECT '<a href="https://studio.elliman.com/ContactDetail/' + convert(VARCHAR, IdContact) + '" target="_blank">' + [Contact Name] + '</a>' AS [Contact Name]
			,Email
			,Phone
			,[Client Type]
			,[Property Type]
			,LRA.City
			,LRA.STATE
			,Bedrooms
			,Budget
			,STATUS
			,Source
			,[Assigned Broker]
			,[DE Office]
			,[DE Region]
			,[Referral Date]
		INTO #ReportTemp1
		FROM #Report a
		LEFT JOIN LRA ON a.IdLead = LRA.IdLead
			AND RowNo = 1
		WHERE (
				ISNULL(@City, '') = ''
				OR (
					ISNULL(@City, '') <> ''
					AND LRA.City = @City
					)
				)
			AND (
				ISNULL(@State, '') = ''
				OR (
					ISNULL(@State, '') <> ''
					AND LRA.STATE = @State
					)
				)
	END

	IF OBJECT_ID('tempdb..#ReportTemp') IS NOT NULL
	BEGIN
		SET @TotalCounts = (
				SELECT COUNT(*)
				FROM #ReportTemp
				)
		SET @IsRecord = 1
	END
	ELSE
	BEGIN
		SET @TotalCounts = (
				SELECT COUNT(*)
				FROM #ReportTemp1
				)
		SET @IsRecord = 2
	END

	IF (@IsDownload = 0)
	BEGIN
		IF (@IsRecord = 1)
		BEGIN
			SELECT TOP 500 *
			FROM #ReportTemp
		END
		ELSE
		BEGIN
			SELECT TOP 500 *
			FROM #ReportTemp1
		END
	END
	ELSE
	BEGIN
		IF (@IsRecord = 1)
		BEGIN
			SELECT *
			FROM #ReportTemp
		END
		ELSE
		BEGIN
			SELECT *
			FROM #ReportTemp1
		END
	END

	SELECT @TotalCounts AS TotalCounts
END
GO

GRANT EXEC
	ON [dbo].usp_GetETeamReferralReport
	TO [crm]