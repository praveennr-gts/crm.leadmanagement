SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_Refresh_TrialPeriod_To_FreeSubscriptionRole]
AS
BEGIN

	SELECT a.IdAppUser
		,a.IdWebsite
		,a.TrialStartDate
		,a.TrialEndDate
		,a.IsPaymentCompleted
		,b.IdRole AS FreeSubscription_IdRole
	INTO #TrialPeriodToFreeSubscription
	FROM BrokerWebsite_TrialPeriod a
	LEFT JOIN Roles b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
		AND b.RoleName = 'BW Free Subscription'
	WHERE a.TrialEndDate < GETDATE()
		AND a.IsPaymentCompleted = 0

	SELECT a.*
		,C.IdAppUserContext
		,d.IdRole AS MasterIdRole
	INTO #FinalResults
	FROM #TrialPeriodToFreeSubscription a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
	INNER JOIN AppUser_Contexts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
		AND c.IsDefault = 1
	INNER JOIN AppUser_Context_Roles e WITH (NOLOCK) ON c.IdAppUserContext = e.IdAppUserContext
	INNER JOIN Roles d WITH (NOLOCK) ON e.Idrole = d.IdRole
		AND d.RoleName = 'BW Master'

	UPDATE AppUser_Contexts
	SET [Name] = 'BW Free Subscription'
	FROM AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN #FinalResults b WITH (NOLOCK) ON a.IdAppUserContext = b.IdAppUserContext

	UPDATE AppUser_Context_Roles
	SET IdRole = b.MasterIdRole
	FROM AppUser_Context_Roles a WITH (NOLOCK)
	INNER JOIN #FinalResults b WITH (NOLOCK) ON a.IdAppUserContext = b.IdAppUserContext
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_Refresh_TrialPeriod_To_FreeSubscriptionRole
	TO [crm]