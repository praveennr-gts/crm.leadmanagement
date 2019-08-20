IF OBJECT_ID('usp_Schedule_ProcessListingSearch') IS NOT NULL
	DROP PROCEDURE usp_Schedule_ProcessListingSearch
GO

IF OBJECT_ID('usp_Stats_GetAgentKeyLeads') IS NOT NULL
	DROP PROCEDURE usp_Stats_GetAgentKeyLeads
GO

IF OBJECT_ID('usp_Utility_MergeLead') IS NOT NULL
	DROP PROCEDURE usp_Utility_MergeLead
GO

IF OBJECT_ID('vw_Export_Campaign') IS NOT NULL
	DROP VIEW vw_Export_Campaign
GO

IF OBJECT_ID('tagview') IS NOT NULL
	DROP VIEW tagview
GO

IF OBJECT_ID('usp_CRM_ResendCampaign_MassEmail_UnreadStatus') IS NOT NULL
	DROP PROCEDURE usp_CRM_ResendCampaign_MassEmail_UnreadStatus
GO

IF OBJECT_ID('usp_CRM_ResendMissedUnreadEmail') IS NOT NULL
	DROP PROCEDURE usp_CRM_ResendMissedUnreadEmail
GO

IF OBJECT_ID('usp_CRM_UpdateTimeZone_Virtual') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateTimeZone_Virtual
GO

IF OBJECT_ID('usp_CRM_UpdateTimeZoneByIdAccountGroup') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateTimeZoneByIdAccountGroup
GO

IF OBJECT_ID('usp_GTS_ConvertToCustomer') IS NOT NULL
	DROP PROCEDURE usp_GTS_ConvertToCustomer
GO

IF OBJECT_ID('usp_Report_GetCustomerSiteLaunches') IS NOT NULL
	DROP PROCEDURE usp_Report_GetCustomerSiteLaunches
GO

IF OBJECT_ID('usp_Report_GetDailyActiveListingAlert') IS NOT NULL
	DROP PROCEDURE usp_Report_GetDailyActiveListingAlert
GO

IF OBJECT_ID('usp_Report_GetListingInquiryImpressions_V2') IS NOT NULL
	DROP PROCEDURE usp_Report_GetListingInquiryImpressions_V2
GO

IF OBJECT_ID('usp_Report_GetSharedContactgroupUsage_EastBay') IS NOT NULL
	DROP PROCEDURE usp_Report_GetSharedContactgroupUsage_EastBay
GO

IF OBJECT_ID('usp_Report_GetSharedContactgroupUsage_NorthBay') IS NOT NULL
	DROP PROCEDURE usp_Report_GetSharedContactgroupUsage_NorthBay
GO

IF OBJECT_ID('usp_Report_GetSharedContactgroupUsage_SiliconValley') IS NOT NULL
	DROP PROCEDURE usp_Report_GetSharedContactgroupUsage_SiliconValley
GO

IF OBJECT_ID('usp_Report_GetUnlimitedSirFormSubmissionReport') IS NOT NULL
	DROP PROCEDURE usp_Report_GetUnlimitedSirFormSubmissionReport
GO

IF OBJECT_ID('usp_Report_GetWebSource_Up') IS NOT NULL
	DROP PROCEDURE usp_Report_GetWebSource_Up
GO

IF OBJECT_ID('usp_Schedule_UpdateActiveCustomerAgentCount') IS NOT NULL
	DROP PROCEDURE usp_Schedule_UpdateActiveCustomerAgentCount
GO

IF OBJECT_ID('usp_Utility_GetContactsByIdDripEmailLatest') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetContactsByIdDripEmailLatest
GO





