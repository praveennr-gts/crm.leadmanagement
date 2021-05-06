SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_GetPropertyWebsiteTheme') IS NOT NULL
	DROP PROCEDURE usp_Listing_GetPropertyWebsiteTheme
GO

CREATE  PROCEDURE [dbo].[usp_Listing_GetPropertyWebsiteTheme] @IdWebsite INT
AS
BEGIN
	/*
10 - Xcelerate Theme #A (e.g. List SIR)
20 - Xcelerate Theme #B (e.g. Warren Lewis, BHHS Results, BHHS NJ)
100 - Decker Bullock Custom
110 - Kuper SIR Custom
120 - BHHS NJ Custom
*/

	Select IdPropertyWebsiteTheme,
	CASE WHEN (ISNULL(b.ThemeName,'') = '' OR b.ThemeName IS NULL) THEN a.[Name] ELSE b.ThemeName END as ThemeName,
	a.[PreviewURL], a.[PreviewThumbnail]
	From PropertyWebsite_Themes a
	LEFT JOIN Configuration_PropertyWebsites_Themes b
	ON a.ThemeId = b.IdPropertyWebsiteTheme
	Where IdWebsite=@IdWebsite

END

GO

GRANT EXEC
	ON [dbo].usp_Listing_GetPropertyWebsiteTheme
	TO [crm]