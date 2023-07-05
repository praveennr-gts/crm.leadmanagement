SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.[vw_ListingAlerts]') IS NOT NULL
	DROP VIEW [ext].[vw_ListingAlerts]
GO

CREATE VIEW [ext].[vw_ListingAlerts]
AS    
    
 SELECT    
	Frequency,
	SerializedFilters,
	DateProcessed,
	DateReset,
	SerializedSearchParameters,
	Name,
	Idlead,
	active,
	DateCreated,
	CreatedBy,
	IdCampaignType,
	IdAccountGroup,
	IdAppUser,
	IdCampaign,
	IdAccount,	
	IdAlertType,
	IdTemplate,
	ScheduleType,
	IsDeleted,
	IdListing
 FROM [CRM_ListingAlert].[facade].[vw_ListingAlerts];
GO