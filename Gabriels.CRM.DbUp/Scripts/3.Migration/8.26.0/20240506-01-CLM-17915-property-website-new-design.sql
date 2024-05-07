IF NOT EXISTS (
		SELECT TOP 1 1
		FROM PropertyWebsite_Themes
		WHERE ThemeId = 1090
		)
BEGIN
	INSERT INTO PropertyWebsite_Themes (
		ThemeId
		,Name
		,PreviewURL
		)
	SELECT 1090
		,'Modern Slide'
		,'http://modern-slide.properties.sothebysrealty.com'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PropertyWebsites_Themes
		WHERE IdPropertyWebsiteTheme = 1090
			AND IdWebsite = 180
		)
BEGIN
	INSERT INTO Configuration_PropertyWebsites_Themes (
		IdWebsite
		,IdPropertyWebsiteTheme
		,ThemeName
		,PreviewURL
		)
	SELECT 180
		,1090
		,'Modern Slide'
		,'http://modern-slide.properties.sothebysrealty.com'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PropertyWebsites_Themes
		WHERE IdPropertyWebsiteTheme = 1090
			AND IdWebsite = 524
		)
BEGIN
	INSERT INTO Configuration_PropertyWebsites_Themes (
		IdWebsite
		,IdPropertyWebsiteTheme
		,ThemeName
		,PreviewURL
		)
	SELECT 524
		,1090
		,'Modern Slide'
		,'http://modern-slide.properties.hamptonsrealestate.com'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Listing_PropertyWebsite
		WHERE IdWebsite = 524
			AND IdListing = 'sample-listing'
			AND IdTemplate = 1090
		)
BEGIN
	INSERT INTO Listing_PropertyWebsite (
		IdListing
		,ProcessStatus
		,WebsiteUrl
		,DateCreated
		,DateExpired
		,IdTemplate
		,IdWebsite
		)
	SELECT 'sample-listing'
		,1
		,'modern-slide.properties.hamptonsrealestate.com'
		,GETDATE()
		,'2099-12-30 00:00:00.000'
		,1090
		,524
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM PropertyWebsiteRequest
		WHERE IdWebsite = 524
			AND IdListing = 'sample-listing'
			AND IdTemplate = 1090
		)
BEGIN
	INSERT INTO PropertyWebsiteRequest (
		IdPropertyWebsite
		,IdListing
		,DateCreated
		,IdAppUser
		,ProcessStatus
		,CreateDomainName
		,ResetDomainName
		,IdTemplate
		,ListingAddress
		,RequestType
		,IdWebsite
		,SubscriptionId
		)
	SELECT IdPropertyWebsite
		,IdListing
		,DateCreated
		,493
		,ProcessStatus
		,0
		,0
		,IdTemplate
		,IdListing
		,1
		,IdWebsite
		,''
	FROM Listing_PropertyWebsite
	WHERE IdWebsite = 524
		AND IdListing = 'sample-listing'
		AND IdTemplate = 1090
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Listing_PropertyWebsite
		WHERE IdWebsite = 180
			AND IdListing = 'sample-listing'
			AND IdTemplate = 1090
		)
BEGIN
	INSERT INTO Listing_PropertyWebsite (
		IdListing
		,ProcessStatus
		,WebsiteUrl
		,DateCreated
		,DateExpired
		,IdTemplate
		,IdWebsite
		)
	SELECT 'sample-listing'
		,1
		,'modern-slide.properties.sothebysrealty.com'
		,GETDATE()
		,'2099-12-30 00:00:00.000'
		,1090
		,180
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM PropertyWebsiteRequest
		WHERE IdWebsite = 180
			AND IdListing = 'sample-listing'
			AND IdTemplate = 1090
		)
BEGIN
	INSERT INTO PropertyWebsiteRequest (
		IdPropertyWebsite
		,IdListing
		,DateCreated
		,IdAppUser
		,ProcessStatus
		,CreateDomainName
		,ResetDomainName
		,IdTemplate
		,ListingAddress
		,RequestType
		,IdWebsite
		,SubscriptionId
		)
	SELECT IdPropertyWebsite
		,IdListing
		,DateCreated
		,21
		,ProcessStatus
		,0
		,0
		,IdTemplate
		,IdListing
		,1
		,IdWebsite
		,''
	FROM Listing_PropertyWebsite
	WHERE IdWebsite = 180
		AND IdListing = 'sample-listing'
		AND IdTemplate = 1090
END
GO

