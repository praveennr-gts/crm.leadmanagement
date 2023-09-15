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

UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableAgentWebsiteManagement', 'true') 
WHERE IdAccountGroup = 756
GO

UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enablePropertyWebsitePayment', 'true') 
WHERE IdAccountGroup = 756
GO

UPDATE Configuration_Website_Settings
SET ThemeName = 'wfp'
	,LogoUrl = 'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/logos/bright/wfp-new-logo.svg'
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

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'website-design-studio'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 756
	AND RP.IdRole IS NULL
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] IN (
		'agent-products'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 756
	AND RP.IdRole IS NULL
GO

UPDATE CustomWidget_Configuration SET WidgetConfiguration='{ "sections": [ { "type": "banner", "section": "Full Banner", "position": "left", "links": [  { "imageUrl": "https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/Homes.NYC/dashboard-banner.jpeg", "url": "" }] } ] }'
WHERE IdAccountGroup = 756
GO

