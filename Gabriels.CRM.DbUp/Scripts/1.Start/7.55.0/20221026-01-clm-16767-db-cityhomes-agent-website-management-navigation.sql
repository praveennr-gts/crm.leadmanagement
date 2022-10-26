IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsite_PageManager'
		)
BEGIN
	CREATE TABLE AgentWebsite_PageManager (
		IdAppUser INT
		,CurrentPages NVARCHAR(4000)
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsite_Testimonials'
		)
BEGIN
	CREATE TABLE AgentWebsite_Testimonials (
		IdAppUser INT
		,Name NVARCHAR(800)
		,DateCreated DATETIME
		,Comment NVARCHAR(MAX)
		,Id INT IDENTITY(1, 1)
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsite_Press'
		)
BEGIN
	CREATE TABLE AgentWebsite_Press (
		IdAppUser INT
		,Title NVARCHAR(800)
		,IMAGE NVARCHAR(1200)
		,Description VARCHAR(MAX)
		,Source NVARCHAR(1200)
		,Url NVARCHAR(1200)
		,DateCreated DATETIME
		,Id INT IDENTITY(1, 1)
		)
END
GO

IF type_id('[dbo].[CustomPageTVP ]') IS NOT NULL
	DROP TYPE [dbo].[CustomPageTVP];

CREATE TYPE [dbo].[CustomPageTVP] AS TABLE (
	[Title] NVARCHAR(500) NULL
	,[Text] NVARCHAR(MAX) NULL
	,[Enabled] BIT NULL
	,[Id] INT NULL
	)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsite_CustomPage'
		)
BEGIN
	CREATE TABLE AgentWebsite_CustomPage (
		IdAppUser INT
		,Title NVARCHAR(800)
		,TEXT NVARCHAR(MAX)
		,Enabled BIT
		,Id INT IDENTITY(1, 1)
		)
END
GO

