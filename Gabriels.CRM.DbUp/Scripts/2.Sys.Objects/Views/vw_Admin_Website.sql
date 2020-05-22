SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_Admin_Website') IS NOT NULL
	DROP VIEW [vw_Admin_Website]
GO

CREATE VIEW [dbo].[vw_Admin_Website]
AS
SELECT IdWebSite
	,WebsiteName
	,SubscribeToGLS
	,EmailAlertEnabled
	,IsGLSWebsite
	,isDefaultWebsite
	,ApplyQC
	,IsSpecialtySite
	,SpecialtyFilter_Agent
	,SpecialtyFilter_Broker
	,SpecialtyFilter_Listing
	,SpecialtyFilter_Community
	,ApplyDPQCFlag
FROM [ext].[vw_Website]
GO