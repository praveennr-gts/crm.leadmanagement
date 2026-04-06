SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsite_GetPlanByIdAgent] @IdAgent VARCHAR(100)
AS
BEGIN
	DECLARE @SubscriptionPlanType INT = 0
		,@AddSSLCertificate BIT = 0
		,@SubscriptionExpirationDate DATETIME

	SELECT b.PaymentType AS SubscriptionName
		,a.SubscriptionEndDate
	INTO #UserSubscriptions
	FROM Payments_Logs a
	INNER JOIN Configuration_PaymentTypes b ON a.IdPaymentType = b.IdPaymentType
	WHERE IdAgent = @IdAgent
		AND PaymentStatus = 'paid'
			
	IF EXISTS (
			SELECT TOP 1 1
			FROM #UserSubscriptions
			WHERE SubscriptionName = 'MonthlyBrokerAgentWebsite'
			)
		SELECT @SubscriptionPlanType = 1
			,@SubscriptionExpirationDate = SubscriptionEndDate
		FROM #UserSubscriptions
		WHERE SubscriptionName = 'MonthlyBrokerAgentWebsite'
	ELSE
		SELECT @SubscriptionPlanType = 2
			,@SubscriptionExpirationDate = SubscriptionEndDate
		FROM #UserSubscriptions
		WHERE SubscriptionName = 'AnnualBrokerAgentWebsite'

	IF EXISTS (
			SELECT TOP 1 1
			FROM #UserSubscriptions
			WHERE SubscriptionName = 'BrokerAgentWebsiteSSLCertificate'
			)
		SET @AddSSLCertificate = 1

	SELECT @SubscriptionPlanType AS SubscriptionPlanType
		,@AddSSLCertificate AS AddSSLCertificate
		,@SubscriptionExpirationDate AS SubscriptionExpirationDate
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AgentWebsite_GetPlanByIdAgent
	TO [crm]