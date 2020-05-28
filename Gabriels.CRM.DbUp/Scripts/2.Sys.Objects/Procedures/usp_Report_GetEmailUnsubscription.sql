SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetEmailUnsubscription') IS NOT NULL
	DROP PROCEDURE usp_Report_GetEmailUnsubscription
GO

CREATE PROCEDURE [dbo].[usp_Report_GetEmailUnsubscription] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@IdAgent NVARCHARTVP READONLY
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	--------------------------------------------------------
	-- Temporary Variables
	--------------------------------------------------------
	DECLARE @IdWebsite INT
		,@AccountHierarchy NVARCHAR(200)
		,@AgentExists BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentExists = 1

	--------------------------------------------------------
	-- Get Website Info
	--------------------------------------------------------
	SELECT @IdWebsite = ClientIdWebSite
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	--------------------------------------------------------
	-- Get Unsubscription Email Details
	--------------------------------------------------------
	SELECT A.Email AS [Email]
		,B.IdAgent
		,B.AgentNameFirst + ISNULL(' ' + B.AgentNameLast, '') AS [Unsubscribed Agent]
		,a.DateCreated AS [Date Unsubscribed]
		,a.[Source] [Type]
	INTO #Reports
	FROM dbo.Configuration_UnsubscribedEmails a WITH (NOLOCK)
	LEFT JOIN Cache_Agent B WITH (NOLOCK) ON a.IdAgent = b.IdAgent
	LEFT JOIN @IdAgent C ON C.Value = B.IdAgent
	LEFT JOIN Configuration_CorpRegionWebsiteMapping CW ON a.IdWebsite = CW.RegionIdWebsite
	WHERE (
			a.IdWebsite = @IdWebsite
			OR CW.CorpIdWebsite = @IdWebsite
			)
		AND (
			B.AccountHierarchy LIKE @AccountHierarchy + '%'
			OR ISNULL(a.IdAgent, '') = ''
			)
		AND (
			@AgentExists = 0
			OR C.[Value] IS NOT NULL
			)
		AND a.DateCreated >= @StartDate
		AND a.DateCreated < @EndDate

	SELECT DISTINCT R.[Email]
		,R.[Unsubscribed Agent]
		,R.[Date Unsubscribed]
		,R.[Type]
	FROM #Reports R
	INNER JOIN Contact CT WITH (NOLOCK) ON CT.AccountHierarchy LIKE @AccountHierarchy + '%'
		AND CT.Active = 1
		AND CT.IdAgent = ISNULL(R.IdAgent, CT.IdAgent)
	INNER JOIN ContactEmails CE WITH (NOLOCK) ON CT.IdContact = CE.IdContact
		AND CE.Email = R.Email
		AND CE.[Primary] = 1
	ORDER BY [Date Unsubscribed] DESC		
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetEmailUnsubscription
	TO [crm]