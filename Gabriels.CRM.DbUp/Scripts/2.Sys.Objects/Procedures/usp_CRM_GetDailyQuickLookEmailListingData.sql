SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetDailyQuickLookEmailListingData') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetDailyQuickLookEmailListingData
GO

CREATE PROCEDURE usp_CRM_GetDailyQuickLookEmailListingData @IdAccountGroup INT = NULL
	,@IdAccount INT = NULL
AS
BEGIN
	SELECT DateImported
		,IdWebsite
		,RegionName AS AreaName
		,AgentName
		,AgentPhoto
		,AgentUrl
		,AddressDisplay
		,ListingType
		,'$'+CONVERT(varchar, CAST(Price AS money), 1) as Price
		,ListingUrl
	FROM [$ListingsDatabase$].dbo.DE_DailyQuickLookEmail_FinalData
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDailyQuickLookEmailListingData
	TO [crm]