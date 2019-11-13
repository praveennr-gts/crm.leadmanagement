INSERT INTO CustomWidget_Configuration (
	IdCustomWidgetTemplate
	,IdAccount
	,IdAccountGroup
	,[Name]
	,DefaultConfiguration
	,WidgetConfiguration
	)
SELECT A.*
FROM (
	SELECT 4000 IdCustomWidgetTemplate
		,537 IdAccount
		,526 IdAccountGroup
		,'DE Dashboard Widget' [Name]
		,'{"sections":[{"type":"banner","section":"Full Banner","position":"left","links":[{"imageUrl":"","url":""}]}]}' DefaultConfiguration
		,'{ "sections": [ { "type": "banner", "section": "Full Banner", "position": "left", "links": [ { "imageUrl": "https://s3.amazonaws.com/xcelerate.xcelerate-us/assets/douglaselliman/dashboard-image.png", "url": "https://elliman.sharepoint.com/sitepages/studio.aspx" } ] } ] }' WidgetConfiguration
	) A
LEFT JOIN CustomWidget_Configuration B ON A.IdAccountGroup = B.IdAccountGroup
	AND A.IdAccount = B.IdAccount
WHERE B.IdAccount IS NULL
GO
