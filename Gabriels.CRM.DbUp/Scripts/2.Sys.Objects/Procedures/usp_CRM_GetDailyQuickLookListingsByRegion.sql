SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDailyQuickLookListingsByRegion') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDailyQuickLookListingsByRegion
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetDailyQuickLookListingsByRegion] @IdAppUser INT
	,@Region VARCHAR(200)
AS
BEGIN
	DECLARE @IdAccount INT

	SELECT @IdAccount = IdAccount
	FROM DailyLookupAccountsConfig
	WHERE RegionName = @Region

	SELECT IdListing
	FROM CRM_Listings_Dev.dbo.DE_DailyQuickLookEmail_Data
	WHERE IdAccount = isnull(@IdAccount, 3)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDailyQuickLookListingsByRegion
	TO [crm]