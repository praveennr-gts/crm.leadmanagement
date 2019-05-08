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
		,@IdAgent VARCHAR(50)

	SELECT @IdAgent = CASE WHEN RecordType = 2 THEN IdRecord ELSE '' END
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	SELECT @IdAccount = IdAccount
	FROM DailyLookupAccountsConfig
	WHERE RegionName = @Region

	SELECT IdListing
	FROM [$ListingsDatabase$].dbo.DE_DailyQuickLookEmail_Data
	WHERE IdAccount = isnull(@IdAccount, 3)
		AND AllAgent LIKE '%' + @IdAgent + '%'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDailyQuickLookListingsByRegion
	TO [crm]