SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.[vw_ListingAlert_ListingAlerts]') IS NOT NULL
	DROP VIEW [ext].[vw_ListingAlert_ListingAlerts]
GO

CREATE VIEW [ext].[vw_ListingAlert_ListingAlerts]
AS
SELECT Frequency
	,SerializedFilters
	,DateProcessed
	,DateReset
	,SerializedSearchParameters
	,Name
	,IdLead
	,Active
	,DateCreated
	,CreatedBy
	,IdCampaignType
	,IdAccountGroup
	,IdAccount
	,IdAppUser
	,IdCampaign
	,IdTemplate
	,IdAlertType
	,ScheduleType
	,IdListing
FROM [ext].[vw_ListingAlerts]
GO

