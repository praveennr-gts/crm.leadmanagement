IF OBJECT_ID('ViewsFeatureFlags') IS NOT NULL
    DROP TABLE ViewsFeatureFlags
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[ViewsFeatureFlags](
	[IdView] [int] NOT NULL,
	[IdFeatureFlag] [int] NOT NULL,
 CONSTRAINT [PK_ViewsFeatureFlags] PRIMARY KEY CLUSTERED 
(
	[IdView] ASC,
	[IdFeatureFlag] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[ViewsFeatureFlags]  WITH CHECK ADD  CONSTRAINT [FK_ViewsFeatureFlags_FeatureFlags] FOREIGN KEY([IdFeatureFlag])
REFERENCES [dbo].[FeatureFlags] ([IdFeatureFlag])
GO

ALTER TABLE [dbo].[ViewsFeatureFlags] CHECK CONSTRAINT [FK_ViewsFeatureFlags_FeatureFlags]
GO

ALTER TABLE [dbo].[ViewsFeatureFlags]  WITH CHECK ADD  CONSTRAINT [FK_ViewsFeatureFlags_Views] FOREIGN KEY([IdView])
REFERENCES [dbo].[Views] ([IdView])
GO

ALTER TABLE [dbo].[ViewsFeatureFlags] CHECK CONSTRAINT [FK_ViewsFeatureFlags_Views]
GO



