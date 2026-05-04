SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_UpdateSubscriptionEndDate] @SubscriptionId VARCHAR(100)
	,@PaymentStatus VARCHAR(100) = NULL
	,@SubscriptionEndDate DATETIME = NULL
AS
BEGIN
	DECLARE @IdPropertyWebsite INT

	SELECT @IdPropertyWebsite = IdPropertyWebsite
	FROM PropertyWebsiteRequest WITH (NOLOCK)
	WHERE SubscriptionId = @SubscriptionId

	UPDATE Payments_Logs
	SET PaymentStatus = ISNULL(@PaymentStatus, PaymentStatus)
		,DateUpdated = GETDATE()
		,SubscriptionEndDate = ISNULL(@SubscriptionEndDate, SubscriptionEndDate)
	WHERE SubscriptionId = @SubscriptionId
		AND PaymentStatus = 'paid'

	IF (
			ISNULL(@IdPropertyWebsite, '') <> ''
			OR @IdPropertyWebsite IS NOT NULL
			)
	BEGIN
		UPDATE Listing_PropertyWebsite
		SET DateExpired = @SubscriptionEndDate
		WHERE IdPropertyWebsite = @IdPropertyWebsite

		IF @PaymentStatus = 'canceled'
		BEGIN
			INSERT INTO Archive_Listing_PropertyWebsite (
				IdPropertyWebsite
				,IdListing
				,ProcessStatus
				,WebsiteUrl
				,DedicatedDomain
				,Username
				,Password
				,ResponseLog
				,DateCreated
				,DateExpired
				,IdTemplate
				,IncludeBilling
				,InitialDedicatedDomain
				,RenewedDate
				,RedirectURL
				,DateAddedInitialDedicatedDomain
				,DateDeleted
				,PrimaryColor
				,IdWebsite
				)
			SELECT A.IdPropertyWebsite
				,A.IdListing
				,A.ProcessStatus
				,A.WebsiteUrl
				,A.DedicatedDomain
				,A.Username
				,A.Password
				,A.ResponseLog
				,A.DateCreated
				,A.DateExpired
				,A.IdTemplate
				,A.IncludeBilling
				,A.InitialDedicatedDomain
				,A.RenewedDate
				,A.RedirectURL
				,A.DateAddedInitialDedicatedDomain
				,GETDATE()
				,A.PrimaryColor
				,A.IdWebsite
			FROM Listing_PropertyWebsite A
			WHERE IdPropertyWebsite = @IdPropertyWebsite

			INSERT INTO Archive_PropertyWebsiteRequest (
				IdRequest
				,IdPropertyWebsite
				,IdListing
				,DateCreated
				,IdAppUser
				,ProcessStatus
				,CreateDomainName
				,ResetDomainName
				,DomainName
				,IdTemplate
				,ResponseLog
				,ListingAddress
				,RequestType
				,StripeSessionId
				,IdWebsite
				,SubscriptionId
				,PrimaryColor
				)
			SELECT IdRequest
				,IdPropertyWebsite
				,IdListing
				,DateCreated
				,IdAppUser
				,ProcessStatus
				,CreateDomainName
				,ResetDomainName
				,DomainName
				,IdTemplate
				,ResponseLog
				,ListingAddress
				,RequestType
				,StripeSessionId
				,IdWebsite
				,SubscriptionId
				,PrimaryColor
			FROM PropertyWebsiteRequest
			WHERE IdPropertyWebsite = @IdPropertyWebsite

			DELETE
			FROM Listing_PropertyWebsite
			WHERE IdPropertyWebsite = @IdPropertyWebsite

			DELETE
			FROM PropertyWebsiteRequest
			WHERE IdPropertyWebsite = @IdPropertyWebsite
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateSubscriptionEndDate
	TO [crm]