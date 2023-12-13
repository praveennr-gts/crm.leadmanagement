SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [usp_Report_GetUnclaimedLeads] @IdAccountgroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@Startdate DATETIME
	,@Enddate DATETIME
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)

	--------------------------------------------------------
	-- Clean Dates
	--------------------------------------------------------
	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	SELECT @AccountHierarchy = AccountHierarchy
	FROM AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppuserContext = @IdAppUserContext

	-------------------------------Lead Routing Details-----------------------------------------------
	CREATE TABLE #ClaimRateReport_Lead (
		Idno INT IDENTITY(1, 1)
		,IdLead INT
		,LeadTypeName VARCHAR(100)
		,IdAgent VARCHAR(50)
		,StartRouted_Time DATETIME
		,EndRouted_Time DATETIME
		)

	INSERT INTO #ClaimRateReport_Lead
	SELECT DISTINCT b.IdLead
		,d.name
		,c.LatestNotifiedAgent
		,MIN(c.LastActivated)
		,MAX(c.LastActivated)
	FROM dbo.Archive_LeadRouting c WITH (NOLOCK)
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON c.IdLead = b.IdLead
	INNER JOIN dbo.Contact a WITH (NOLOCK) ON b.IdContact = a.IdContact
	INNER JOIN LeadType d WITH (NOLOCK) ON b.IdLeadType = d.IdLeadType
	WHERE a.IdAccountGroup = @IdAccountgroup
		AND (
			a.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR a.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
	GROUP BY b.IdLead
		,d.name
		,c.LatestNotifiedAgent
	HAVING MIN(c.LastActivated) >= @Startdate
		AND MAX(c.LastActivated) <= @Enddate

	-----------------------Leads Claimed and Routed Details-----------------------------------------------------------------
	CREATE TABLE #ClaimRateReport_ClaimedLead (Idlead INT)

	DECLARE @Mina INT = 0
		,@Maxa INT = 0

	SELECT @Mina = MIN(Idno)
		,@Maxa = max(Idno)
	FROM #ClaimRateReport_Lead

	WHILE @Mina <= @Maxa
	BEGIN
		INSERT INTO #ClaimRateReport_ClaimedLead (Idlead)
		SELECT DISTINCT C.IdLead
		FROM #ClaimRateReport_Lead c
		INNER JOIN dbo.LeadActivity d WITH (NOLOCK) ON c.IdLead = d.IdLead
			AND c.IdAgent = d.IdAgent
		WHERE c.Idno = @Mina
			AND d.ActivityType = 1
			AND d.Comments = 'Automated Lead Routing'
			AND convert(VARCHAR(16), d.datecreated, 120) >= convert(VARCHAR(16), c.StartRouted_Time, 120)
			AND convert(VARCHAR(16), d.datecreated, 120) <= convert(VARCHAR(16), c.EndRouted_Time, 120)

		SET @Mina = @Mina + 1
	END

	-----------------------Return the Unclaimed Leads-----------------------------
	SELECT DISTINCT A.IdLead
		,A.LeadTypeName AS [Lead Source]
		,ISNULL(D.FirstName, '') + ' ' + ISNULL(D.LastName, '') AS [Lead Name]
		,ISNULL(E.FirstName, '') + ' ' + ISNULL(E.LastName, '') AS [Agent Name]
		,F.Email
		,G.Phone
		,D.DateCreated
	FROM #ClaimRateReport_Lead A
	LEFT JOIN #ClaimRateReport_ClaimedLead B ON A.IdLead = B.Idlead
	LEFT JOIN LEAD C WITH (NOLOCK) ON A.IdLead = C.IdLead
	INNER JOIN Contact D WITH (NOLOCK) ON C.IdContact = D.IdContact
	LEFT JOIN vw_AppUser_AppUserContexts E WITH (NOLOCK) ON D.IdAgent = E.IdAgent
		AND ISNULL(E.IdAgent, '') <> ''
	LEFT JOIN ContactEmails F WITH (NOLOCK) ON D.IdContact = F.IdContact
		AND F.[Primary] = 1
	LEFT JOIN ContactPhones G WITH (NOLOCK) ON D.IdContact = G.IdContact
		AND G.[Primary] = 1
	WHERE B.Idlead IS NULL
	ORDER BY D.DateCreated DESC
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetUnclaimedLeads
	TO [crm]