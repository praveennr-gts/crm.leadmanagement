IF OBJECT_ID(N'Configuration_TemplateFooter', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_TemplateFooter (
		IdWebsite INT
		,AccountHierarchy NVARCHAR(400)
		,TemplateFooterHtml VARCHAR(MAX)
		)
END
GO