IF EXISTS(Select 1 FROM Sys.tables Where Name='PropertyWebsites_Themes')
Drop Table PropertyWebsites_Themes

GO

IF NOT EXISTS(Select 1 FROM Sys.tables Where Name='Configuration_PropertyWebsites_Themes')
CREATE TABLE [dbo].[Configuration_PropertyWebsites_Themes](
	[IdWebsite] [int] NULL,
	[IdPropertyWebsiteTheme] [int] NULL,
	[ThemeName] [nvarchar](300) NULL
)
