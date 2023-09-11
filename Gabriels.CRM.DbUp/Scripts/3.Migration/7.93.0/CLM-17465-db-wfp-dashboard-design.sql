UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableTopBannerSearch', 'true') 
WHERE IdAccountGroup = 756
GO

UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewContactFollowup', 'true') 
WHERE IdAccountGroup = 756
GO

UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewWebsiteInquiries', 'true') 
WHERE IdAccountGroup = 756
GO

UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableDashboardListingWidget', 'true') 
WHERE IdAccountGroup = 756
GO

UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewEvents', 'true') 
WHERE IdAccountGroup = 756
GO

UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewLeadSummary', 'true') 
WHERE IdAccountGroup = 756
GO

UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewSalesPipeline', 'true') 
WHERE IdAccountGroup = 756
GO

UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableUiNotification', 'true') 
WHERE IdAccountGroup = 756
GO

UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'dataTablePagingType', '"simple__arrows"') 
WHERE IdAccountGroup = 756
GO

UPDATE Configuration_Website_Settings
SET ThemeName = 'wfp'
WHERE IdAccountGroup = 756
GO
