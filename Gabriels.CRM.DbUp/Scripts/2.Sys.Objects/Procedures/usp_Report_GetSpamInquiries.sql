SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetSpamInquiries]
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@StartDate DATETIME,
	@EndDate DATETIME
AS
BEGIN

	--------------------------------------------------------
	-- Temporary Variables
	--------------------------------------------------------

	DECLARE @IdWebsite INT


	--------------------------------------------------------
	-- Create Temp Tables
	--------------------------------------------------------

	CREATE TABLE #SpamList
	(
		[LogDateTime] DATETIME,
		[SPName] VARCHAR(200),
		[SPParameters] VARCHAR(MAX),
		[IdWebsite] INT,
		[Email] VARCHAR(200),
		[Name] VARCHAR(100),
		[IdRecord] VARCHAR(50),
		[RecordType] INT,
		[Message] VARCHAR(MAX),
		[SEOUrl] VARCHAR(200),
		[RequestDateTime] VARCHAR(50),
		[AgentName] VARCHAR(200)
	)


	--------------------------------------------------------
	-- Clean Dates
	--------------------------------------------------------

	IF @EndDate <= @StartDate
		BEGIN
			SET @EndDate = DATEADD(D, 1, @StartDate)
		END
	

	--------------------------------------------------------
	-- Get Account Details
	--------------------------------------------------------

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount


	--------------------------------------------------------
	-- Get Spam Requests
	--------------------------------------------------------

	INSERT INTO #SpamList
	(
		[LogDateTime], [SPName], [SPParameters], [IdWebsite], [Email]
	)
	SELECT
		[LogDateTime], [SPName], [SPParameters], [IdWebsite], [Email]
	FROM Log_SpamRequest WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite
		AND LogDateTime >= @StartDate
		AND LogDateTime < @EndDate
		AND SPName = 'usp_CRM_SaveLead'


	--------------------------------------------------------
	-- Parse Name
	--------------------------------------------------------
	
	UPDATE a
	SET [Name] = CASE WHEN c.Value LIKE '''%''' THEN SUBSTRING(c.Value,2,LEN(c.Value)-2) ELSE c.Value END
	FROM #SpamList a
		CROSS APPLY dbo.Split(', ' + [SPParameters], ', @') b
		CROSS APPLY dbo.Split(b.Value,' = ') c
	WHERE b.Value LIKE 'Name = %'
		AND c.Value NOT IN ('Name','NULL')
	

	--------------------------------------------------------
	-- Parse IdRecord
	--------------------------------------------------------
	
	UPDATE a
	SET IdRecord = CASE WHEN c.Value LIKE '''%''' THEN SUBSTRING(c.Value,2,LEN(c.Value)-2) ELSE c.Value END
	FROM #SpamList a
		CROSS APPLY dbo.Split(', ' + [SPParameters], ', @') b
		CROSS APPLY dbo.Split(b.Value,' = ') c
	WHERE b.Value LIKE 'IdRecord = %'
		AND c.Value NOT IN ('IdRecord','NULL')


	--------------------------------------------------------
	-- Parse RecordType
	--------------------------------------------------------
	
	UPDATE a
	SET [RecordType] = CASE WHEN c.Value LIKE '''%''' THEN SUBSTRING(c.Value,2,LEN(c.Value)-2) ELSE c.Value END
	FROM #SpamList a
		CROSS APPLY dbo.Split(', ' + [SPParameters], ', @') b
		CROSS APPLY dbo.Split(b.Value,' = ') c
	WHERE b.Value LIKE 'RecordType = %'
		AND c.Value NOT IN ('RecordType','NULL')


	--------------------------------------------------------
	-- Parse Message
	--------------------------------------------------------
	
	UPDATE a
	SET [Message] = CASE WHEN c.Value LIKE '''%''' THEN SUBSTRING(c.Value,2,LEN(c.Value)-2) ELSE c.Value END
	FROM #SpamList a
		CROSS APPLY dbo.Split(', ' + [SPParameters], ', @') b
		CROSS APPLY dbo.Split(b.Value,' = ') c
	WHERE b.Value LIKE 'Message = %'
		AND c.Value NOT IN ('Message','NULL')


	--------------------------------------------------------
	-- Parse SEOUrl
	--------------------------------------------------------
	
	UPDATE a
	SET [SEOUrl] = CASE WHEN c.Value LIKE '''%''' THEN SUBSTRING(c.Value,2,LEN(c.Value)-2) ELSE c.Value END
	FROM #SpamList a
		CROSS APPLY dbo.Split(', ' + [SPParameters], ', @') b
		CROSS APPLY dbo.Split(b.Value,' = ') c
	WHERE b.Value LIKE 'SEOUrl = %'
		AND c.Value NOT IN ('SEOUrl','NULL')


	--------------------------------------------------------
	-- Parse RequestDateTime
	--------------------------------------------------------
	
	UPDATE a
	SET [RequestDateTime] = CASE WHEN c.Value LIKE '''%''' THEN SUBSTRING(c.Value,2,LEN(c.Value)-2) ELSE c.Value END
	FROM #SpamList a
		CROSS APPLY dbo.Split(', ' + [SPParameters], ', @') b
		CROSS APPLY dbo.Split(b.Value,' = ') c
	WHERE b.Value LIKE 'RequestDateTime = %'
		AND c.Value NOT IN ('RequestDateTime','NULL')


	--------------------------------------------------------
	-- Get Agent Name
	--------------------------------------------------------

	UPDATE a
	SET [AgentName] = LTRIM(RTRIM(ISNULL(b.AgentNameFirst,'') + ' ' + ISNULL(b.AgentNameLast,'')))
	FROM #SpamList a
		INNER JOIN dbo.Cache_Agent b
			ON a.IdWebsite = b.IdWebsite
				AND a.IdRecord = CONVERT(VARCHAR,b.IdWebsite) + '-a-' + b.IdAgent
	WHERE a.RecordType = 2


	--------------------------------------------------------
	-- Return Spam Requests
	--------------------------------------------------------

	SELECT
		[Message Date]	= [LogDateTime],
		[Inquiry Type]	= CASE WHEN [RecordType] = 1 THEN 'Listing' ELSE 'Agent' END,
		[IdListing]		= CASE WHEN [RecordType] = 1 THEN [IdRecord] ELSE NULL END,
		[Agent Name]	= [AgentName],
		[Sender Email]	= [Email],
		[Sender Name]	= [Name],
		[Message]		= [Message],
		[Referrer URL]	= [SEOUrl],
		[Request Date]	= [RequestDateTime]
	FROM #SpamList
	ORDER BY [LogDateTime]

END


GO

GRANT EXEC
	ON [dbo].usp_Report_GetSpamInquiries
	TO [crm]