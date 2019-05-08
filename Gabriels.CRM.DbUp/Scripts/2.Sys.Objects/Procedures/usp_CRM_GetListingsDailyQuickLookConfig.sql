SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetListingsDailyQuickLookConfig') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetListingsDailyQuickLookConfig
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetListingsDailyQuickLookConfig] @IdAppUserContext INT
	,@IdListings NVarCharTVP READONLY
AS
BEGIN
	DECLARE @IncludeMyListingInDailyQuickLook BIT

	SELECT @IncludeMyListingInDailyQuickLook = b.IncludeMyListingInDailyQuickLook
	FROM AppUser_Contexts a
	INNER JOIN AppUser b ON a.IdAppUser = b.IdAppUser
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT a.Value AS IdListing
		,CASE 
			WHEN ISNULL(b.IsRemoved, 0) = 0
				AND @IncludeMyListingInDailyQuickLook = 1
				THEN 1
			WHEN b.IsRemoved = 0
				THEN 1
			ELSE 0
			END AS DailyQuickLookIsEnabled
	FROM @IdListings a
	LEFT JOIN DailyQuickLook_Listings b ON a.Value = b.IdListing
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingsDailyQuickLookConfig
	TO [crm]