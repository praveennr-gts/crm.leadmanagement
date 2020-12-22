SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetSpamInquiries_Kuper]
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
		[SPParameters] VARCHAR(MAX),
		[Email] VARCHAR(200),
		[Message] VARCHAR(MAX)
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
	-- Get Spam Requests from Log_SpamRequest table
	--------------------------------------------------------

	INSERT INTO #SpamList
	(
		[LogDateTime],[SPParameters], [Email]
	)
	SELECT
		[LogDateTime],[SPParameters], [Email]
	FROM Log_SpamRequest WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite
		AND LogDateTime >= @StartDate
		AND LogDateTime < @EndDate
		AND SPName = 'usp_CRM_SaveLead'
	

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
		-- Get Spam Requests from SpamEmails table
	--------------------------------------------------------
	
	INSERT INTO #SpamList
	SELECT DateTime,'',Email,comments
	FROM dbo.SpamEmails WITH (NOLOCK)
	WHERE IdAccountGroup=@IdAccountGroup
		AND IdAccount=@IdAccount
		AND DateTime >= @StartDate
		AND DateTime < @EndDate

	--------------------------------------------------------
	-- Return Spam Requests
	--------------------------------------------------------

	SELECT
		[Message Date]	= [LogDateTime],
		[Sender Email]	= [Email],
		[Message]	= [Message]
	FROM #SpamList
	ORDER BY [LogDateTime]

END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetSpamInquiries_Kuper
	TO [crm]

