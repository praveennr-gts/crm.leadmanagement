SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_Admin_AccountWebsiteLink') IS NOT NULL
	DROP VIEW [vw_Admin_AccountWebsiteLink]
GO

CREATE VIEW [dbo].[vw_Admin_AccountWebsiteLink]
AS
SELECT IdWebSite
	,IdAccount
	,IdAccountGroup
	,CreatedBy
	,CreatedDate
	,LastUpdatedBy
	,LastUpdated
FROM [ext].[vw_AccountWebsiteLink]
WHERE IdWebsite < 1000
GO