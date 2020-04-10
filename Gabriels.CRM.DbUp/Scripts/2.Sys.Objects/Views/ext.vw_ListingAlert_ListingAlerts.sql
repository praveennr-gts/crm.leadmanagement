SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- create ext schema if it doesn't exist
IF (SCHEMA_ID('ext') IS NULL) 
BEGIN
	-- must use exec because create schema should be the only statement in a batch
	EXEC ('CREATE SCHEMA [ext] AUTHORIZATION [dbo]')
END
GO


IF OBJECT_ID('ext.vw_ListingAlert_ListingAlerts') IS NOT NULL
	DROP VIEW [ext].[vw_ListingAlert_ListingAlerts]
GO

CREATE VIEW [ext].[vw_ListingAlert_ListingAlerts]
AS

	SELECT
		Frequency,
		SerializedFilters,
		DateProcessed,
		DateReset,
		SerializedSearchParameters,
		Name,
		IdLead,
		Active,
		DateCreated,
		CreatedBy,
		IdCampaignType,
		IdAccountGroup,
		IdAccount,
		IdAppUser,
		IdCampaign,
		IdTemplate,
		AlertType
	FROM [$ListingsAlertLinkedServer$].[CRM_ListingAlert].[dbo].[ListingAlerts]
	
GO