SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsite_MarketingEmail_Notification]
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @BCCAddress VARCHAR(4000) = 'praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net'
		,@IdSMTP INT = 106

	CREATE TABLE #Queue_Email (
		Id INT
		,ProcessStatus INT
		,ToAddress VARCHAR(4000)
		,Subject VARCHAR(200)
		,Body VARCHAR(MAX)
		)

	INSERT INTO #Queue_Email (
		Id
		,ProcessStatus
		,ToAddress
		,Subject
		,Body
		)
	SELECT A.Id
		,A.ProcessStatus
		,B.Email
		,'Velocity Agent Tools'
		,REPLACE(E.Body, '{{{CreateAgentWebsiteLoginToken}}}', F.LoginLink)
	FROM TrackAgentWebsiteMarketingEmail A WITH (NOLOCK)
	INNER JOIN ContactEmails B WITH (NOLOCK) ON A.IdContact = B.IdContact
		AND B.[Primary] = 1
	INNER JOIN vw_AppUser_AppUserContexts C WITH (NOLOCK) ON B.Email = C.Email
		AND DefaultContext = 1
		AND IdAccountGroup = 10
	INNER JOIN AppUser_TemporaryLoginTokenDetails F WITH (NOLOCK) ON B.Email = F.LoginEmail
		AND C.IdAppUser = F.IdAppUser
	LEFT JOIN Payments_Logs D WITH (NOLOCK) ON C.IdAppUser = D.IdAppUser
		AND PaymentStatus = 'paid'
		AND D.IdPaymentType IN (
			2
			,9
			)
	LEFT JOIN EmailTemplate E WITH (NOLOCK) ON E.IdEmailTemplate = 83222
		AND E.Active = 'Y'
	WHERE D.IdAppUser IS NULL
		AND A.ProcessStatus = 0
		AND F.LoggedInCount > 0
		AND DATEADD(day, 2, A.DateCreated) < GETDATE()
	
	UNION
	
	SELECT A.Id
		,A.ProcessStatus
		,B.Email
		,'Velocity Agent Tools'
		,REPLACE(E.Body, '{{{CreateAgentWebsiteLoginToken}}}', F.LoginLink)
	FROM TrackAgentWebsiteMarketingEmail A WITH (NOLOCK)
	INNER JOIN ContactEmails B WITH (NOLOCK) ON A.IdContact = B.IdContact
		AND B.[Primary] = 1
	INNER JOIN vw_AppUser_AppUserContexts C WITH (NOLOCK) ON B.Email = C.Email
		AND DefaultContext = 1
		AND IdAccountGroup = 10
	INNER JOIN AppUser_TemporaryLoginTokenDetails F WITH (NOLOCK) ON B.Email = F.LoginEmail
		AND C.IdAppUser = F.IdAppUser
	LEFT JOIN Payments_Logs D WITH (NOLOCK) ON C.IdAppUser = D.IdAppUser
		AND PaymentStatus = 'paid'
		AND D.IdPaymentType IN (
			2
			,9
			)
	LEFT JOIN EmailTemplate E WITH (NOLOCK) ON E.IdEmailTemplate = 83223
		AND E.Active = 'Y'
	WHERE D.IdAppUser IS NULL
		AND A.ProcessStatus = 1
		AND F.LoggedInCount > 0
		AND DATEADD(day, 3, A.DateCreated) < GETDATE()
	
	UNION
	
	SELECT A.Id
		,A.ProcessStatus
		,B.Email
		,'Velocity Agent Tools'
		,REPLACE(E.Body, '{{{CreateAgentWebsiteLoginToken}}}', F.LoginLink)
	FROM TrackAgentWebsiteMarketingEmail A WITH (NOLOCK)
	INNER JOIN ContactEmails B WITH (NOLOCK) ON A.IdContact = B.IdContact
		AND B.[Primary] = 1
	INNER JOIN vw_AppUser_AppUserContexts C WITH (NOLOCK) ON B.Email = C.Email
		AND DefaultContext = 1
		AND IdAccountGroup = 10
	INNER JOIN AppUser_TemporaryLoginTokenDetails F WITH (NOLOCK) ON B.Email = F.LoginEmail
		AND C.IdAppUser = F.IdAppUser
	LEFT JOIN Payments_Logs D WITH (NOLOCK) ON C.IdAppUser = D.IdAppUser
		AND PaymentStatus = 'paid'
		AND D.IdPaymentType IN (
			2
			,9
			)
	LEFT JOIN EmailTemplate E WITH (NOLOCK) ON E.IdEmailTemplate = 83224
		AND E.Active = 'Y'
	WHERE D.IdAppUser IS NULL
		AND A.ProcessStatus = 2
		AND F.LoggedInCount > 0
		AND DATEADD(day, 30, A.DateCreated) < GETDATE()

	IF EXISTS (
			SELECT TOP 1 1
			FROM #Queue_Email
			)
	BEGIN
		INSERT INTO Queue_Email (
			FromAddress
			,ReplyToAddress
			,ToAddress
			,CCAddress
			,BCCAddress
			,[Subject]
			,Body
			,Headers
			,Attachments
			,DateCreated
			,IdSMTPConfig
			)
		SELECT 'Sotheby''s International Realty <concierge@gabrielstechnology.com>'
			,''
			,ToAddress
			,''
			,@BCCAddress
			,Subject
			,Body
			,''
			,''
			,GETDATE()
			,@IdSMTP
		FROM #Queue_Email
	END

	UPDATE A
	SET A.ProcessStatus = 1
	FROM TrackAgentWebsiteMarketingEmail A WITH (NOLOCK)
	INNER JOIN #Queue_Email B WITH (NOLOCK) ON A.id = B.Id
	WHERE B.ProcessStatus = 0

	UPDATE A
	SET A.ProcessStatus = 2
	FROM TrackAgentWebsiteMarketingEmail A WITH (NOLOCK)
	INNER JOIN #Queue_Email B WITH (NOLOCK) ON A.id = B.Id
	WHERE B.ProcessStatus = 1

	UPDATE A
	SET A.ProcessStatus = 3
	FROM TrackAgentWebsiteMarketingEmail A WITH (NOLOCK)
	INNER JOIN #Queue_Email B WITH (NOLOCK) ON A.id = B.Id
	WHERE B.ProcessStatus = 2
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsite_MarketingEmail_Notification
	TO [crm]