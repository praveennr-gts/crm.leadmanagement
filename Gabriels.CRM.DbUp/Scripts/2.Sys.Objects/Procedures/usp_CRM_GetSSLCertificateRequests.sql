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
	SELECT A.IdPropertyWebsite
		,A.IdListing
		,ISNULL(A.DedicatedDomain, A.WebsiteUrl) AS DomainName
		,GETDATE()
	FROM Listing_PropertyWebsite A WITH (NOLOCK)
	INNER JOIN Payments_Logs B WITH (NOLOCK) ON A.IdListing = B.IdListing
	INNER JOIN Configuration_PaymentTypes C WITH (NOLOCK) ON B.IdPaymentType = C.IdPaymentType
	LEFT JOIN SSL_Certificate_Request D WITH (NOLOCK) ON D.IdListing = A.IdListing
		AND D.DomainName = ISNULL(A.DedicatedDomain, A.WebsiteUrl)
	WHERE C.PaymentType = 'SSLCertificate'
		AND B.PaymentStatus = 'paid'
		AND (
			ISNULL(A.DedicatedDomain, '') <> ''
			OR ISNULL(A.WebsiteUrl, '') <> ''
			)
		AND D.DomainName IS NULL

	SELECT Id
		,DomainName
		,StepNo
	FROM SSL_Certificate_Request
	WHERE ProcessStatus = 0 AND IsCompleted = 0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetSSLCertificateRequests
	TO [crm]