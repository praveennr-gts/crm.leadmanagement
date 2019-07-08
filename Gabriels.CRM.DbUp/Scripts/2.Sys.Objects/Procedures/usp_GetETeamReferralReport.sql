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
	,@IdLeadType INT = NULL
	,@IdAgent VARCHAR(50) = NULL
	,@IdOffice VARCHAR(20) = NULL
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
	WHERE IdNo = 2;


	WITH CTE as(
	SELECT DISTINCT a.NAME AS 'Client Name',a.IdContact
		,STUFF((
				SELECT ',' + CTT.NAME
				FROM dbo.ContactTypes CT WITH (NOLOCK)
				INNER JOIN dbo.Contact_ContactTypes CTT WITH (NOLOCK) ON CT.IdContactType = CTT.IdContactType
				WHERE CT.IdContact = a.IdContact
				FOR XML PATH('')
				), 1, 1, '') AS 'Client Type'
		,'' AS 'Property purpose'	
		,cp.Bedrooms
		,cp.ResidentialBudget AS 'Budget'
		,ls.NAME AS 'Status'
		,lt.NAME AS 'Source'
		,caa.AgentNameFirst + ' ' + caa.AgentNameLast AS 'Assigned Broker'
		,cpa.AccountName AS 'DE Office'
		,'' AS 'DE Region'
		,apu.FirstName + ' ' + apu.LastName AS 'E-team Representative'
		,a.DateCreated AS 'Referral Date'
	FROM Contact a WITH (NOLOCK)	
	LEFT JOIN dbo.ContactPreference cp WITH (NOLOCK) ON a.IdContact = cp.idcontact
	INNER JOIN dbo.Lead l WITH (NOLOCK) ON a.IdContact = l.IdContact
	INNER JOIN dbo.Configuration_LeadStatus ls WITH (NOLOCK) ON l.IdLeadStatus = ls.IdLeadStatus AND ls.IdWebsite = @IdWebsite_Status
	INNER JOIN dbo.LeadType lt WITH (NOLOCK) ON l.IdLeadType = lt.IdLeadType
	LEFT JOIN dbo.Cache_Agent caa WITH (NOLOCK) ON a.IdAgent = caa.IdAgent
	LEFT JOIN dbo.Cache_ParentAccounts cpa WITH (NOLOCK) ON caa.IdAccountGroup = cpa.IdAccountGroup
		AND caa.IdAccount = cpa.IdAccount
	LEFT JOIN dbo.Appuser apu WITH (NOLOCK) ON a.IdAppUserConsultant = apu.IdAppUser
	LEFT JOIN dbo.ContactTypes cte WITH (NOLOCK) ON a.IdContact = cte.IdContact
	LEFT JOIN dbo.Deal de WITH (NOLOCK) ON l.IdLead = de.IdLead
	LEFT JOIN dbo.ContactPropertyType cpt WITH (NOLOCK) ON a.IdContact = cpt.IdContact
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
		AND a.DateCreated >= @StartDate
		AND a.DateCreated <= @EndDate)

		Select [Client Name],[Client Type],[Property purpose],ca.Country,Bedrooms,Budget,Status,Source,[Assigned Broker],[DE Office],[DE Region],[E-team Representative],[Referral Date]
		FROM cte a
		LEFT JOIN (
		SELECT IdContact
			,Country
			,ROW_NUMBER() OVER (
				PARTITION BY IdContactAddress ORDER BY IdContactAddress
				) AS RowNo
		FROM dbo.ContactAddresses WITH (NOLOCK)
		) ca ON a.IdContact = ca.IdContact
		AND RowNo = 1 
		where ISNULL(@Country, '') = ''
			OR (
				ISNULL(@Country, '') <> ''
				AND ca.Country = @Country
				)
			
END
GO

GRANT EXEC
ON [dbo].usp_GetETeamReferralReport
TO [crm]