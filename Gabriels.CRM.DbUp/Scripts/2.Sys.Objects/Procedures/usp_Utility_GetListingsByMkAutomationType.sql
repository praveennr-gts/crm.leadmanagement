SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetListingsByMkAutomationType') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetListingsByMkAutomationType
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetListingsByMkAutomationType]
	@MkAutomationType INT
AS
BEGIN
	SELECT a.IdMkListingAutomation
		,a.IdListing
		,a.ListingAddressDisplay
		,a.IdWebsite
		,b.WebsiteUrl AS AffinityWebsiteUrl
		,CASE WHEN DB_NAME() = 'CRM_DEV' THEN 'crm-dev.gabriels.net' ELSE e.WebsiteUrl END AS VelocityWebsiteUrl
		,c.IdAppUser
	FROM MkListingAutomation a
	INNER JOIN vw_CMS_WebsiteURLsPerId b ON a.IdWebsite = b.IdWebsite
		AND b.IsDefault = 1
	INNER JOIN MkAutomation_Settings c ON a.IdWebsite = c.IdWebsite
	INNER JOIN dbo.vw_AppUser_AppUserContexts d ON c.IdAppUser = d.IdAppUser AND d.DefaultContext = 1
	INNER JOIN Configuration_AccountGroupCRMUrlAssociation e ON d.IdAccountGroup = e.IdAccountGroup
		AND (
			e.IdAccount = dbo.udf_CRM_GetPrimaryAccount(d.IdAccountGroup, d.IdAccount)
			OR e.IdAccount = 0
			)
	WHERE a.ProcessStatus = 0
		AND a.IdAutomationType = @MkAutomationType
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetListingsByMkAutomationType
	TO [crm]