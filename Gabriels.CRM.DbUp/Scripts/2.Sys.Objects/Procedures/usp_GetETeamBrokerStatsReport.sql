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
	,@IdAgent NVARCharTVP ReadOnly
	,@IdAppUserCityRealtyMember INT = NULL
	,@IdAppUserETeamMember INT = NULL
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
	,@IdAgentUserCityRealtyMember VARCHAR(30)=NULL

	Select @IdAgentUserCityRealtyMember=Case When RecordType=2 THEN IdRecord Else NULL End
	From AppUser 
	Where IdAppUser=@IdAppUserCityRealtyMember
	
	SELECT @IdPrimaryAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	INSERT INTO @Leads
	SELECT C.IdAgent
		,L.IdLead
		,L.Referral
	FROM Contact C WITH (NOLOCK)
	INNER JOIN LEAD L WITH (NOLOCK) ON L.IdContact = C.IdContact AND L.LeadFlag='Company Lead'
	LEFT JOIN ContactSecondaryOwners cso WITH(NOLOCK)
	ON c.IdContact=cso.IdContact
	LEFT JOIN dbo.Cache_Agent caa WITH (NOLOCK) ON c.IdAgent = caa.IdAgent
	WHERE C.Active = 1
		AND C.DateCreated >= @StartDate
		AND C.DateCreated <= @EndDate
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
		AND (C.IdAgent IN(Select Value  From  @IdAgent) OR NOT EXISTS(Select 1 From @IdAgent))
		AND (
			ISNULL(@IdRegion, '') = ''
				OR (
				ISNULL(@IdRegion, '') <> ''
				AND c.AccountHierarchy  LIKE '%/%'+Convert(varchar,@IdRegion)+'%/%'
				)
			);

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

	SELECT ISNULL(BA.AgentNameFirst,'')+' '+ISNULL(BA.AgentNameLast,'')  [Agent Name]
		,CP.AccountName [Office/Region]
		,SUM(D.Commission) [Total Commissions]
		,NULLIF(CAST(AVG(L.Referral) AS DECIMAL(4, 2)), 0.00) [Avg Referral Fee]
		,NULLIF(CAST(CAST(COUNT(D.IdDeal) AS FLOAT) / CAST(COUNT(L.IdLead) AS FLOAT) AS DECIMAL(4, 2)) * 100, 0.00) [Conversion Rate]
		,NULLIF(COUNT(L.IdLead), 0) [Number of Referrals Received]
	FROM @Leads L
	Inner Join Cache_Agent BA ON BA.IdAgent = L.IdAgent AND BA.IdAccountGroup=@IdAccountGroup
	Inner Join Cache_ParentAccounts CP ON BA.IdAccountGroup=CP.IdAccountGroup AND BA.IdAccount=CP.IdAccount
	LEFT JOIN @Deals D ON L.IdLead = D.IdLead
	GROUP BY ISNULL(BA.AgentNameFirst,'')+' ',ISNULL(BA.AgentNameLast,'')
		,CP.AccountName
	HAVING COUNT(L.IdLead) > 0
	ORDER BY COUNT(L.IdLead) DESC

	SET NOCOUNT OFF
END

GO

GRANT EXEC
	ON [dbo].usp_GetETeamBrokerStatsReport
	TO [crm]