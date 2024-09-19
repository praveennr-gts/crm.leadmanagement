SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AgentWebsite_GetSSLCertificateRequests]
AS
BEGIN
	INSERT INTO AgentWebsite_SSL_Certificate_Request (
		IdRequest
		,IdAppUser
		,DomainName
		,SubscriptionId
		,DateCreated
		)
	SELECT DISTINCT A.IdRequest
		,A.IdAppUser
		,A.DomainName AS DomainName
		,A.SubscriptionId
		,GETDATE()
	FROM AgentWebsite_Domain_Request A WITH (NOLOCK)
	INNER JOIN Payments_Logs B WITH (NOLOCK) ON A.IdAppUser = B.IdAppUser
		AND A.SubscriptionId = B.SubscriptionId
	INNER JOIN Configuration_PaymentTypes C WITH (NOLOCK) ON B.IdPaymentType = C.IdPaymentType
	LEFT JOIN AgentWebsite_SSL_Certificate_Request D WITH (NOLOCK) ON D.IdAppUser = A.IdAppUser
		AND D.SubscriptionId = A.SubscriptionId
		AND D.DomainName = A.DomainName
	WHERE C.PaymentType = 'AgentWebsiteSSLCertificate'
		AND B.PaymentStatus = 'paid'
		AND ISNULL(A.DomainName, '') <> ''
		AND D.DomainName IS NULL

	SELECT Id
		,DomainName
		,ProcessStatus
		,RetryStatus
	FROM AgentWebsite_SSL_Certificate_Request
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
	ON [dbo].usp_CRM_AgentWebsite_GetSSLCertificateRequests
	TO [crm]