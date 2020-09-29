SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_CreatePropertyWebsite_ComingSoon_Request') IS NOT NULL
	DROP PROCEDURE usp_Listing_CreatePropertyWebsite_ComingSoon_Request
GO

CREATE PROCEDURE usp_Listing_CreatePropertyWebsite_ComingSoon_Request @IdPocketListing INT
	,@IdAppUserContext INT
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
	,@Timezone INT
AS
BEGIN
	DECLARE @ExistingIdComingSoonPropertyWebsite INT = NULL
		,@ExistingDomainName VARCHAR(200)
		,@NewIdComingSoonPropertyWebsite INT = NULL
		,@IdAccount INT
		,@IdAccountGroup INT
		,@EmailTemplateType INT
		,@Template VARCHAR(MAX)
		,@IdAppUser INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @EmailTemplateType = IdEmailTemplateType
	FROM EmailTemplateType
	WHERE Name = 'Coming Soon Property Website Template'

	IF @IdAccountGroup NOT IN (
			10
			,170
			)
		SELECT @Template = Body
		FROM EmailTemplate
		WHERE IdEmailTemplateType = @EmailTemplateType
			AND IdAccountGroup = @IdAccountGroup
			AND Active = 'Y'
	ELSE
		SELECT @Template = Body
		FROM EmailTemplate
		WHERE IdEmailTemplateType = @EmailTemplateType
			AND IdAccountGroup = @IdAccountGroup
			AND IdAccount = dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount)
			AND Active = 'Y'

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
				,ProcessStatus
				)
			SELECT @IdPocketListing
				,@DomainName
				,Getdate()
				,Dateadd(yy, 1, getdate())
				,1
				,0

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
			,Template
			,Timezone
			,ProcessStatus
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
			,@Template
			,@Timezone
			,0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_CreatePropertyWebsite_ComingSoon_Request
	TO [crm]