GO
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
	,@IdAgent VARCHAR(50) = NULL
AS
BEGIN
	IF @StartDate = @EndDate
	BEGIN
		SET @EndDate = DATEADD(D, 1, @StartDate)
	END

	-----------------------------------------------------------------------------------------------------------------
	-- Get Email Sent Details
	-----------------------------------------------------------------------------------------------------------------
	SELECT b.NAME AS [Lead Name]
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
	WHERE a.DateCreated >= @StartDate
		AND a.DateCreated < @EndDate
		AND b.IdAgent = @IdAgent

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

GRANT EXEC ON [dbo].[usp_Report_GetEmailOpenStats] TO [crm]