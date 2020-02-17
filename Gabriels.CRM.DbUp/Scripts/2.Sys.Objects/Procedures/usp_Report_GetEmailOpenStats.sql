SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetEmailOpenStats') IS NOT NULL
	DROP PROCEDURE usp_Report_GetEmailOpenStats
GO

CREATE PROCEDURE [dbo].[usp_Report_GetEmailOpenStats] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IdAgent NVARCHARTVP READONLY
AS
BEGIN
	DECLARE @AgentFlag BIT = 0

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdAgent
			)
		SET @AgentFlag = 1

	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	-----------------------------------------------------------------------------------------------------------------
	-- Get Email Sent Details
	-----------------------------------------------------------------------------------------------------------------
	SELECT ISNULL(b.FirstName,'')+' '+ISNULL(b.LastName,'') AS [Lead Name]
		,b.Email AS [Lead Email]
		,a.DateCreated AS [Mail Created Date]
		,a.IdCampaignEmail
		,a.IdCampaign
		,a.IdDripEmail
		,'Email Status' = CASE 
			WHEN a.validationstatus = '-1'
				THEN 'Unsuscribed'
			WHEN a.validationstatus = '0'
				THEN 'Unread'
			WHEN a.validationstatus = '1'
				THEN 'Read'
			WHEN a.validationstatus = '10'
				THEN 'Click Through'
			END
	INTO #LeadEmailOpen
	FROM dbo.CampaignEmail a WITH (NOLOCK)
	INNER JOIN dbo.Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
	LEFT JOIN @IdAgent T ON b.IdAgent = T.Value
	WHERE a.DateCreated >= @StartDate
		AND a.DateCreated < @EndDate
		AND (
			@AgentFlag = 0
			OR T.Value IS NOT NULL
			)

	--SELECT * FROM #LeadEmailOpen	
	-------------------------------------------------------------------------------------------------------------------------------
	SELECT b.[Lead Name]
		,b.[Lead Email]
		,b.[Mail Created Date]
		,a.Subject
		,b.[Email Status]
	FROM Queue_DripEmail a WITH (NOLOCK)
	INNER JOIN #LeadEmailOpen b ON a.IdCampaign = b.IdCampaign
	WHERE a.IdDripEmail = b.IdDripEmail
	ORDER BY b.[Mail Created Date]
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_GetEmailOpenStats]
	TO [crm]
