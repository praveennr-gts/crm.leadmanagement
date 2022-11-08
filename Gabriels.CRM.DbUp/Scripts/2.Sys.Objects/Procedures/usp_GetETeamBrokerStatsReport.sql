SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_GetETeamBrokerStatsReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdAgent NVARCharTVP ReadOnly
	,@IdAppUserCityRealtyMember INT = NULL
	,@IdAppUserETeamMember INT = NULL
	,@IdRegion INT = NULL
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

	DECLARE @Leads TABLE (
		IdAgent VARCHAR(50)
		,UserConsultant INT
		,RoleOrder INT
		,IdLead INT
		,Referral DECIMAL(4, 2)
		)
	DECLARE @Deals TABLE (
		IdAgent VARCHAR(50)
		,IdLead INT
		,IdDeal INT
		,Commission MONEY
		)
	DECLARE @IdPrimaryAccount INT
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

	SELECT @IdAgentUserCityRealtyMember = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUserCityRealtyMember
		AND DefaultContext = 1

	SELECT @IdPrimaryAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	INSERT INTO @Leads
	SELECT C.IdAgent
		,CSO.IdAppUser
		,CASE 
			WHEN CSO.AssignmentType = 'city-realty'
				AND ISNULL(CSO.IdAgent, '') <> ''
				THEN 1
			WHEN CSO.AssignmentType = 'city-realty'
				AND ISNULL(CSO.IdAgent, '') = ''
				THEN 3
			WHEN CSO.AssignmentType = 'clearing-center'
				AND ISNULL(CSO.IdAgent, '') <> ''
				THEN 2
			WHEN CSO.AssignmentType = 'clearing-center'
				AND ISNULL(CSO.IdAgent, '') = ''
				THEN 4
			END
		,L.IdLead
		,L.Referral
	FROM Contact C WITH (NOLOCK)
	INNER JOIN LEAD L WITH (NOLOCK) ON L.IdContact = C.IdContact
		AND L.LeadFlag = 'Company Lead'
	LEFT JOIN ContactSecondaryOwners cso WITH (NOLOCK) ON c.IdContact = cso.IdContact
	LEFT JOIN dbo.Cache_Agent caa WITH (NOLOCK) ON c.IdAgent = caa.IdAgent
	LEFT JOIN @AccountHierarchy AH ON AH.IdAccountGroup = C.IdAccountGroup
	WHERE C.Active = 1
		AND CONVERT(varchar,C.DateCreated,101) >= @StartDate
		AND CONVERT(varchar,C.DateCreated,101) <= @EndDate
		AND C.IdAccountGroup = @IdAccountGroup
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
			C.IdAgent IN (
				SELECT Value
				FROM @IdAgent
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdAgent
				)
			)
		AND (
			ISNULL(@IdRegion, '') = ''
			OR (
				ISNULL(@IdRegion, '') <> ''
				AND c.AccountHierarchy LIKE AH.AccountHierarchy + '%'
				)
			);;

	WITH CTE
	AS (
		SELECT IdLead
			,UserConsultant
			,ROW_NUMBER() OVER (
				PARTITION BY IdLead ORDER BY RoleOrder
				) RN
		FROM @Leads
		)
	DELETE
	FROM CTE
	WHERE RN > 1;

	WITH CTE
	AS (
		SELECT L.IdAgent
			,D.IdLead
			,D.IdDeal
			,CASE 
				WHEN ',' + D.IdAgentBuy + ',' LIKE '%,' + L.IdAgent + ',%'
					THEN ISNULL(CommissionBuy, 0)
				ELSE ISNULL(CommissionList, 0)
				END Commission
			,ROW_NUMBER() OVER (
				PARTITION BY L.IdLead ORDER BY D.DateCreated DESC
				) RN
		FROM Deal D
		INNER JOIN @Leads L ON L.IdLead = D.IdLead
		WHERE D.Active = 'Y'
		)
	INSERT INTO @Deals
	SELECT IdAgent
		,IdLead
		,IdDeal
		,Commission
	FROM CTE
	WHERE RN = 1

	IF (
			ISNULL(@IdAgentUserCityRealtyMember, '') <> ''
			OR ISNULL(@IdAppUserETeamMember, '') <> ''
			)
	BEGIN
		SELECT ISNULL(BA.AgentNameFirst, '') + ' ' + ISNULL(BA.AgentNameLast, '') [Agent Name]
			,ISNULL(CAL.AccountAddress1 + ', ' + CAL.AccountAddressCity, '') [Office/Region]
			,SUM(D.Commission) [Total Commissions]
			,NULLIF(CAST(AVG(L.Referral) AS DECIMAL(4, 2)), 0.00) [Avg Referral Fee]
			,NULLIF(CAST(CAST(COUNT(D.IdDeal) AS FLOAT) / CAST(COUNT(L.IdLead) AS FLOAT) AS DECIMAL(4, 2)) * 100, 0.00) [Conversion Rate]
			,NULLIF(COUNT(L.IdLead), 0) [Number of Referrals Received]
			INTO #BrokerStats
		FROM @Leads L
		INNER JOIN Cache_Agent BA WITH (NOLOCK) ON BA.IdAgent = L.IdAgent
			AND BA.IdAccountGroup = @IdAccountGroup
		INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON BA.IdAccountGroup = CP.IdAccountGroup
			AND BA.IdAccount = CP.IdAccount
		LEFT JOIN dbo.Cache_Accounts_LocationInfo CAL WITH (NOLOCK) ON CP.IdAccountGroup = CAL.IdAccountGroup
			AND CP.IdAccount = CAL.IdAccount
		LEFT JOIN @Deals D ON L.IdLead = D.IdLead
		GROUP BY ISNULL(BA.AgentNameFirst, '') + ' '
			,ISNULL(BA.AgentNameLast, '')
			,ISNULL(CAL.AccountAddress1 + ', ' + CAL.AccountAddressCity, '')
		HAVING COUNT(L.IdLead) > 0
		ORDER BY COUNT(L.IdLead) DESC
	END
	ELSE
	BEGIN
		SELECT ISNULL(BA.AgentNameFirst, '') + ' ' + ISNULL(BA.AgentNameLast, '') [Agent Name]
			,ISNULL(CAL.AccountAddress1 + ', ' + CAL.AccountAddressCity, '') [Office/Region]
			,ISNULL(A.FirstName + ISNULL(' ' + A.LastName, ''), '') [Consultant]
			,SUM(D.Commission) [Total Commissions]
			,NULLIF(CAST(AVG(L.Referral) AS DECIMAL(4, 2)), 0.00) [Avg Referral Fee]
			,NULLIF(CAST(CAST(COUNT(D.IdDeal) AS FLOAT) / CAST(COUNT(L.IdLead) AS FLOAT) AS DECIMAL(4, 2)) * 100, 0.00) [Conversion Rate]
			,NULLIF(COUNT(L.IdLead), 0) [Number of Referrals Received]
			INTO #BrokerStats1
		FROM @Leads L
		INNER JOIN Cache_Agent BA WITH (NOLOCK) ON BA.IdAgent = L.IdAgent
			AND BA.IdAccountGroup = @IdAccountGroup
		INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON BA.IdAccountGroup = CP.IdAccountGroup
			AND BA.IdAccount = CP.IdAccount
		LEFT JOIN dbo.Cache_Accounts_LocationInfo CAL WITH (NOLOCK) ON CP.IdAccountGroup = CAL.IdAccountGroup
			AND CP.IdAccount = CAL.IdAccount
		LEFT JOIN @Deals D ON L.IdLead = D.IdLead
		LEFT JOIN AppUser A WITH (NOLOCK) ON A.IdAppUser = L.UserConsultant
		GROUP BY ISNULL(BA.AgentNameFirst, '') + ' '
			,ISNULL(BA.AgentNameLast, '')
			,ISNULL(CAL.AccountAddress1 + ', ' + CAL.AccountAddressCity, '')
			,ISNULL(A.FirstName + ISNULL(' ' + A.LastName, ''), '')
		HAVING COUNT(L.IdLead) > 0
		ORDER BY COUNT(L.IdLead) DESC
	END

	IF OBJECT_ID('tempdb..#BrokerStats') IS NOT NULL  
	BEGIN
			SET @TotalCounts = (
					SELECT COUNT(*)
					FROM #BrokerStats
					)
			SET @IsRecord = 1
	END
	ELSE
	BEGIN
		SET @TotalCounts = (
				SELECT COUNT(*)
				FROM #BrokerStats1
				)
		SET @IsRecord = 2
	END

	IF (@IsDownload = 0)
	BEGIN
		IF (@IsRecord = 1)
		BEGIN
			SELECT TOP 500 *
			FROM #BrokerStats
			ORDER BY [Number of Referrals Received] DESC
		END
		ELSE
		BEGIN
			SELECT TOP 500 *
			FROM #BrokerStats1
			ORDER BY [Number of Referrals Received] DESC
		END
	END
	ELSE
	BEGIN
		IF (@IsRecord = 1)
		BEGIN
			SELECT *
			FROM #BrokerStats
			ORDER BY [Number of Referrals Received] DESC
		END
		ELSE
		BEGIN
			SELECT *
			FROM #BrokerStats1
			ORDER BY [Number of Referrals Received] DESC
		END
	END

	SELECT @TotalCounts AS TotalCounts

	SET NOCOUNT OFF
END
GO

GRANT EXECUTE
	ON [dbo].[usp_GetETeamBrokerStatsReport]
	TO [crm]