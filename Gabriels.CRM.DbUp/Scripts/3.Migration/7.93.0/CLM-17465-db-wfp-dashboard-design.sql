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

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = 756
		)
BEGIN
	INSERT INTO Configuration_FollowUpLead (
		IdWebsite
		,Rules
		,DailyRunTime
		,WeeklyRunTime
		,MonthlyRunTime
		,Configuration
		,AccountHierarchy
		,AssignmentType
		)
	SELECT 756
		,'{"new-10": 1,"hot-30": 14, "warm-40": 30, "cold-50": 180}'
		,DailyRunTime
		,WeeklyRunTime
		,MonthlyRunTime
		,Configuration
		,AccountHierarchy
		,AssignmentType
	FROM Configuration_FollowUpLead
	WHERE IdWebsite = 0
END
GO


