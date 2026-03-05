IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsiteMediaCarousel_Slides'
			AND COLUMN_NAME = 'IdSlide'
			AND DATA_TYPE = 'BIGINT'
		)
BEGIN
	ALTER TABLE [AgentWebsiteMediaCarousel_Slides]
	ALTER COLUMN [IdSlide] BIGINT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsite_GTS_LocationVideoSlides'
			AND COLUMN_NAME = 'IdSlide'
			AND DATA_TYPE = 'BIGINT'
		)
BEGIN
	ALTER TABLE [AgentWebsite_GTS_LocationVideoSlides]
	ALTER COLUMN [IdSlide] BIGINT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'BrokerWebsiteMediaCarousel_Slides'
			AND COLUMN_NAME = 'IdSlide'
			AND DATA_TYPE = 'BIGINT'
		)
BEGIN
	ALTER TABLE [BrokerWebsiteMediaCarousel_Slides]
	ALTER COLUMN [IdSlide] BIGINT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'BrokerWebsiteMediaCarousel_Slides_Archive'
			AND COLUMN_NAME = 'IdSlide'
			AND DATA_TYPE = 'BIGINT'
		)
BEGIN
	ALTER TABLE [BrokerWebsiteMediaCarousel_Slides_Archive]
	ALTER COLUMN [IdSlide] BIGINT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'BrokerWebsite_GTS_LocationVideoSlides'
			AND COLUMN_NAME = 'IdSlide'
			AND DATA_TYPE = 'BIGINT'
		)
BEGIN
	ALTER TABLE [BrokerWebsite_GTS_LocationVideoSlides]
	ALTER COLUMN [IdSlide] BIGINT
END
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_AgentWebsiteMediaCarousel_SaveSlides')
DROP PROCEDURE usp_CRM_AgentWebsiteMediaCarousel_SaveSlides
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides')
DROP PROCEDURE usp_CRM_BrokerWebsiteMediaCarousel_SaveSlides
GO

IF type_id('[dbo].[SlideTVP]') IS NOT NULL
	DROP TYPE [dbo].[SlideTVP];

CREATE TYPE [dbo].[SlideTVP] AS TABLE(
	[IdSlide] [BIGINT] NULL,
	[IdListing] [nvarchar](500) NULL,
	[Title] [nvarchar](500) NULL,
	[ClickThroughLink] [nvarchar](500) NULL,
	[ImageURL] [nvarchar](500) NULL,
	[VideoUrl] [nvarchar](500) NULL,
	[Active] [char](1) NULL,
	[Type] [nvarchar](50) NULL,
	[OrderNo] [int] NULL,
	[Location] [nvarchar](500) NULL
)
GO

