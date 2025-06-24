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

	DECLARE @IdWebsites AS TABLE (
		IdWebsite INT
		,Id INT Identity(1, 1)
		)
	DECLARE @MinId INT
		,@MaxId INT
		,@IdWebsite INT

	INSERT INTO @IdWebsites (IdWebsite)
	SELECT DISTINCT B.IdWebsite
	FROM Configuration_Feature A
	INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue([Configuration], 'enablePropertyWebsiteWithoutStripe') = 'true'

	IF EXISTS (
			SELECT TOP 1 1
			FROM @IdWebsites
			)
	BEGIN
		SET @MinId = 1
		SET @MaxId = (
				SELECT MAX(Id)
				FROM @IdWebsites
				)

		WHILE (@MinId <= @MaxId)
		BEGIN
			SET @IdWebsite = (
					SELECT IdWebsite
					FROM @IdWebsites
					WHERE Id = @MinId
					)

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
			INNER JOIN Configuration_PropertyWebsite_WithoutStripeActivation B WITH (NOLOCK) ON A.IdWebsite = B.IdWebsite
			LEFT JOIN SSL_Certificate_Request C WITH (NOLOCK) ON C.IdListing = A.IdListing
				AND C.DomainName = A.DedicatedDomain
			WHERE A.IdWebsite = @IdWebsite
				AND ISNULL(A.DedicatedDomain, '') <> ''
				AND C.DomainName IS NULL
				AND A.DateCreated > B.LaunchDate
				
			SET @MinId = @MinId + 1
		END
		
	END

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
	ON [usp_CRM_GetSSLCertificateRequests]
	TO CRM