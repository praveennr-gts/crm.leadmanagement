SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('facade.[vw_ListingAlerts]') IS NOT NULL
	DROP VIEW [facade].[vw_ListingAlerts]
GO

CREATE VIEW [facade].[vw_ListingAlerts]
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
 FROM dbo.ListingAlerts;
GO

