SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Listing_GetPropertyWebsite] @IdListing VARCHAR(50)
AS
BEGIN
	DECLARE @RenewalStatus INT = 1

	SELECT @RenewalStatus = ProcessStatus
	FROM CustomDomain_Renewal_Request
	WHERE REPLACE(IdListing, '-offline', '') = REPLACE(@IdListing, '-offline', '')
		OR IdListing = @IdListing

	SELECT a.IdPropertyWebsite
		,a.WebsiteUrl
		,a.DedicatedDomain
		,a.Username
		,a.Password
		,a.DateCreated
		,a.IdTemplate
		,b.IdRequest
		,b.DateCreated
		,a.ProcessStatus
		,b.ResponseLog
		,a.DateExpired
		,a.RenewedDate
		,a.PrimaryColor
		,CASE 
			WHEN c.IdListing IS NOT NULL
				THEN 1
			ELSE 0
			END AS AddSSLCertificate
		,CASE 
			WHEN d.IdListing IS NOT NULL
				THEN 1
			WHEN e.IdListing IS NOT NULL
				THEN 2
			ELSE NULL
			END AS SubscriptionPlanType
		,CASE 
			WHEN d.IdListing IS NOT NULL
				THEN d.SubscriptionId
			WHEN e.IdListing IS NOT NULL
				THEN e.SubscriptionId
			ELSE NULL
			END AS SubscriptionId
		,@RenewalStatus AS RenewalStatus
	FROM dbo.Listing_PropertyWebsite a
	LEFT JOIN (
		SELECT TOP 1 *
		FROM PropertyWebsiteRequest WITH (NOLOCK)
		WHERE REPLACE(IdLIsting, '-offline', '') = REPLACE(@IdListing, '-offline', '')
		ORDER BY IdRequest DESC
		) b ON REPLACE(a.IdLIsting, '-offline', '') = REPLACE(b.IdLIsting, '-offline', '')
	LEFT JOIN (
		SELECT TOP 1 IdListing
		FROM Payments_Logs WITH (NOLOCK)
		WHERE IdPaymentType = 8
			AND PaymentStatus = 'paid'
			AND IdListing = @IdListing
		) c ON c.IdListing = @IdListing
	LEFT JOIN (
		SELECT TOP 1 SubscriptionId
			,IdListing
		FROM Payments_Logs WITH (NOLOCK)
		WHERE IdPaymentType = 5
			AND PaymentStatus = 'paid'
			AND SubscriptionEndDate > Getdate()
			AND IdListing = @IdListing
		) d ON d.IdListing = @IdListing
	LEFT JOIN (
		SELECT TOP 1 SubscriptionId
			,IdListing
		FROM Payments_Logs WITH (NOLOCK)
		WHERE IdPaymentType = 6
			AND PaymentStatus = 'paid'
			AND SubscriptionEndDate > Getdate()
			AND IdListing = @IdListing
		) e ON e.IdListing = @IdListing
	WHERE REPLACE(a.IdListing, '-offline', '') = REPLACE(@IdListing, '-offline', '')
		OR a.IdListing = @IdListing
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_GetPropertyWebsite
	TO [crm]