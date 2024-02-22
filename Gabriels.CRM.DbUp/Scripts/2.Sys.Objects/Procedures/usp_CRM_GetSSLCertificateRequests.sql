SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetSSLCertificateRequests]
AS
BEGIN
	INSERT INTO SSL_Certificate_Request (
		IdPropertyWebsite
		,IdListing
		,DomainName
		,DateCreated
		)
	SELECT DISTINCT A.IdPropertyWebsite
		,A.IdListing
		,A.DedicatedDomain AS DomainName
		,GETDATE()
	FROM Listing_PropertyWebsite A WITH (NOLOCK)
	INNER JOIN Payments_Logs B WITH (NOLOCK) ON A.IdListing = B.IdListing
	INNER JOIN Configuration_PaymentTypes C WITH (NOLOCK) ON B.IdPaymentType = C.IdPaymentType
	LEFT JOIN SSL_Certificate_Request D WITH (NOLOCK) ON D.IdListing = A.IdListing
		AND D.DomainName = A.DedicatedDomain
	WHERE C.PaymentType = 'PropertyWebsiteSSLCertificate'
		AND B.PaymentStatus = 'paid'
		AND ISNULL(A.DedicatedDomain, '') <> ''
		AND D.DomainName IS NULL

	SELECT Id
		,DomainName
		,ProcessStatus
		,RetryStatus
	FROM SSL_Certificate_Request
	WHERE ProcessStatus IN (
			0
			,2
			,- 1
			)
		AND RetryStatus IN (
			0
			,1
			,2
			,3
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetSSLCertificateRequests
	TO [crm]