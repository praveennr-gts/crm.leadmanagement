IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Listing_PropertyWebsite
		WHERE IdWebsite = 524
			AND IdListing = 'sample-listing'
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
		,'black-pearl.properties.hamptonsrealestate.com'
		,GETDATE()
		,'2099-12-30 00:00:00.000'
		,1010
		,524
	
	UNION
	
	SELECT 'sample-listing'
		,1
		,'azure-sky.properties.hamptonsrealestate.com'
		,GETDATE()
		,'2099-12-30 00:00:00.000'
		,1020
		,524
	
	UNION
	
	SELECT 'sample-listing'
		,1
		,'blue-beam.properties.hamptonsrealestate.com'
		,GETDATE()
		,'2099-12-30 00:00:00.000'
		,1030
		,524
	
	UNION
	
	SELECT 'sample-listing'
		,1
		,'night-fall.properties.hamptonsrealestate.com'
		,GETDATE()
		,'2099-12-30 00:00:00.000'
		,1060
		,524
	
	UNION
	
	SELECT 'sample-listing'
		,1
		,'clear-blue.properties.hamptonsrealestate.com'
		,GETDATE()
		,'2099-12-30 00:00:00.000'
		,1070
		,524
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM PropertyWebsiteRequest
		WHERE IdWebsite = 524
			AND IdListing = 'sample-listing'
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
		AND IdTemplate = 1010
	
	UNION
	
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
		AND IdTemplate = 1020
	
	UNION
	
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
		AND IdTemplate = 1030
	
	UNION
	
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
		AND IdTemplate = 1060
	
	UNION
	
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
		AND IdTemplate = 1070
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PropertyWebsites_Themes
		WHERE IdWebsite = 524
		)
BEGIN
	INSERT INTO Configuration_PropertyWebsites_Themes (
		IdWebsite
		,IdPropertyWebsiteTheme
		,ThemeName
		,PreviewThumbnail
		,PreviewURL
		)
	SELECT 524
		,1010
		,'Black Pearl'
		,'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/propertywebsite/themethumbnails/Saunders-BlackPearl-Preview.jpg'
		,'http://black-pearl.properties.hamptonsrealestate.com/'
	
	UNION
	
	SELECT 524
		,1020
		,'Azure Sky'
		,'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/propertywebsite/themethumbnails/Saunders-AzureSky-Preview.jpg'
		,'http://azure-sky.properties.hamptonsrealestate.com/'
	
	UNION
	
	SELECT 524
		,1030
		,'Blue Beam'
		,'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/propertywebsite/themethumbnails/Saunders-BlueBeam-Preview.jpg'
		,'http://Blue-beam.properties.hamptonsrealestate.com/'
	
	UNION
	
	SELECT 524
		,1060
		,'Night Fall'
		,'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/propertywebsite/themethumbnails/Saunders-NightFall-Preview.jpg'
		,'http://night-fall.properties.hamptonsrealestate.com/'
	
	UNION
	
	SELECT 524
		,1070
		,'Clear Blue'
		,'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/propertywebsite/themethumbnails/Saunders-ClearBlue-Preview.jpg'
		,'http://clear-blue.properties.hamptonsrealestate.com/'
END
GO



