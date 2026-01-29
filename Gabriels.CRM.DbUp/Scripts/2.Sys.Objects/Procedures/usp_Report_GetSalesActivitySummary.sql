SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetSalesActivitySummary] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	DECLARE @TotalContacts INT
		,@TotalEmailActivity INT
		,@TotalCallActivity INT
		,@TotalPresentation INT
		,@TotalProposal INT
		,@TotalAgreements INT
		,@TotalClosed INT
		,@LoginIdAgent VARCHAR(300)
		,@IdWebsite INT = 0
		,@AgentFlag BIT = 0

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @LoginIdAgent = CASE 
			WHEN RecordType = 3
				THEN NULL
			ELSE IdAgent
			END
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	IF (
			@StartDate IS NULL
			OR @EndDate IS NULL
			)
	BEGIN
		SELECT '<span style=''display: block;text-align:center''>Date interval must be added in order to see results</span>' Message

		RETURN
	END

	SELECT a.IdContact
		,a.IdContactStatus
		,b.IdLead
		,b.IdLeadType
		,c.IdLeadActivity
		,c.ActivityType
		,c.Comments
	INTO #CompanyLeadData
	FROM Contact a WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN LeadActivity c WITH (NOLOCK) ON b.IdLead = c.IdLead
	LEFT JOIN @IdAgent T ON T.Value = A.IdAgent
	WHERE A.IdAccount = @IdAccount
		AND A.IdAccountGroup = @IdAccountGroup
		AND A.Active = 1
		AND (T.Value IS NOT NULL OR @AgentFlag = 0)
		--AND A.IdAgent = ISNULL(@LoginIdAgent, A.IdAgent)
		AND CONVERT(VARCHAR, A.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, A.DateCreated, 101) <= @EndDate
		AND (
			A.IdParentContact IS NULL
			OR ISNULL(A.IdParentContact, '') = ''
			)
		AND ActivityType IN (
			3000
			,3042
			,3008
			,3015
			,3019
			,40
			)

	DELETE
	FROM #CompanyLeadData
	WHERE ActivityType = 40
		AND Comments <> 'Closed'

	;WITH Totalcontacts
	AS (
		SELECT DISTINCT IdContact
		FROM #CompanyLeadData
		)
	SELECT @TotalContacts = COUNT(*)
	FROM Totalcontacts;

	WITH TotalEmailActivity
	AS (
		SELECT DISTINCT IdLeadActivity
		FROM #CompanyLeadData
		WHERE ActivityType = 3000
		)
	SELECT @TotalEmailActivity = COUNT(*)
	FROM TotalEmailActivity;

	WITH TotalCallActivity
	AS (
		SELECT DISTINCT IdLeadActivity
		FROM #CompanyLeadData
		WHERE ActivityType = 3042
		)
	SELECT @TotalCallActivity = COUNT(*)
	FROM TotalCallActivity;

	WITH TotalPresentation
	AS (
		SELECT DISTINCT IdLeadActivity
		FROM #CompanyLeadData
		WHERE ActivityType = 3008
		)
	SELECT @TotalPresentation = COUNT(*)
	FROM TotalPresentation;

	WITH TotalProposal
	AS (
		SELECT DISTINCT IdLeadActivity
		FROM #CompanyLeadData
		WHERE ActivityType = 3015
		)
	SELECT @TotalProposal = COUNT(*)
	FROM TotalProposal;

	WITH TotalAgreements
	AS (
		SELECT DISTINCT IdLeadActivity
		FROM #CompanyLeadData
		WHERE ActivityType = 3019
		)
	SELECT @TotalAgreements = COUNT(*)
	FROM TotalAgreements;

	WITH TotalClosed
	AS (
		SELECT DISTINCT IdLeadActivity
		FROM #CompanyLeadData
		WHERE ActivityType = 40
		)
	SELECT @TotalClosed = COUNT(*)
	FROM TotalClosed

	SELECT @TotalContacts AS Companies
		,@TotalEmailActivity AS [Total Email Activity]
		,@TotalCallActivity AS [Total Call Activity]
		,@TotalPresentation AS [Presentation]
		,@TotalProposal AS [Proposal]
		,@TotalAgreements AS [Agreements]
		,@TotalClosed AS [Closed]
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetSalesActivitySummary
	TO [crm]