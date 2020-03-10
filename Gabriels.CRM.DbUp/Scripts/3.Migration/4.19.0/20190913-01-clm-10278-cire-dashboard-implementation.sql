DELETE
FROM CustomWidget_Configuration
WHERE IdCustomWidgetTemplate = 3000
GO

INSERT INTO CustomWidget_Configuration (
	IdCustomWidgetTemplate
	,IdAccount
	,IdAccountGroup
	,Name
	,DefaultConfiguration
	,WidgetConfiguration
	)
SELECT 3000
	,170
	,170
	,'CIRE Dashboard Widget'
	,'{"sections":[{"type":"banner","section":"First Banner","position":"left","links":[{"imageUrl":"","url":""}]},{"type":"banner","section":"Second Banner","position":"right","links":[{"imageUrl":"","url":""}]}]}'
	,'{ "sections": [ { "type": "banner", "section": "First Banner", "position": "left", "links": [ { "imageUrl": "https://s3.amazonaws.com/xcelerate.media/%5B794f1dae-9fa7-41a7-9652-6c5f3d4ef5a7%5D1-Dashboard-image-Sept-2019.jpg", "url": "https://www.christiesrealestate.net/resources/v_4_16_0_7/siteresources/my%20folder/cirecrm/2019-quick-start-guide.pdf" } ] }, { "type": "banner", "section": "Second Banner", "position": "right", "links": [ { "imageUrl": "https://s3.amazonaws.com/xcelerate.media/%5B68f78c04-b8ed-4c57-ba92-8dbde39a75de%5D2-Dashboard-image-Sept-2019.jpg", "url": "https://www.eventbrite.com/e/2019-luxury-specialist-conference-registration-62363607228" } ] } ] }'
GO

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions P ON P.[Key] = 'view-widgets'
LEFT JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 170
	AND R.RoleName = 'Master Admin'
	AND RP.IdRole IS NULL
GO
