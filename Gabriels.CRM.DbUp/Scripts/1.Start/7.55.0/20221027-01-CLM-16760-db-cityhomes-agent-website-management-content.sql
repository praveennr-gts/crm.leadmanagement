IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsite_ContentSections'
		)
BEGIN
	CREATE TABLE AgentWebsite_ContentSections (
		IdAppUser INT
		,Id INT
		,OrderNo INT
		,Active BIT
		,Title NVARCHAR(300)
		,OtherRelevantInformation NVARCHAR(500)
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsite_ContentCustomTiles'
		)
BEGIN
	CREATE TABLE AgentWebsite_ContentCustomTiles (
		IdAppUser INT
		,Id INT Identity(1, 1)
		,Title NVARCHAR(300)
		,Url NVARCHAR(500)
		,IMAGE NVARCHAR(500)
		,OrderNo INT
		)
END
GO

IF type_id('[dbo].[TileTVP]') IS NOT NULL
	DROP TYPE [dbo].[TileTVP];

CREATE TYPE [dbo].[TileTVP] AS TABLE (
	[Id] INT NULL
	,[Title] NVARCHAR(300) NULL
	,[Url] NVARCHAR(500) NULL
	,[Image] NVARCHAR(500) NULL
	,[OrderNo] INT NULL
	)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsite_ContentPropertyWidgets'
		)
BEGIN
	CREATE TABLE AgentWebsite_ContentPropertyWidgets (
		IdAppUser INT
		,Id INT Identity(1, 1)
		,Title NVARCHAR(300)
		,WidgetTitle NVARCHAR(300)
		,Rows INT
		)
END
GO

IF type_id('[dbo].[WidgetTVP]') IS NOT NULL
	DROP TYPE [dbo].[WidgetTVP];

CREATE TYPE [dbo].[WidgetTVP] AS TABLE (
	[Id] INT NULL
	,[Title] NVARCHAR(300) NULL
	,[WidgetTitle] NVARCHAR(300) NULL
	,[Rows] INT NULL
	)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsite_CustomContent'
		)
BEGIN
	CREATE TABLE AgentWebsite_CustomContent (
		IdAppUser INT
		,Title NVARCHAR(300)
		,Text  NVARCHAR(MAX)
		,Active BIT
		,Id INT IDENTITY(1,1)
		)
END
GO

IF type_id('[dbo].[CustomContentTVP]') IS NOT NULL
	DROP TYPE [dbo].[CustomContentTVP];

CREATE TYPE [dbo].[CustomContentTVP] AS TABLE (
	[Title] NVARCHAR(300) NULL
	,[Text] NVARCHAR(MAX) NULL
	,[Active] BIT NULL
	,[Id] INT NULL
	)
GO
