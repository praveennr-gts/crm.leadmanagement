SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetAllActiveSubscriptions] @IdAppuser INT
AS
BEGIN
	SELECT DISTINCT CASE 
			WHEN (b.PaymentType LIKE '%PropertyWebsite%')
				THEN 'Property Website'
			WHEN (b.PaymentType LIKE '%AgentWebsite%')
				THEN 'Agent Website'
			END AS [ProductType]
		,CASE 
			WHEN (b.PaymentType LIKE '%Monthly%')
				THEN 'Monthly'
			WHEN (b.PaymentType LIKE '%Annual%')
				THEN 'Annual'
			END AS [Plan]
		,CASE 
			WHEN (
					a.IdPaymentType IN (
						2
						,9
						,15
						,16
						)
					)
				THEN e.AgentWebsiteUrl
			WHEN (
					a.IdPaymentType IN (
						5
						,6
						)
					)
				THEN ISNULL(d.DedicatedDomain, d.WebsiteUrl)
			ELSE ''
			END AS Url
		,a.SubscriptionEndDate
		,a.SubscriptionId
		,a.IdListing
		,a.IdAgent
	FROM Payments_Logs a WITH (NOLOCK)
	INNER JOIN Configuration_PaymentTypes b WITH (NOLOCK) ON a.IdPaymentType = b.IdPaymentType
	LEFT JOIN Listing_PropertyWebsite d WITH (NOLOCK) ON REPLACE(a.IdListing, '-offline', '') = REPLACE(d.IdListing, '-offline', '')
	LEFT JOIN Appuser e WITH (NOLOCK) ON a.IdAppUser = e.IdAppUser
	WHERE a.IdAppUser = @IdAppuser
		AND a.IdPaymentType IN (
			2
			,5
			,6
			,9
			,15
			,16
			)
		AND a.PaymentStatus = 'paid'
		AND CONVERT(VARCHAR(10), a.SubscriptionEndDate, 121) >= CONVERT(VARCHAR(10), GETDATE(), 121)
		ORDER BY SubscriptionEndDate
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAllActiveSubscriptions
	TO [crm]
