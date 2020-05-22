SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_Admin_AccountGroup') IS NOT NULL
	DROP VIEW [vw_Admin_AccountGroup]
GO

CREATE VIEW [dbo].[vw_Admin_AccountGroup]
AS
SELECT IdAccountGroup
	,[Description]
	,ParentIdAccountGroup
	,UploadsFolder
	,AdminGroupID
	,AdminGroupID_Community
	,CampaignWebsiteSelection
	,CreatedBy
	,CreatedDate
	,LastUpdatedBy
	,LastUpdated
FROM [ext].[vw_AccountGroup]
GO