IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'PropertyWebsiteRequest_ComingSoon'
		)
	CREATE TABLE PropertyWebsiteRequest_ComingSoon (
		IdRequest INT IDENTITY(1, 1)
		,IdComingSoonPropertyWebsite INT
		,IdPocketListing INT
		,DateCreated DATETIME
		,IdAppUser INT
		,ListingAddress VARCHAR(200)
		,BackgroundImageUrl VARCHAR(500)
		,PropertyNameHeadline VARCHAR(500)
		,PropertySubHeadline VARCHAR(500)
		,PropertyDescriptionMinimal VARCHAR(500)
		,AgentEmail VARCHAR(200)
		,AutoresponderMessage VARCHAR(MAX)
		,IncludeInquiryEmailField BIT
		,DateTimeToCountdown DATETIME
		,ProcessStatus INT
		,CreateDomainName BIT
		,ResetDomainName BIT
		,Recreate BIT
		,DomainName VARCHAR(200)
		,IdTemplate INT
		,ResponseLog VARCHAR(MAX)
		,Template VARCHAR(MAX)
		,Timezone INT
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PropertyWebsite_ComingSoon'
		)
	CREATE TABLE Listing_PropertyWebsite_ComingSoon (
		IdComingSoonPropertyWebsite INT IDENTITY(1, 1)
		,IdPropertyWebsite INT
		,IdPocketListing INT
		,IdListing VARCHAR(30)
		,WebsiteUrl VARCHAR(MAX)
		,DedicatedDomain VARCHAR(200)
		,DateCreated DATETIME
		,DateExpired DATETIME
		,RenewedDate DATETIME
		,IncludeBilling BIT
		,ProcessStatus INT
		,ResponseLog VARCHAR(MAX)
		,RedirectUrl VARCHAR(500)
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PocketListingMatch'
		)
	CREATE TABLE Listing_PocketListingMatch (
		IdListing VARCHAR(30)
		,IdPocketListing INT
		,IdAppUser INT
		,DateMatched DATETIME
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PocketListing'
			AND COLUMN_NAME = 'Address'
		)
BEGIN
	ALTER TABLE Listing_PocketListing ADD Address VARCHAR(200)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PocketListing'
			AND COLUMN_NAME = 'City'
		)
BEGIN
	ALTER TABLE Listing_PocketListing ADD City VARCHAR(50)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PocketListing'
			AND COLUMN_NAME = 'State'
		)
BEGIN
	ALTER TABLE Listing_PocketListing ADD STATE VARCHAR(50)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PocketListing'
			AND COLUMN_NAME = 'Country'
		)
BEGIN
	ALTER TABLE Listing_PocketListing ADD Country VARCHAR(50)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PocketListing'
			AND COLUMN_NAME = 'Channel'
		)
BEGIN
	ALTER TABLE Listing_PocketListing ADD Channel VARCHAR(20)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PocketListing'
			AND COLUMN_NAME = 'Title'
		)
BEGIN
	ALTER TABLE Listing_PocketListing ADD Title VARCHAR(200)
END

GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'PropertyWebsiteComingSoonServiceURL'
		)
BEGIN
	ALTER TABLE Configuration_Website_Settings ADD PropertyWebsiteComingSoonServiceURL VARCHAR(500)
END
