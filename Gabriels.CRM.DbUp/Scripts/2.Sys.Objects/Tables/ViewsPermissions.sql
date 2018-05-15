SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[ViewsPermissions](
	[IdView] [int] NOT NULL,
	[IdPermission] [int] NOT NULL,
 CONSTRAINT [PK_ViewsPermissions] PRIMARY KEY CLUSTERED 
(
	[IdView] ASC,
	[IdPermission] ASC
)WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

ALTER TABLE [dbo].[ViewsPermissions]  WITH CHECK ADD  CONSTRAINT [FK_ViewsPermissions_Permissions] FOREIGN KEY([IdPermission])
REFERENCES [dbo].[Permissions] ([IdPermission])
GO

ALTER TABLE [dbo].[ViewsPermissions] CHECK CONSTRAINT [FK_ViewsPermissions_Permissions]
GO

ALTER TABLE [dbo].[ViewsPermissions]  WITH CHECK ADD  CONSTRAINT [FK_ViewsPermissions_Views] FOREIGN KEY([IdView])
REFERENCES [dbo].[Views] ([IdView])
GO

ALTER TABLE [dbo].[ViewsPermissions] CHECK CONSTRAINT [FK_ViewsPermissions_Views]
GO
