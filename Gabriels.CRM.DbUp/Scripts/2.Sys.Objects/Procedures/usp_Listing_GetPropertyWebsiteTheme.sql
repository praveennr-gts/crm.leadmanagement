
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Listing_GetPropertyWebsiteTheme') IS NOT NULL
	DROP PROCEDURE usp_Listing_GetPropertyWebsiteTheme
GO

CREATE PROCEDURE [dbo].[usp_Listing_GetPropertyWebsiteTheme] @IdWebsite INT
AS
BEGIN
	/*
10 - Xcelerate Theme #A (e.g. List SIR)
20 - Xcelerate Theme #B (e.g. Warren Lewis, BHHS Results, BHHS NJ)
100 - Decker Bullock Custom
110 - Kuper SIR Custom
120 - BHHS NJ Custom
*/

	Select IdPropertyWebsiteTheme,ThemeName
	From Configuration_PropertyWebsites_Themes
	Where IdWebsite=@IdWebsite

END

GO

GRANT EXEC
	ON [dbo].usp_Listing_GetPropertyWebsiteTheme
	TO [crm]