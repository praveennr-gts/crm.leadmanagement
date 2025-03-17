UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enablePropertyWebsiteWithoutStripe', 'true')
WHERE IdAccountGroup = 10
	AND IdAccount = 83246
GO

INSERT INTO Configuration_PropertyWebsites_Themes (
	IdWebsite
	,IdPropertyWebsiteTheme
	,ThemeName
	,PreviewThumbnail
	,PreviewURL
	,PrimaryColor
	)
SELECT 857
	,IdPropertyWebsiteTheme
	,ThemeName
	,PreviewThumbnail
	,PreviewURL
	,PrimaryColor
FROM Configuration_PropertyWebsites_Themes
WHERE idwebsite = 680
GO

UPDATE a
SET PreviewURL = b.WebsiteURL
FROM Configuration_PropertyWebsites_Themes a
INNER JOIN Listing_PropertyWebsite b ON a.IdPropertyWebsiteTheme = b.IdTemplate
WHERE a.IdWebsite = 857
	AND b.IdListing LIKE '%sample%'
	AND b.IdWebsite = 857
GO

UPDATE Listing_PropertyWebsite
SET IdTemplate = 1010
WHERE IdWebsite = 857
	AND IdListing NOT LIKE '%sample%'
GO

UPDATE PropertyWebsiteRequest
SET IdTemplate = 1010
WHERE IdWebsite = 857
	AND IdListing NOT LIKE '%sample%'
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PropertyWebsite
		WHERE Idwebsite = 857
		)
BEGIN
	INSERT INTO Configuration_PropertyWebsite (
		IdWebsite
		,MonthsToExpiration
		)
	SELECT 857
		,12
END	


