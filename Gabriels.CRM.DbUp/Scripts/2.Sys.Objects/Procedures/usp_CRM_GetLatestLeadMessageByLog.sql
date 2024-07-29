SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetLatestLeadMessageByLog] @IdAppUserContext INT
	,@RecordCount INT = 10
	,@TimeUnit INT = 0
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 0
AS
BEGIN
	DECLARE @IdWebsite INT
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

	SELECT @IdWebsite = B.IdWebsite
	FROM [vw_AppUser_AppUserContexts] A WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts B WITH (NOLOCK) ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAppUserContext = @IdAppUserContext

	DECLARE @RecentInquiriesResults AS TABLE (
		[Name] VARCHAR(200)
		,[Message] VARCHAR(MAX)
		,DateCreated DATETIME
		,LeadAggregationSource VARCHAR(200)
		,ContactEmail VARCHAR(300)
		,ContactPhone VARCHAR(300)
		,AgentName VARCHAR(300)
		,IdRecord VARCHAR(1000)
		,RecordType INT
		)

	INSERT INTO @RecentInquiriesResults (
		[Name]
		,[Message]
		,DateCreated
		,LeadAggregationSource
		,ContactEmail
		,ContactPhone
		,AgentName
		,IdRecord
		,RecordType
		)
	SELECT TOP (@RecordCount) A.Name
		,A.Message
		,A.DateCreated
		,CASE 
			WHEN A.RecordType = 2
				THEN 'Agent Profile Pages'
			WHEN A.RecordType = 3
				THEN 'Office Profile Pages'
			ELSE 'Listing Details Pages'
			END
		,A.Email
		,A.Phone
		,ISNULL(B.AgentNameFirst, '') + ' ' + ISNULL(B.AgentNameLast, '')
		,A.IdRecord
		,A.RecordType
	FROM dbo.BrokerWebsite_WebsiteLeads A WITH (NOLOCK)
	LEFT JOIN Cache_Agent B WITH (NOLOCK) ON A.ClientIdWebsite = B.IdWebsite
		AND A.ContactIdAgent = B.IdAgent
	WHERE A.IdWebsite = @IdWebsite
		AND 1 = CASE 
			WHEN @TimeUnit = 0
				THEN 1
			WHEN @TimeUnit <> 0
				AND CONVERT(DATE, A.DateCreated) >= CONVERT(DATE, @StartDate)
				AND CONVERT(DATE, A.DateCreated) <= CONVERT(DATE, @EndDate)
				THEN 1
			ELSE 0
			END
	ORDER BY A.DateCreated DESC

	SELECT [Name]
		,[Message]
		,DateCreated
		,LeadAggregationSource
		,ContactEmail
		,ContactPhone
		,CASE 
			WHEN ISNULL(AgentName, '') <> ''
				THEN AgentName
			ELSE 'Admin'
			END AS AgentName
		,IdRecord
		,RecordType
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
						WHEN @OrderBy = 'AgentName'
							THEN AgentName
						ELSE CONVERT(CHAR(20), DateCreated, 120)
						END
			END DESC
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetLatestLeadMessageByLog
	TO [crm]