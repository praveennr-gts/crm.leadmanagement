IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsiteMediaCarousel_Slides'
		)
BEGIN
	CREATE TABLE dbo.[AgentWebsiteMediaCarousel_Slides] (
		[IdSlide] INT Identity(1,1)
		,[IdListing] NVARCHAR(500)
		,[Title] NVARCHAR(500)
		,[Type] NVARCHAR(500)
		,[ImageURL] NVARCHAR(500)
		,[clickThroughLink] NVARCHAR(500)
		,[videoUrl] NVARCHAR(500)
		,[IdAppuser] INT 
		,[Active] CHAR(1)
		,[OrderNo] INT
		)
END
GO

IF type_id('[dbo].[SlideTVP]') IS NOT NULL
	DROP TYPE [dbo].[SlideTVP];

CREATE TYPE [dbo].[SlideTVP] AS TABLE(
	[IdSlide] INT NULL,
	[IdListing] NVARCHAR(500) NULL,
	[Title] NVARCHAR(500) NULL,
	[clickThroughLink] NVARCHAR(500) NULL,
	[ImageURL] NVARCHAR(500) NULL,
	[videoUrl] NVARCHAR(500) NULL,
	[Active] CHAR(1) NULL,
	[Type] NVARCHAR(50),
	[OrderNo] INT NULL
)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsiteMediaCarousel_DisplayOption'
		)
BEGIN
	CREATE TABLE dbo.[AgentWebsiteMediaCarousel_DisplayOption] (
		IdAppUser INT
		,ActiveMedia NVARCHAR(50)
		,Listing NVARCHAR(50)
		,Neighborhood NVARCHAR(50)
		,[Custom] NVARCHAR(50)
		)
END