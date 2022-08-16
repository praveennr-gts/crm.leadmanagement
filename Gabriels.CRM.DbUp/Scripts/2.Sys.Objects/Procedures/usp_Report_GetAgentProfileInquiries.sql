SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetAgentProfileInquiries] --680,2766020,'16718','2022-05-22','2022-05-25'
	@IdAccountgroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdRegion INT = NULL
	,@SearchTerm VARCHAR(100) = NULL
	,@IdAgent NVARCHARTVP READONLY
	,@Message VARCHAR(100) = NULL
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

	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	DECLARE @LoginIdAgent VARCHAR(50)
		,@UserAccountHierarchy NVARCHAR(300)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@LoginIdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
		,@UserAccountHierarchy = AccountHierarchy
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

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

	SELECT A.DateCreated AS [Date]
		,ISNULL(A.Firstname, '') + ' ' + ISNULL(A.LastName, '') AS [Name]
		,D.Email
		,E.Phone
		,C.[Message]
		,'<a href="' + C.ReferrerUrl + '" target="_blank">' + ISNULL(F.AgentNameFirst, '') + ' ' + ISNULL(F.AgentNameLast, '') + '</a>' AS [Agent Name]
		,H.RegionName AS [City Site]
	INTO #AgentProfileInquiryReport
	FROM Contact A WITH (NOLOCK)
	INNER JOIN Lead B WITH (NOLOCK) ON A.IdContact = B.IdContact
	INNER JOIN LeadRecordAssociation C WITH (NOLOCK) ON B.IdLead = C.IdLead
	LEFT JOIN ContactEmails D WITH (NOLOCK) ON A.IdContact = D.IdContact
		AND D.[Primary] = 1
	LEFT JOIN ContactPhones E WITH (NOLOCK) ON A.IdContact = E.IdContact
		AND E.[Primary] = 1
	LEFT JOIN Cache_Agent F WITH (NOLOCK) ON A.IdAgent = F.IdAgent
		AND F.IdAccountGroup = A.IdAccountGroup
	LEFT JOIN Cache_ParentAccounts G WITH (NOLOCK) ON A.IdAccountGroup = G.IdAccountGroup
		AND A.IdAccount = G.IdAccount
	LEFT JOIN Regions H WITH (NOLOCK) ON G.IdWebsite = H.IdWebsite
		AND G.ClientIdWebSite = H.RegionIdWebsite
	LEFT JOIN @AccountHierarchy I ON I.IdAccountGroup = A.IdAccountGroup
	LEFT JOIN @IdAgent T ON A.IdAgent = T.Value
	WHERE A.Active = 1
		AND A.IdAccountGroup = @IdAccountGroup
		AND (
			A.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR A.AccountHierarchy LIKE @UserAccountHierarchy + '%'
			)
		AND A.IdAgent = ISNULL(@LoginIdAgent, A.IdAgent)
		AND C.RecordType = 2
		AND (
			ISNULL(@IdRegion, '') = ''
			OR (
				ISNULL(@IdRegion, '') <> ''
				AND A.AccountHierarchy LIKE I.AccountHierarchy + '%'
				)
			)
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)
		AND CONVERT(VARCHAR, A.DateCreated, 101) >= @StartDate
		AND CONVERT(VARCHAR, A.DateCreated, 101) <= @EndDate

	SELECT [Date]
		,[Name]
		,[Email]
		,[Phone]
		,[Message]
		,[Agent Name]
		,[City Site]
	FROM #AgentProfileInquiryReport
	WHERE (
			ISNULL(@SearchTerm, '') <> ''
			AND (
				[Name] LIKE '%' + @SearchTerm + '%'
				OR [Email] LIKE '%' + @SearchTerm + '%'
				OR [Phone] LIKE '%' + @SearchTerm + '%'
				)
			)
		OR (
			ISNULL(@Message, '') <> ''
			AND [Message] LIKE '%' + @Message + '%'
			)
		OR (
			1 = CASE 
				WHEN (
						ISNULL(@SearchTerm, '') = ''
						AND ISNULL(@Message, '') = ''
						)
					THEN 1
				END
			)
END
GO

GRANT EXEC
	ON usp_Report_GetAgentProfileInquiries
	TO CRM