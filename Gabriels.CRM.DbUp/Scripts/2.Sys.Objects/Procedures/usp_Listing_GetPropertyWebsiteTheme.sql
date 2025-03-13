SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Listing_GetPropertyWebsiteTheme] @IdWebsite INT
AS
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_PropertyWebsites_Themes
			WHERE IdWebsite = @IdWebsite
			)
		AND @IdWebsite <> 857
	BEGIN
		SET @IdWebsite = 0
	END

	SELECT IdPropertyWebsiteTheme
		,CASE 
			WHEN (
					ISNULL(b.ThemeName, '') = ''
					OR b.ThemeName IS NULL
					)
				THEN a.[Name]
			ELSE b.ThemeName
			END AS ThemeName
		,CASE 
			WHEN (
					ISNULL(b.PreviewURL, '') = ''
					OR b.PreviewURL IS NULL
					)
				THEN a.[PreviewURL]
			ELSE b.PreviewURL
			END AS [PreviewURL]
		,CASE 
			WHEN (
					ISNULL(b.PreviewThumbnail, '') = ''
					OR b.PreviewThumbnail IS NULL
					)
				THEN a.[PreviewThumbnail]
			ELSE b.PreviewThumbnail
			END AS [PreviewThumbnail]
		,CASE 
			WHEN (
					ISNULL(b.PrimaryColor, '') = ''
					OR b.PrimaryColor IS NULL
					)
				THEN a.[PrimaryColor]
			ELSE b.PrimaryColor
			END AS [PrimaryColor]
	FROM PropertyWebsite_Themes a
	LEFT JOIN Configuration_PropertyWebsites_Themes b ON a.ThemeId = b.IdPropertyWebsiteTheme
	WHERE IdWebsite = @IdWebsite
	ORDER BY ThemeName
END
GO

GRANT EXEC
	ON [dbo].usp_Listing_GetPropertyWebsiteTheme
	TO [crm]