SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_GetPropertyWebsite_CustomDomainRenewal]
AS
BEGIN
	SELECT DISTINCT a.DomainName
		,a.DateExpired
	INTO #RenewalDomain
	FROM [Listing_PropertyWebsite_CustomDomainDetails] a WITH (NOLOCK)
	INNER JOIN [Payments_Logs] b WITH (NOLOCK) ON a.SubscriptionId = b.SubscriptionId
	WHERE CONVERT(VARCHAR(10), a.DateExpired, 121) = CONVERT(VARCHAR(10), GETDATE() - 1, 121)
		AND b.PaymentStatus = 'paid'
		AND b.IdPaymentType = 10
		AND CONVERT(VARCHAR(10), b.SubscriptionEndDate, 121) >= CONVERT(VARCHAR(10), GETDATE(), 121)

	UPDATE [Listing_PropertyWebsite_CustomDomainRenewal]
	SET RetryStatus = RetryStatus + 1
	FROM [Listing_PropertyWebsite_CustomDomainRenewal] a
	INNER JOIN [Listing_PropertyWebsite_CustomDomainDetails] b ON a.DomainName = b.DomainName
	WHERE a.ProcessStatus = 0
		AND CONVERT(VARCHAR(10), a.DomainExpiredDate, 121) = CONVERT(VARCHAR(10), b.DateExpired, 121)
		AND a.RetryStatus < 3

	INSERT INTO [Listing_PropertyWebsite_CustomDomainRenewal] (
		DomainName
		,DomainExpiredDate
		,DateCreated
		,ProcessStatus
		,RetryStatus
		)
	SELECT a.DomainName
		,a.DateExpired
		,GETDATE()
		,0
		,0
	FROM #RenewalDomain a
	LEFT JOIN [Listing_PropertyWebsite_CustomDomainRenewal] b ON a.DomainName = b.DomainName
	WHERE b.DomainName IS NULL

	SELECT DISTINCT DomainName
	FROM [Listing_PropertyWebsite_CustomDomainRenewal]
	WHERE ProcessStatus = 0
		AND RetryStatus < 3
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetPropertyWebsite_CustomDomainRenewal
	TO [crm]