SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_CreatePropertyWebsite_ComingSoon_Request') IS NOT NULL
	DROP PROCEDURE usp_Listing_CreatePropertyWebsite_ComingSoon_Request
GO

CREATE PROCEDURE usp_Listing_CreatePropertyWebsite_ComingSoon_Request @IdPocketListing INT
	,@IdAppUser INT
	,@ListingAddress VARCHAR(200)
	,@BackgroundImageUrl VARCHAR(500)
	,@PropertyNameHeadline VARCHAR(500)
	,@PropertySubHeadline VARCHAR(500)
	,@PropertyDescriptionMinimal VARCHAR(500)
	,@AgentEmail VARCHAR(200)
	,@AutoresponderMessage VARCHAR(MAX)
	,@IncludeInquiryEmailField BIT
	,@DateTimeToCountdown DATETIME
	,@DomainName VARCHAR(200)
AS
BEGIN
	DECLARE @ExistingIdComingSoonPropertyWebsite INT = NULL
		,@ExistingDomainName VARCHAR(200)
		,@NewIdComingSoonPropertyWebsite INT = NULL

	SELECT @ExistingIdComingSoonPropertyWebsite = IdComingSoonPropertyWebsite
		,@ExistingDomainName = ISNULL(DedicatedDomain, '')
	FROM Listing_PropertyWebsite_ComingSoon
	WHERE IdPocketListing = @IdPocketListing

	IF NOT EXISTS (
			SELECT 1
			FROM PropertyWebsiteRequest_ComingSoon
			WHERE IdPocketListing = @IdPocketListing
				AND ProcessStatus <> 1
			)
		AND NOT EXISTS (
			SELECT 1
			FROM Listing_PocketListingMatch
			WHERE IdPocketListing = @IdPocketListing
			)
	BEGIN
		IF NOT EXISTS (
				SELECT 1
				FROM Listing_PropertyWebsite_ComingSoon
				WHERE IdPocketListing = @IdPocketListing
				)
			INSERT INTO Listing_PropertyWebsite_ComingSoon (
				IdPocketListing
				,DedicatedDomain
				,DateCreated
				,DateExpired
				,IncludeBilling
				)
			SELECT @IdPocketListing
				,@DomainName
				,Getdate()
				,Dateadd(yy, 1, getdate())
				,1

		SET @NewIdComingSoonPropertyWebsite = SCOPE_IDENTITY()

		INSERT INTO PropertyWebsiteRequest_ComingSoon (
			IdComingSoonPropertyWebsite
			,IdPocketListing
			,DateCreated
			,IdAppUser
			,ListingAddress
			,BackgroundImageUrl
			,PropertyNameHeadline
			,PropertySubHeadline
			,PropertyDescriptionMinimal
			,AgentEmail
			,AutoresponderMessage
			,IncludeInquiryEmailField
			,DateTimeToCountdown
			,CreateDomainName
			,ResetDomainName
			,Recreate
			,DomainName
			,IdTemplate
			)
		SELECT ISNULL(@ExistingIdComingSoonPropertyWebsite, @NewIdComingSoonPropertyWebsite)
			,@IdPocketListing
			,Getdate()
			,@IdAppUser
			,@ListingAddress
			,@BackgroundImageUrl
			,@PropertyNameHeadline
			,@PropertySubHeadline
			,@PropertyDescriptionMinimal
			,@AgentEmail
			,@AutoresponderMessage
			,@IncludeInquiryEmailField
			,@DateTimeToCountdown
			,CASE 
				WHEN ISNULL(@DomainName, '') <> ''
					THEN 1
				ELSE 0
				END
			,CASE 
				WHEN ISNULL(@DomainName, '') = ''
					AND ISNULL(@ExistingDomainName, '') <> ''
					THEN 1
				ELSE 0
				END
			,CASE 
				WHEN ISNULL(@ExistingIdComingSoonPropertyWebsite, '') <> ''
					THEN 1
				ELSE 0
				END
			,ISNULL(@DomainName, @ExistingDomainName)
			,1
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_CreatePropertyWebsite_ComingSoon_Request
	TO [crm]