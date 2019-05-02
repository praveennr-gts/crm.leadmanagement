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
	SELECT a.Value AS IdListing
		,CASE 
			WHEN b.IdListing IS NULL
				THEN 1
			ELSE 0
			END AS DailyQuickLookIsEnabled
	FROM @IdListings a
	LEFT JOIN DailyQuickLook_Listings b ON a.Value = b.IdListing
		AND b.IsRemoved = 1
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetListingsDailyQuickLookConfig
	TO [crm]