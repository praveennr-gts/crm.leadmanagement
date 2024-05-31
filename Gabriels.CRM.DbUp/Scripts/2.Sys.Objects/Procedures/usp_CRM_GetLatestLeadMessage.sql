SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetLatestLeadMessage] @IdAppUserContext INT
	,@RecordCount INT = 10
	,@TimeUnit INT = 0
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from    
	-- interfering with SELECT statements.    
	SET NOCOUNT ON;

	DECLARE @AccountHierarchy NVARCHAR(400)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IdAgent VARCHAR(50)
		,@IdAppUser INT
		,@IdWebsite INT
		,@StartDate DATETIME = NULL
		,@EndDate DATETIME = GETDATE()

	IF ISNULL(@OrderBy, '') = ''
	BEGIN
		SET @OrderBy = 'DateCreated'
	END

	IF @TimeUnit = 0
	BEGIN
		SET @StartDate = NULL
		SET @EndDate = NULL
	END

	IF @TimeUnit = 1
	BEGIN
		SET @StartDate = DATEADD(DAY, - 7, GETDATE())
	END

	IF @TimeUnit = 2
	BEGIN
		SET @StartDate = DATEADD(DAY, - 30, GETDATE())
	END

	IF @TimeUnit = 3
	BEGIN
		SET @StartDate = DATEADD(DAY, - 60, GETDATE())
	END

	IF @TimeUnit = 4
	BEGIN
		SET @StartDate = DATEADD(DAY, - 90, GETDATE())
	END

	IF @TimeUnit = 5
	BEGIN
		SET @StartDate = DATEADD(MONTH, - 6, GETDATE())
	END

	IF @TimeUnit = 6
	BEGIN
		SET @StartDate = DATEADD(MONTH, - 12, GETDATE())
	END

	SELECT @AccountHierarchy = A.AccountHierarchy
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(A.IdAccountGroup, A.IdAccount)
		,@IdAccountGroup = A.IdAccountGroup
		,@IdAgent = CASE 
			WHEN A.RecordType = 2
				THEN A.IdAgent
			ELSE NULL
			END
		,@IdAppUser = A.IdAppUser
		,@IdWebsite = B.IdWebsite
	FROM [vw_AppUser_AppUserContexts] A WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts B WITH (NOLOCK) ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAppUserContext = @IdAppUserContext

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Website_LeadTypes
			WHERE IdWebsite = @IdWebsite
			)
		SET @IdWebsite = 0

	DECLARE @RecentInquiriesResults AS TABLE (
		[Name] VARCHAR(200)
		,IdLead INT
		,[Message] VARCHAR(MAX)
		,Title VARCHAR(500)
		,IdRecord VARCHAR(1000)
		,RecordType INT
		,DateCreated DATETIME
		,PropertyLink VARCHAR(MAX)
		,IdContact INT
		,LeadAggregationSource VARCHAR(200)
		,PropertyAddress VARCHAR(500)
		,ListingDetails VARCHAR(500)
		,IsFollowUpEmailSent BIT
		,ContactEmail VARCHAR(300)
		,ContactPhone VARCHAR(300)
		,AgentName VARCHAR(300)
		)

	IF ISNULL(@IdAgent, '') = ''
	BEGIN
		INSERT INTO @RecentInquiriesResults (
			[Name]
			,IdLead
			,[Message]
			,Title
			,IdRecord
			,RecordType
			,DateCreated
			,PropertyLink
			,IdContact
			,LeadAggregationSource
			,PropertyAddress
			,ListingDetails
			,IsFollowUpEmailSent
			,ContactEmail
			,ContactPhone
			,AgentName
			)
		SELECT TOP (@RecordCount) Name = ISNULL(ct.Firstname, '') + ' ' + ISNULL(ct.LastName, '')
			,IdLead = b.IdLead
			,[Message] = REPLACE(a.[Message], '\n', '<br/>')
			,Title = ISNULL(c.Title, '')
			,IdRecord = CASE 
				WHEN a.IdRecord LIKE '180-l-%'
					THEN 'SothebysRealty.COM-' + a.IdRecord
				WHEN a.IdRecord LIKE '527-l-%'
					THEN 'Elliman.com' ----REPLACE (a.IdRecord,'527-l-','526-l-')    
				ELSE a.IdRecord
				END
			,RecordType = a.RecordType
			,DateCreated = a.DateCreated
			,PropertyLink = CASE 
				WHEN a.IdRecord LIKE '180-l-%'
					THEN 'https://www.sothebysrealty.com/eng/sales/detail/' + a.IdRecord
				ELSE coalesce(a.ReferrerUrl, c.PropertyLink, '')
				END
			,IdContact = ct.IdContact
			,LeadAggregationSource = ISNULL(cwl.Name, '')
			,[PropertyAddress] = CASE 
				WHEN ISNULL(C.Address, '') <> ''
					THEN REVERSE(SUBSTRING(REVERSE(LEFT(C.Address, LEN(C.Address) - CHARINDEX(' ', REVERSE(C.Address), 0) + 1)), 3, 9999))
				ELSE ''
				END
			,[ListingDetails] = CASE 
				WHEN ISNULL(A.ListingPrice, '') <> ''
					THEN CASE 
							WHEN A.ListingPrice < 1000000
								THEN FORMAT(A.ListingPrice, '$0,K')
							ELSE FORMAT(A.ListingPrice, '$0,,.000M')
							END
				ELSE ''
				END + CASE 
				WHEN ISNULL(A.Bedroom, '') <> ''
					THEN + ' | ' + A.Bedroom + ' BD'
				ELSE ''
				END + CASE 
				WHEN ISNULL(A.Bathroom, '') <> ''
					THEN ' / ' + A.Bathroom + ' BA'
				ELSE ''
				END
			,[IsFollowUpEmailSent] = CASE 
				WHEN F.IdContact IS NOT NULL
					THEN 1
				ELSE 0
				END
			,ce.Email
			,cp.Phone
			,ISNULL(ca.AgentNameFirst, '') + ' ' + ISNULL(ca.AgentNameLast, '')
		FROM dbo.LeadRecordAssociation a WITH (NOLOCK)
		INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
		INNER JOIN dbo.Contact ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
		LEFT JOIN dbo.ContactEmails ce WITH (NOLOCK) ON ce.IdContact = ct.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN dbo.ContactPhones cp WITH (NOLOCK) ON cp.IdContact = ct.IdContact
			AND cp.[Primary] = 1
		LEFT JOIN dbo.Cache_Agent ca WITH (NOLOCK) ON ct.IdAgent = ca.IdAgent
			AND ct.IdAccountGroup = ca.IdAccountGroup
		LEFT JOIN dbo.RecordLookup c WITH (NOLOCK) ON a.IdRecord = c.IdRecord
		LEFT JOIN dbo.Contact_Users cu WITH (NOLOCK) ON ct.IdContact = cu.IdContact
			AND cu.SharedIdAppUser = @IdAppUser
		LEFT JOIN dbo.Configuration_Website_LeadTypes cwl WITH (NOLOCK) ON b.IdLeadType = cwl.IdLeadType
			AND cwl.IdWebsite = @IdWebsite
		LEFT JOIN FollowUpNotificationEmail F WITH (NOLOCK) ON ct.IdContact = F.IdContact
		WHERE (
				ct.IdAgent = ct.IdAgent
				OR cu.IdContact IS NOT NULL
				)
			AND (
				ct.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR ct.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			AND ct.IdAccountGroup = @IdAccountGroup
			AND ct.IdContactStatus > 0
			AND @IdAppUser <> 2215
			AND 1 = CASE 
				WHEN @TimeUnit = 0
					THEN 1
				WHEN @TimeUnit <> 0
					AND CONVERT(DATE, a.DateCreated) >= CONVERT(DATE, @StartDate)
					AND CONVERT(DATE, a.DateCreated) <= CONVERT(DATE, @EndDate)
					THEN 1
				ELSE 0
				END
		ORDER BY a.DateCreated DESC
	END
	ELSE
	BEGIN
			;

		WITH cte_TmpContact
		AS (
			SELECT A.FirstName
				,A.LastName
				,A.IdContact
				,A.IdAgent
				,A.IdAccountGroup
			FROM Contact A WITH (NOLOCK)
			LEFT JOIN dbo.Contact_Users CU WITH (NOLOCK) ON A.IdContact = CU.IdContact
				AND CU.SharedIdAppUser = @IdAppUser
			WHERE (A.IdAgent = @IdAgent)
				AND (
					A.IdAccount = @IdAccount
					OR @IdAccount = 0
					OR A.AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND A.IdAccountGroup = @IdAccountGroup
				AND A.IdContactStatus > 0
			)
		--08/21/15: Adjust DateCreated with UTC offset for display    
		INSERT INTO @RecentInquiriesResults (
			[Name]
			,IdLead
			,[Message]
			,Title
			,IdRecord
			,RecordType
			,DateCreated
			,PropertyLink
			,IdContact
			,LeadAggregationSource
			,PropertyAddress
			,ListingDetails
			,IsFollowUpEmailSent
			,ContactEmail
			,ContactPhone
			,AgentName
			)
		SELECT TOP (@RecordCount) Name = ISNULL(ct.Firstname, '') + ' ' + ISNULL(ct.LastName, '')
			,IdLead = b.IdLead
			,[Message] = REPLACE(a.[Message], '\n', '<br/>')
			,Title = ISNULL(c.Title, '')
			,IdRecord = CASE 
				WHEN a.IdRecord LIKE '180-l-%'
					THEN 'SothebysRealty.COM-' + a.IdRecord
				WHEN a.IdRecord LIKE '527-l-%'
					THEN 'Elliman.com' ----REPLACE (a.IdRecord,'527-l-','526-l-')    
				ELSE a.IdRecord
				END
			,RecordType = a.RecordType
			,DateCreated = a.DateCreated
			,PropertyLink = CASE 
				WHEN a.IdRecord LIKE '180-l-%'
					THEN 'https://www.sothebysrealty.com/eng/sales/detail/' + a.IdRecord
				ELSE coalesce(a.ReferrerUrl, c.PropertyLink, '')
				END
			,IdContact = ct.IdContact
			,LeadAggregationSource = ISNULL(cwl.Name, '')
			,[PropertyAddress] = CASE 
				WHEN ISNULL(C.Address, '') <> ''
					THEN REVERSE(SUBSTRING(REVERSE(LEFT(C.Address, LEN(C.Address) - CHARINDEX(' ', REVERSE(C.Address), 0) + 1)), 3, 9999))
				ELSE ''
				END
			,[ListingDetails] = CASE 
				WHEN ISNULL(A.ListingPrice, '') <> ''
					THEN CASE 
							WHEN A.ListingPrice < 1000000
								THEN FORMAT(A.ListingPrice, '$0,K')
							ELSE FORMAT(1000000.00, '$0,,.000M')
							END
				ELSE ''
				END + CASE 
				WHEN ISNULL(A.Bedroom, '') <> ''
					THEN ' | ' + A.Bedroom + ' BD'
				ELSE ''
				END + CASE 
				WHEN ISNULL(A.Bathroom, '') <> ''
					THEN ' / ' + A.Bathroom + ' BA'
				ELSE ''
				END
			,[IsFollowUpEmailSent] = CASE 
				WHEN F.IdContact IS NOT NULL
					THEN 1
				ELSE 0
				END
			,ce.Email
			,cp.Phone
			,ISNULL(ca.AgentNameFirst, '') + ' ' + ISNULL(ca.AgentNameLast, '')
		FROM cte_TmpContact ct WITH (NOLOCK)
		INNER JOIN dbo.Lead b WITH (NOLOCK) ON ct.IdContact = b.IdContact
		INNER JOIN dbo.LeadRecordAssociation a WITH (NOLOCK) ON b.IdLead = a.IdLead
		LEFT JOIN dbo.ContactEmails ce WITH (NOLOCK) ON ce.IdContact = ct.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN dbo.ContactPhones cp WITH (NOLOCK) ON cp.IdContact = ct.IdContact
			AND cp.[Primary] = 1
		LEFT JOIN dbo.Cache_Agent ca WITH (NOLOCK) ON ct.IdAgent = ca.IdAgent
			AND ct.IdAccountGroup = ca.IdAccountGroup
		LEFT JOIN dbo.RecordLookup c WITH (NOLOCK) ON a.IdRecord = c.IdRecord
		LEFT JOIN dbo.Configuration_Website_LeadTypes cwl WITH (NOLOCK) ON b.IdLeadType = cwl.IdLeadType
			AND cwl.IdWebsite = @IdWebsite
		LEFT JOIN FollowUpNotificationEmail F WITH (NOLOCK) ON ct.IdContact = F.IdContact
		WHERE 1 = CASE 
				WHEN @TimeUnit = 0
					THEN 1
				WHEN @TimeUnit <> 0
					AND CONVERT(DATE, a.DateCreated) >= CONVERT(DATE, @StartDate)
					AND CONVERT(DATE, a.DateCreated) <= CONVERT(DATE, @EndDate)
					THEN 1
				ELSE 0
				END
		ORDER BY a.DateCreated DESC
	END

	SELECT [Name]
		,IdLead
		,[Message]
		,Title
		,IdRecord
		,RecordType
		,DateCreated
		,PropertyLink
		,IdContact
		,LeadAggregationSource
		,PropertyAddress
		,ListingDetails
		,IsFollowUpEmailSent
		,ContactEmail
		,ContactPhone
		,CASE 
			WHEN ISNULL(AgentName, '') <> ''
				THEN AgentName
			ELSE 'Admin'
			END AS AgentName
	FROM @RecentInquiriesResults
	ORDER BY CASE 
			WHEN @OrderAscending = 1
				THEN CASE 
						WHEN @OrderBy = 'Name'
							THEN Name
						WHEN @OrderBy = 'LeadAggregationSource'
							THEN LeadAggregationSource
						WHEN @OrderBy = 'DateCreated'
							THEN CONVERT(CHAR(20), DateCreated, 120)
						WHEN @OrderBy = 'PropertyAddress'
							THEN PropertyAddress
						WHEN @OrderBy = 'AgentName'
							THEN AgentName
						ELSE CONVERT(CHAR(20), DateCreated, 120)
						END
			END ASC
		,CASE 
			WHEN @OrderAscending = 0
				THEN CASE 
						WHEN @OrderBy = 'Name'
							THEN Name
						WHEN @OrderBy = 'LeadAggregationSource'
							THEN LeadAggregationSource
						WHEN @OrderBy = 'DateCreated'
							THEN CONVERT(CHAR(20), DateCreated, 120)
						WHEN @OrderBy = 'PropertyAddress'
							THEN PropertyAddress
						WHEN @OrderBy = 'AgentName'
							THEN AgentName
						ELSE CONVERT(CHAR(20), DateCreated, 120)
						END
			END DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLatestLeadMessage
	TO [crm]