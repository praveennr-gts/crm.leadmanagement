SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetEmailOpenStats') IS NOT NULL
	DROP PROCEDURE usp_Report_GetEmailOpenStats
GO

CREATE PROCEDURE [dbo].[usp_Report_GetEmailOpenStats] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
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

	SELECT @IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)

	SELECT C.IdContact
		,ISNULL(C.FirstName, '') + ISNULL(' ' + C.LastName, '') [Lead Name]
		,CE.Email [Lead Email]
	INTO #Contacts
	FROM Contact C
	INNER JOIN ContactEmails CE ON C.IdContact = CE.IdContact
		AND CE.[Primary] = 1
	LEFT JOIN @IdAgent A ON A.[Value] = C.IdAgent
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND (
			@AgentFlag = 0
			OR A.[Value] IS NOT NULL
			)
		AND Active = 1

	SELECT CE.DateCreated
		,CE.IdCampaign
		,CE.IdDripEmail
		,CE.ValidationStatus
		,C.[Lead Name]
		,C.[Lead Email]
	INTO #CampaignEmail
	FROM CampaignEmail CE
	INNER JOIN #Contacts C ON CE.IdContact = C.IdContact
		AND DateCreated >= @StartDate
		AND DateCreated < @EndDate

	SELECT b.[Lead Name]
		,b.[Lead Email]
		,b.DateCreated [Mail Created Date]
		,ISNULL(a.Subject, '') Subject
		,CASE 
			WHEN b.ValidationStatus = '-1'
				THEN 'Unsuscribed'
			WHEN b.ValidationStatus = '0'
				THEN 'Unread'
			WHEN b.ValidationStatus = '1'
				THEN 'Read'
			WHEN b.ValidationStatus = '10'
				THEN 'Click Through'
			ELSE ''
			END [Email Status]
	FROM Queue_DripEmail a WITH (NOLOCK)
	INNER JOIN #CampaignEmail b ON a.IdCampaign = b.IdCampaign
	WHERE a.IdDripEmail = b.IdDripEmail
	ORDER BY b.DateCreated
END
GO

GRANT EXEC
	ON [dbo].[usp_Report_GetEmailOpenStats]
	TO [crm]