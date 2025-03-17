SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_CancelPropertyWebsite_WithoutStripe]
	@IdListing NVARCHAR(300)
AS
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
		FROM Listing_PropertyWebsite A
		WHERE REPLACE(IdListing, '-offline', '') = REPLACE(@IdListing, '-offline', '')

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
		WHERE REPLACE(IdListing, '-offline', '') = REPLACE(@IdListing, '-offline', '')

		DELETE
		FROM Listing_PropertyWebsite
		WHERE REPLACE(IdListing, '-offline', '') = REPLACE(@IdListing, '-offline', '')

		DELETE
		FROM PropertyWebsiteRequest
		WHERE REPLACE(IdListing, '-offline', '') = REPLACE(@IdListing, '-offline', '')
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CancelPropertyWebsite_WithoutStripe
	TO [crm]