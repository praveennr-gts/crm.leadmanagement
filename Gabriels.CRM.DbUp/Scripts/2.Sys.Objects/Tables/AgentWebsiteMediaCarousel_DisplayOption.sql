USE [CRM_Staging]
GO

/****** Object:  Table [dbo].[AgentWebsiteMediaCarousel_DisplayOption]    Script Date: 13-Dec-26 10:00:00 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[AgentWebsiteMediaCarousel_DisplayOption](
	[IdAppUser] [int] NULL,
	[ActiveMedia] [nvarchar](50) NULL,
	[Listing] [nvarchar](50) NULL,
	[Neighborhood] [nvarchar](50) NULL,
	[Custom] [nvarchar](50) NULL,
	[AutoActivate] [bit] NULL,
	[AutoUpdateListings] [bit] NULL,
	[UseMediaInRandomOrder] [bit] NULL,
	[ListingSource] [varchar](20) NOT NULL
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[AgentWebsiteMediaCarousel_DisplayOption] ADD  CONSTRAINT [DF_AWMCDO_ListingSource]  DEFAULT ('AgentListings') FOR [ListingSource]
GO

