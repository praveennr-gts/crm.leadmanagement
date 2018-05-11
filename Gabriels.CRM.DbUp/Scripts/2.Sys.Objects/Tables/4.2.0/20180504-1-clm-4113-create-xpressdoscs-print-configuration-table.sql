SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Configuration_PrintProviders_XpressDocsPrintProviders](
	[IdPrintProvider] [int] IDENTITY(1,1) NOT NULL,
	[IdWebsite] [int] NOT NULL,
	[PrintApiEndpointUri] [varchar](1024) NULL,
 CONSTRAINT [PK_Configuration_PrintProviders_XpressDocsPrintProviders] PRIMARY KEY CLUSTERED 
(
	[IdPrintProvider] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO

