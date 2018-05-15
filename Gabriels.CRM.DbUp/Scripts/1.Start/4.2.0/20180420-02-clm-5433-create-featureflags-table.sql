IF OBJECT_ID('ViewsFeatureFlags') IS NOT NULL
    DROP TABLE ViewsFeatureFlags
GO

IF OBJECT_ID('FeatureFlags') IS NOT NULL
    DROP TABLE FeatureFlags
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[FeatureFlags](
	[IdFeatureFlag] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](50) NOT NULL,
	[DisplayName] [varchar](150) NOT NULL,
	[CreatedDate] [datetime] NOT NULL,
 CONSTRAINT [PK_FeatureFlags] PRIMARY KEY CLUSTERED 
(
	[IdFeatureFlag] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO

ALTER TABLE [dbo].[FeatureFlags] ADD  CONSTRAINT [DF_FeatureFlags_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO


