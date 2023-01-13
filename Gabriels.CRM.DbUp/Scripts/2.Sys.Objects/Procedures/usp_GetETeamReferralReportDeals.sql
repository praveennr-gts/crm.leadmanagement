SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_GetETeamReferralReportDeals] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT = 0
	,@IdLeadType IntTVP ReadOnly
	,@IdAgent NVARCharTVP ReadOnly
	,@IdOffice VARCHAR(20) = NULL
	,@IdAppUserETeamMember INT = NULL
	,@IdContactType IntTVP ReadOnly
	,@IdPropertyType INT = NULL
	,@IdContactStatus IntTVP ReadOnly
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdAppUserCityRealtyMember INT = NULL
	,@IdDealStatus INT = NULL
	,@IdRegion INT = NULL
	,@City NVARCHAR(200) = NULL
	,@State NVARCHAR(200) = NULL
	,@IdDealType IntTVP ReadOnly
	,@IsDownload BIT = 0
AS
BEGIN
	SET NOCOUNT ON

	DECLARE @TotalCounts INT, @IsRecord INT = 2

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
    
    DECLARE @IdDealTypeTable TABLE (
	IdDealType INT
	,Id INT
	)

	INSERT INTO @IdDealTypeTable (
		IdDealType
		,Id
		)
	SELECT IdDealType
		,0
	FROM Configuration_DealTypes
	WHERE IdWebsite = @IdWebsite_Status

	DECLARE @IdContactStatusTable TABLE (
		Id INT
		,IdContactStatus INT
		)

	INSERT INTO @IdContactStatusTable (
		ID
		,IdContactStatus
		)
	SELECT 0
		,IdContactStatus
	FROM Configuration_ContactStatus
	WHERE IDWEBSITE = @IdWebsite_Status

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

	SELECT AgentNameFirst
		,AgentNameLast
		,IdAgent
	INTO #Cache_agent
	FROM cache_agent
	WHERE idaccountgroup = 526

	;WITH cte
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
		AND b.IdAccount = c.IdAccount;

	WITH cte_contacttypes
	AS (
		SELECT t.*
		FROM #contactreport a
		INNER JOIN ContactTypes t ON t.IdContact = a.IdContact
		)

	SELECT DISTINCT ISNULL(a.Firstname, '') + ' ' + ISNULL(a.LastName, '') AS 'Contact Name'
		,a.IdContact
		,a.IdLead
		/*,STUFF((
				SELECT ',' + CTT.NAME
				FROM cte_ContactTypes CT WITH (NOLOCK)
				INNER JOIN dbo.Contact_ContactTypes CTT WITH (NOLOCK) ON CT.IdContactType = CTT.IdContactType
				WHERE CT.IdContact = a.IdContact
				FOR XML PATH('')
				), 1, 1, '') AS 'Client Type'
				*/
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
	    ,cpa.[DE Office]
		,R.RegionName AS 'DE Region'
		,cso.IdAppUser AS 'Consultant'
		,0 AS RoleOrder
		,CAST('' AS VARCHAR(400)) ConsultantName
		,a.DateCreated AS 'Referral Date'
		,DS.Name AS 'Representation'
		,FORMAT(de.ContractPrice, 'c', 'en-US') AS [Contract Price]
		,FORMAT(de.CommissionList, 'c', 'en-US') AS [Commission]
		,FORMAT(de.ReferralAmount, 'c', 'en-US') AS [Referral Amount]
		,CAST(de.ReferralRate AS VARCHAR)+' %' AS [Referral Rate]
	INTO #Report
	FROM #contactreport a WITH (NOLOCK)
	LEFT JOIN dbo.BuyerPreference cp WITH (NOLOCK) ON a.IdContact = cp.idcontact
	INNER JOIN dbo.Configuration_ContactStatus ls WITH (NOLOCK) ON a.IdContactStatus = ls.IdContactStatus
		AND ls.IdWebsite = @IdWebsite_Status
	INNER JOIN dbo.LeadType lt WITH (NOLOCK) ON a.IdLeadType = lt.IdLeadType
	LEFT JOIN #Cache_agent caa  ON a.IdAgent = caa.IdAgent
	LEFT JOIN #AccountDetails cpa ON a.IdAccountGroup = cpa.IdAccountGroup
		AND a.IdAccount = cpa.IdAccount
	LEFT JOIN RegionAccountsLink RA ON (
			cpa.IdAccount = RA.IdAccount
			OR cpa.IdParentAccount = RA.IdAccount
			)
		AND CPA.IdAccountGroup = RA.IdAccountGroup
	LEFT JOIN Regions R ON R.IdRegion = RA.IdRegion
	LEFT JOIN cte_contacttypes cte ON a.IdContact = cte.IdContact
	LEFT JOIN dbo.Deal de WITH (NOLOCK) ON a.IdLead = de.IdLead
	LEFT JOIN dbo.Configuration_DealSides DS WITH (NOLOCK) ON DS.IdDealSide = de.IdDealSide
	LEFT JOIN dbo.ContactPropertyType cpt WITH (NOLOCK) ON a.IdContact = cpt.IdContact
	LEFT JOIN dbo.Configuration_PropertyType PT WITH (NOLOCK) ON cpt.IdPropertyType = PT.IdPropertyType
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
				SELECT CASE 
						WHEN Value <> 0
							THEN Value
						ELSE
							 lt.IdLeadType
						END
				FROM @IdLeadType
				)
		
				OR NOT EXISTS (
					SELECT 1
					FROM @IdLeadType
					)
				)
		AND (
			ISNULL(@IdAppUserETeamMember, '') = ''
			OR 
				cso.IdAppUser = @IdAppUserETeamMember
				
			)
		AND (
			cte.IdContactType IN (
				SELECT CASE 
				      WHEN Value = 0 
					        THEN cte.IdContactType
                      ELSE
					      Value
                      END
				FROM @IdContactType
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdContactType
				)
			)
		AND (
			ls.IdContactStatus IN (
				SELECT CASE 
					WHEN Value = 0
						THEN cst.IdContactStatus
					ELSE
					    Value
					END
			FROM @IdContactStatus cs
			LEFT JOIN @IdContactStatusTable cst ON cst.Id = cs.Value
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdContactStatus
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
			de.IdDealType IN (
			SELECT CASE 
					WHEN Value <> 0
						THEN Value
					ELSE B.IdDealType
					END
			FROM @IdDealType A
			LEFT JOIN @IdDealTypeTable B ON A.Value = B.Id
			)
		OR NOT EXISTS (
			SELECT 1
			FROM @IdDealType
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
			)

	UPDATE T
	SET T.RoleOrder = CASE 
			WHEN R.RoleName = 'City Realty Consultant'
				THEN 1
			WHEN R.RoleName = 'Clearing Center Consultant'
				THEN 2
			WHEN R.RoleName = 'City Realty Manager'
				THEN 3
			WHEN R.RoleName = 'Clearing Center Manager'
				THEN 4
			ELSE 0
			END
		,T.ConsultantName = A.FirstName + ISNULL(' ' + A.LastName, '')
	FROM #Report T
	INNER JOIN dbo.vw_AppUser_AppUserContexts A WITH (NOLOCK) ON A.IdAppUser = T.Consultant
		AND A.DefaultContext = 1
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON A.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Roles R WITH (NOLOCK) ON R.IdRole = ACR.IdRole

	;WITH CTE
	AS (
		SELECT IdContact
			,ROW_NUMBER() OVER (
				PARTITION BY IdContact ORDER BY RoleOrder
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

	;WITH LRA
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
			,Representation
			,LRA.City
			,LRA.STATE
			,[Assigned Broker]
			,[DE Office]
			,[DE Region]
			,[ConsultantName] [Consultant]
			,[Referral Date]
			,[Contract Price]
			,Commission
			,[Referral Amount]
			,[Referral Rate]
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
			ORDER BY [Contact Name]
	END
	ELSE
	BEGIN
	;WITH LRA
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
			,Representation
			,LRA.City
			,LRA.STATE
			,[Assigned Broker]
			,[DE Office]
			,[DE Region]
			,[Referral Date]
			,[Contract Price]
			,Commission
			,[Referral Amount]
			,[Referral Rate]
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
				ORDER BY [Contact Name]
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

GRANT EXECUTE
	ON [dbo].[usp_GetETeamReferralReportDeals]
	TO [crm]
