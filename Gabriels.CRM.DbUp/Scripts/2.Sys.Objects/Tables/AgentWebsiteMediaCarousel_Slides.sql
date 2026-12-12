USE [CRM_Staging]
GO

/****** Object:  Table [dbo].[AgentWebsiteMediaCarousel_Slides]    Script Date: 13-Dec-26 10:00:00 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[AgentWebsiteMediaCarousel_Slides](
	[IdSlide] [int] IDENTITY(1,1) NOT NULL,
	[IdListing] [nvarchar](500) NULL,
	[Title] [nvarchar](500) NULL,
	[Type] [nvarchar](500) NULL,
	[ImageURL] [nvarchar](500) NULL,
	[ClickThroughLink] [nvarchar](500) NULL,
	[VideoUrl] [nvarchar](500) NULL,
	[IdAppuser] [int] NULL,
	[Active] [char](1) NULL,
	[OrderNo] [int] NULL,
	[Location] [nvarchar](500) NULL,
	[SlideOrigin] [varchar](40) NULL
) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_AWMCS_IdAppUser_Type_Active] ON [dbo].[AgentWebsiteMediaCarousel_Slides]
(
	[IdAppuser] ASC,
	[Type] ASC,
	[Active] ASC
)
INCLUDE([IdListing],[OrderNo],[SlideOrigin]) ON [PRIMARY]
GO

