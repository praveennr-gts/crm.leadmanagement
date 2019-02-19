SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetETeamBrokerStatsReport') IS NOT NULL
	DROP PROCEDURE usp_GetETeamBrokerStatsReport
GO

CREATE PROCEDURE [dbo].[usp_GetETeamBrokerStatsReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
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

	DECLARE @BaseAgents TABLE (
		IdAgent VARCHAR(50)
		,IdAccount INT
		,AgentName VARCHAR(100)
		,OfficeName VARCHAR(300)
		,TotalCommission MONEY
		,Avg_Referral INT
		,Deals INT
		,Referrals INT
		)
	DECLARE @Leads TABLE (
		IdAgent VARCHAR(50)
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
		,@IdAgent VARCHAR(50)

	SELECT @IdAgent = GTSAgentId
	FROM AppUser
	WHERE RecordType = 2
		AND IdAppUser = @IdUser

	SELECT @IdPrimaryAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	INSERT INTO @BaseAgents (
		IdAgent
		,IdAccount
		,AgentName
		,OfficeName
		)
	SELECT CA.IdAgent
		,CA.IdAccount
		,CA.AgentNameFirst + ' ' + ISNULL(CA.AgentNameLast, '')
		,CP.AccountName
	FROM Cache_Agent CA WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON CA.IdAccount = CP.IdAccount
		AND CP.IdAccountGroup = CA.IdAccountGroup
	WHERE CA.IdAccountGroup = @IdAccountGroup
		AND (
			CA.IdAgent = @IdAgent
			OR @IdAgent IS NULL
			)

	INSERT INTO @Leads
	SELECT C.IdAgent
		,L.IdLead
		,L.Referral
	FROM Contact C WITH (NOLOCK)
	INNER JOIN @BaseAgents BA ON C.IdAgent = BA.IdAgent
	INNER JOIN LEAD L WITH (NOLOCK) ON L.IdContact = C.IdContact
	WHERE C.Active = 1
		AND C.DateCreated >= @StartDate
		AND C.DateCreated <= @EndDate
		AND C.IdAccountGroup = @IdAccountGroup;

	WITH CTE
	AS (
		SELECT L.IdAgent
			,D.IdLead
			,D.IdDeal
			,CASE 
				WHEN D.IdAgentBuy = L.IdAgent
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

	SELECT BA.AgentName [Agent Name]
		,BA.OfficeName [Office/Region]
		,SUM(D.Commission) [Total Commissions]
		,NULLIF(CAST(AVG(L.Referral) AS DECIMAL(4, 2)), 0.00) [Avg Referral Fee]
		,NULLIF(CAST(CAST(COUNT(D.IdDeal) AS FLOAT) / CAST(COUNT(L.IdLead) AS FLOAT) AS DECIMAL(4, 2)) * 100, 0.00) [Conversion Rate]
		,NULLIF(COUNT(L.IdLead), 0) [Number of Referrals Received]
	FROM @BaseAgents BA
	LEFT JOIN @Leads L ON BA.IdAgent = L.IdAgent
	LEFT JOIN @Deals D ON L.IdLead = D.IdLead
	GROUP BY BA.AgentName
		,BA.OfficeName
	HAVING COUNT(L.IdLead) > 0
	ORDER BY COUNT(L.IdLead) DESC

	SET NOCOUNT OFF
END
GO

GRANT EXEC
	ON [dbo].usp_GetETeamBrokerStatsReport
	TO [crm]