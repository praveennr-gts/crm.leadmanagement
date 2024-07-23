SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_Refresh_TrialPeriod_To_FreeSubscriptionRole]
AS
BEGIN
	DECLARE @BW_FreeSubscriptionIdRole INT

	SET @BW_FreeSubscriptionIdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'BW Free Subscription'
			AND IdWebsite = 0
			)

		SELECT DISTINCT a.IdAppUser
			,a.IdWebsite
			,a.TrialStartDate
			,a.TrialEndDate
			,a.IsPaymentCompleted
			,d.IdRole AS MasterIdRole
			,b.IdAppUserContext
		INTO #TrialPeriodToFreeSubscription
		FROM BrokerWebsite_TrialPeriod a WITH (NOLOCK)
		INNER JOIN AppUser_Contexts b WITH (NOLOCK) ON a.IdAppuser = b.IdAppuser
		INNER JOIN AppUser_Context_Roles c WITH (NOLOCK) ON b.IdAppUserContext = c.IdAppUserContext
		INNER JOIN Roles d WITH (NOLOCK) ON c.IdRole = d.IdRole
			AND d.RoleName = 'BW Master'
		WHERE a.TrialEndDate < GETDATE()
			AND a.IsPaymentCompleted = 0

	UPDATE AppUser_Contexts
	SET [Name] = 'BW Free Subscription'
	FROM AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN #TrialPeriodToFreeSubscription b WITH (NOLOCK) ON a.IdAppUserContext = b.IdAppUserContext

	UPDATE AppUser_Context_Roles
	SET IdRole = @BW_FreeSubscriptionIdRole
	FROM AppUser_Context_Roles a WITH (NOLOCK)
	INNER JOIN #TrialPeriodToFreeSubscription b WITH (NOLOCK) ON a.IdAppUserContext = b.IdAppUserContext
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_Refresh_TrialPeriod_To_FreeSubscriptionRole
	TO [crm]