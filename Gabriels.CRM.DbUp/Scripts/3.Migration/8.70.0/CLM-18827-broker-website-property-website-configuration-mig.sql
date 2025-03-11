IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PropertyWebsites_Themes
		WHERE IdWebsite = 0
		)
BEGIN
	INSERT INTO Configuration_PropertyWebsites_Themes (
		IdWebsite
		,IdPropertyWebsiteTheme
		,ThemeName
		,PreviewThumbnail
		,PreviewURL
		,PrimaryColor
		)
	SELECT 0
		,IdPropertyWebsiteTheme
		,ThemeName
		,PreviewThumbnail
		,PreviewURL
		,PrimaryColor
	FROM Configuration_PropertyWebsites_Themes
	WHERE IdWebsite = 680
END
GO
