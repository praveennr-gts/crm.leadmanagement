SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetSalesActivityDetail] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
	,@IdAgent NVARCHARTVP READONLY
	,@RangeDate INT = 0
AS
BEGIN
	DECLARE @StartDate DATETIME = NULL
		,@EndDate DATETIME = NULL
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

	IF @RangeDate <> 0
	BEGIN
		SELECT @StartDate = CASE 
				WHEN @RangeDate = 1
					THEN CAST(DATEADD(DD, - DAY(GETDATE()) + 1, GETDATE()) AS DATE)
				WHEN @RangeDate = 2
					THEN DATEADD(MM, - 1, CAST(DATEADD(DD, - DAY(GETDATE()) + 1, GETDATE()) AS DATE))
				WHEN @RangeDate = 3
					THEN DATEADD(MM, - 3, CAST(DATEADD(DD, - DAY(GETDATE()) + 1, GETDATE()) AS DATE))
				WHEN @RangeDate = 4
					THEN DATEADD(MM, - 6, CAST(DATEADD(DD, - DAY(GETDATE()) + 1, GETDATE()) AS DATE))
				WHEN @RangeDate = 5
					THEN CAST(YEAR(GETDATE()) AS VARCHAR) + '-01-01'
				END

		SELECT @EndDate = CASE 
				WHEN @RangeDate = 1
					THEN GETDATE()
				WHEN @RangeDate = 2
					THEN CAST(DATEADD(DD, - DAY(GETDATE()), GETDATE()) AS DATE)
				WHEN @RangeDate = 3
					THEN CAST(DATEADD(DD, - DAY(GETDATE()), GETDATE()) AS DATE)
				WHEN @RangeDate = 4
					THEN CAST(DATEADD(DD, - DAY(GETDATE()), GETDATE()) AS DATE)
				WHEN @RangeDate = 5
					THEN GETDATE()
				END
	END

	SELECT a.IdContact
		,a.FirstName + ' ' + a.LastName AS CompanyName
		,a.IdContactStatus
		,b.IdLead
		,b.IdLeadType
		,c.IdLeadActivity
		,c.ActivityType
		,c.DateCreated
		,d.Name AS [LeadSource]
	INTO #CompanyLeadData
	FROM Contact a WITH (NOLOCK)
	INNER JOIN Lead b WITH (NOLOCK) ON a.IdContact = b.IdContact
	LEFT JOIN LeadActivity c WITH (NOLOCK) ON b.IdLead = c.IdLead
	LEFT JOIN Configuration_Website_LeadTypes d WITH (NOLOCK) ON b.IdLeadType = d.IdLeadType
		AND d.Idwebsite = @IdWebsite
	LEFT JOIN @IdAgent T ON T.Value = A.IdAgent
	WHERE A.IdAccount = @IdAccount
		AND A.IdAccountGroup = @IdAccountGroup
		AND A.Active = 1
		AND (T.Value IS NOT NULL OR @AgentFlag = 0)
		---AND A.IdAgent = ISNULL(@LoginIdAgent, A.IdAgent)
		AND (
			(
				CONVERT(VARCHAR, A.DateCreated, 101) >= @StartDate
				AND CONVERT(VARCHAR, A.DateCreated, 101) <= @EndDate
				)
			OR @RangeDate = 0
			)
		AND (
			A.IdParentContact IS NULL
			OR ISNULL(A.IdParentContact, '') = ''
			)
		--AND C.ActivityType IN(3000,3042,3008,3015,3019)

		--SELECT * into DB_Testing_CompanyLeadData FROM #CompanyLeadData

	;WITH LatestDateWithCount
	AS (
		SELECT Idcontact
			,ActivityType
			,Datecreated
			,ROW_NUMBER() OVER (
				PARTITION BY Idcontact ORDER BY DateCreated ASC
				) AS dd
		FROM #CompanyLeadData
		WHERE ActivityType IN (
				3000
				,3042
				,3008
				,3015
				,3019
				)
		GROUP BY Idcontact
			,ActivityType
			,Datecreated
		)
		,LatestDateWithCount1
	AS (
		SELECT Idcontact
			,ActivityType
			,Datecreated
			,dd
			,ROW_NUMBER() OVER (
				PARTITION BY Idcontact ORDER BY dd DESC
				) AS ff
		FROM LatestDateWithCount
		)
	SELECT Idcontact
		,ActivityType
		,Datecreated AS LatestDate
		,dd AS TotalCount
	INTO #ActivityDateWithCount
	FROM LatestDateWithCount1
	WHERE ff = 1

	--SELECT * into DB_Testing_ActivityDateWithCount FROM #ActivityDateWithCount

	DECLARE @Contacts TABLE (
		Id INT Identity(1, 1)
		,IdContact INT
		,IdLead INT
		,CompanyName NVARCHAR(300)
		)

	INSERT INTO @Contacts (
		IdContact
		,IdLead
		,CompanyName
		)
	SELECT DISTINCT IdContact
		,IdLead
		,CompanyName
	FROM #CompanyLeadData

	--SELECT * into DB_Testing_Contacts FROM @Contacts

	;WITH Closed_Status
	AS (
		SELECT a.IdContact
			,b.DateCreated
			,ROW_NUMBER() OVER (
				PARTITION BY a.Idcontact ORDER BY DateCreated DESC
				) AS dd
		FROM @Contacts a
		INNER JOIN LeadActivity b WITH (NOLOCK) ON a.IdLead = b.IdLead
		WHERE b.ActivityType = 40
			AND b.Comments = 'Closed'
		)
	SELECT IdContact
		,DateCreated
	INTO #ClosedStatus
	FROM Closed_Status
	WHERE dd = 1

	--SELECT * into DB_Testing_ClosedStatus FROM #ClosedStatus

	;WITH ContactTags
	AS (
		SELECT a.IdContact
			,b.IdTag
			,c.[Name] AS TagName
		FROM @Contacts a
		INNER JOIN ContactTag b WITH (NOLOCK) ON a.IdContact = b.IdContact
		INNER JOIN Configuration_Tags c WITH (NOLOCK) ON b.IdTag = c.IdTag
		)
	SELECT IdContact
		,STUFF((
				SELECT ', ' + CAST(TagName AS VARCHAR(500)) [text()]
				FROM ContactTags
				WHERE IdContact = t.IdContact
				FOR XML PATH('')
					,TYPE
				).value('.', 'NVARCHAR(MAX)'), 1, 2, ' ') TagName
	INTO #Contacttags
	FROM ContactTags t
	GROUP BY IdContact

	--SELECT * into DB_Testing_Contacttags FROM #Contacttags

	SELECT DISTINCT 
	---a.IdContact
		a.CompanyName
		,c.LatestDate AS [Last Email Activity]
		,c.TotalCount AS [Total Email Activity]
		,d.LatestDate AS [Last Call Activity]
		,d.TotalCount AS [Total Call Activity]
		,e.LatestDate AS [Presentation]
		,f.LatestDate AS [Proposal]
		,g.LatestDate AS [Agreements]
		,h.DateCreated AS [Closed]
		,I.TagName AS [Tag]
		,b.LeadSource AS [Source]
	INTO #Final
	FROM @Contacts a
	LEFT JOIN #CompanyLeadData b ON a.IdContact = b.IdContact
	LEFT JOIN #ActivityDateWithCount c ON a.IdContact = c.IdContact
		AND c.ActivityType = 3000
	LEFT JOIN #ActivityDateWithCount d ON a.IdContact = d.IdContact
		AND d.ActivityType = 3042
	LEFT JOIN #ActivityDateWithCount e ON a.IdContact = e.IdContact
		AND e.ActivityType = 3008
	LEFT JOIN #ActivityDateWithCount f ON a.IdContact = f.IdContact
		AND f.ActivityType = 3015
	LEFT JOIN #ActivityDateWithCount g ON a.IdContact = g.IdContact
		AND g.ActivityType = 3019
	LEFT JOIN #ClosedStatus h ON a.IdContact = h.IdContact
	LEFT JOIN #Contacttags I ON a.IdContact = I.IdContact

	SELECT *
	FROM #Final
	WHERE ISNULL(CompanyName,'') <> ''
	ORDER BY CompanyName
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetSalesActivityDetail
	TO [crm]