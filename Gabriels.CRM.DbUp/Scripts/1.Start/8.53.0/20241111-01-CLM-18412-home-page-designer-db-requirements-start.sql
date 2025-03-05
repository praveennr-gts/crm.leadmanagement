IF OBJECT_ID(N'BrokerWebsite_HomePageTemplates', N'U') IS NULL
BEGIN
	CREATE TABLE BrokerWebsite_HomePageTemplates (
		TemplateId INT IDENTITY
		,IdCategory INT
		,Title VARCHAR(500)
		,PrimaryColor VARCHAR(100)
		,SecondaryColor VARCHAR(100)
		,TertiaryColor VARCHAR(100)
		,AccentColor VARCHAR(100)
		,PrimaryFont VARCHAR(200)
		,SecondaryFont VARCHAR(200)
		,UserTheme BIT
		,IsCurrentTemplate BIT
		,DateCreated DATETIME
		,DateUpdated DATETIME
		,DateActivated DATETIME
		,PreviewImage VARCHAR(500)
		,Sections VARCHAR(MAX)
		,IdWebsite INT
		,IsDeleted BIT DEFAULT(0)
		)
END
GO

IF OBJECT_ID(N'BrokerWebsite_StyleGuide', N'U') IS NULL
BEGIN
	CREATE TABLE BrokerWebsite_StyleGuide (
		IdWebsite INT
		,PrimaryColor VARCHAR(100)
		,SecondaryColor VARCHAR(100)
		,TertiaryColor VARCHAR(100)
		,AccentColor VARCHAR(100)
		,PrimaryFont VARCHAR(200)
		,SecondaryFont VARCHAR(200)
		)
END
GO

IF OBJECT_ID(N'Configuration_BrokerWebsite_HomePageTemplateCategory', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_BrokerWebsite_HomePageTemplateCategory (
		IdCategory INT IDENTITY
		,CategoryName VARCHAR(200)
		)
END
GO