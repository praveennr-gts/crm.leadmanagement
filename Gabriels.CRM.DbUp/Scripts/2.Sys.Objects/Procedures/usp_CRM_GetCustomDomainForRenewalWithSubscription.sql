SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetCustomDomainForRenewalWithSubscription]
AS
BEGIN
	INSERT INTO PropertyWebsiteRenewalDomain (
		DomainName
		,DateExpired
		,IdAppuser
		)
	SELECT a.DomainName
		,a.DateExpired
		,b.IdAppuser
	FROM [Listing_PropertyWebsite_CustomDomainDetails] a WITH (NOLOCK)
	INNER JOIN [Payments_Logs] b WITH (NOLOCK) ON a.SubscriptionId = b.SubscriptionId
	WHERE CONVERT(VARCHAR(10), a.DateExpired, 121) = CONVERT(VARCHAR(10), GETDATE() - 1, 121)
		AND b.PaymentStatus = 'paid'
		AND b.IdPaymentType = 10

	--AND CONVERT(VARCHAR(10), b.SubscriptionEndDate, 121) >= CONVERT(VARCHAR(10), GETDATE(), 121)
	INSERT INTO AgentWebsiteRenewalDomain (
		DomainName
		,DateExpired
		,IdAppuser
		)
	SELECT DISTINCT a.DomainName
		,b.SubscriptionEndDate AS DateExpired
		,b.IdAppuser
	FROM AgentWebsite_Domain_Request a WITH (NOLOCK)
	INNER JOIN Payments_Logs b WITH (NOLOCK) ON a.IdAppuser = b.IdAppuser
	WHERE IsYourDomain = 0
		AND b.IdPaymentType = 7
		AND b.PaymentStatus = 'paid'
		AND CONVERT(VARCHAR(10), b.SubscriptionEndDate, 121) = CONVERT(VARCHAR(10), GETDATE() - 1, 121)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCustomDomainForRenewalWithSubscription
	TO [crm]