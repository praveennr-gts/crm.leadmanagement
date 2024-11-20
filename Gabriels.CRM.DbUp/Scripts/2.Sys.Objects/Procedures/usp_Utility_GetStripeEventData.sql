SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Utility_GetStripeEventData]
AS
BEGIN
	SELECT IdWebsite
		,count(*) AS ActiveCount
	INTO #ActiveAgentWebsiteCount
	FROM BrokerWebsite_AgentWebsiteCreatedLog
	WHERE [Status] = 1
		AND IsTeam = 0
	GROUP BY IdWebsite

	SELECT IdWebsite
		,count(*) AS InActiveCount
	INTO #InActiveAgentWebsiteCount
	FROM BrokerWebsite_AgentWebsiteCreatedLog
	WHERE [Status] = 0
		AND IsTeam = 0
		AND Convert(DATE, DateDeactivated) > Convert(DATE, GETDATE() - 30)
	GROUP BY IdWebsite

	UPDATE A
	SET A.ActiveCount = A.ActiveCount + B.InActiveCount
	FROM #ActiveAgentWebsiteCount A
	INNER JOIN #InActiveAgentWebsiteCount B ON A.IdWebsite = B.IdWebsite

	SELECT IdWebsite
		,count(*) AS ActiveCount
	INTO #ActiveTeamWebsiteCount
	FROM BrokerWebsite_AgentWebsiteCreatedLog
	WHERE [Status] = 1
		AND IsTeam = 1
	GROUP BY IdWebsite

	SELECT IdWebsite
		,count(*) AS InActiveCount
	INTO #InActiveTeamWebsiteCount
	FROM BrokerWebsite_AgentWebsiteCreatedLog
	WHERE [Status] = 0
		AND IsTeam = 1
		AND Convert(DATE, DateDeactivated) > Convert(DATE, GETDATE() - 30)
	GROUP BY IdWebsite

	UPDATE A
	SET A.ActiveCount = A.ActiveCount + B.InActiveCount
	FROM #ActiveTeamWebsiteCount A
	INNER JOIN #InActiveTeamWebsiteCount B ON A.IdWebsite = B.IdWebsite

	SELECT a.IdAppUser
		,c.IdWebsite
		,d.StripeCustomerId
		,e.StripeEventName
		,e.IdPaymentType
		,0 AS WebsiteCount
	INTO #TempRenewal
	FROM Payments_Logs a
	INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
	INNER JOIN Cache_ParentAccounts c ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	INNER JOIN appuser d ON b.IdAppUser = d.IdAppUser
	INNER JOIN Configuration_PaymentTypes e ON a.IdPaymentType = e.IdPaymentType
	WHERE a.IdPaymentType IN (
			13
			,14
			,15
			,16
			)
		AND PaymentStatus = 'paid'
		AND Convert(DATE, SubscriptionEndDate) >= Convert(DATE, GETDATE())
		AND Convert(DATE, SubscriptionEndDate) < Convert(DATE, GETDATE() + 6)

	UPDATE A
	SET A.WebsiteCount = B.ActiveCount
	FROM #TempRenewal A
	INNER JOIN #ActiveAgentWebsiteCount B ON A.IdWebsite = B.IdWebsite
	WHERE A.IdPaymentType = 15

	UPDATE A
	SET A.WebsiteCount = B.ActiveCount
	FROM #TempRenewal A
	INNER JOIN #ActiveTeamWebsiteCount B ON A.IdWebsite = B.IdWebsite
	WHERE A.IdPaymentType = 16

	INSERT INTO StripeEvents_Logs (
		IdAppUser
		,IdPaymentType
		,DateCreated
		,ProcessStatus
		)
	SELECT a.IdAppUser
		,a.IdPaymentType
		,GETDATE()
		,0
	FROM #TempRenewal a
	LEFT JOIN StripeEvents_Logs b ON a.IdAppUser = b.IdAppUser
		AND a.IdPaymentType = b.IdPaymentType
	WHERE b.IdAppUser IS NULL

	SELECT a.IdAppUser
		,a.IdWebsite
		,a.StripeCustomerId
		,a.StripeEventName
		,a.IdPaymentType
		,a.WebsiteCount
	FROM #TempRenewal a
	INNER JOIN StripeEvents_Logs b ON a.IdAppUser = b.IdAppUser
		AND b.IdPaymentType = a.IdPaymentType
	WHERE b.ProcessStatus <> 1
		AND b.RetryCount < 3
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetStripeEventData
	TO [crm]