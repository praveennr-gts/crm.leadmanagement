SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

SET ANSI_PADDING ON
GO

CREATE TABLE [dbo].[SSO_XpressDocs](
	[IdSSOXpressDocs] [int] IDENTITY(1,1) NOT NULL,
	[IdAccountGroup] [int] NULL,
	[IdAccount] [int] NULL,
	[IdAgent] [varchar](50) NULL,
	[CompanyId] [varchar](500) NULL,
	[OfficeName] [varchar](1000) NULL,
	[OfficeID] [varchar](1000) NULL,
	[OfficeLinkID] [varchar](1000) NULL,
	[AgentID] [varchar](1000) NULL,
	[AgentLinkID] [varchar](1000) NULL,
	[LastName] [varchar](1000) NULL,
	[FirstName] [varchar](1000) NULL,
	[MiddleName] [varchar](1000) NULL,
	[OfficeAddress1] [varchar](1000) NULL,
	[OfficeAddress2] [varchar](1000) NULL,
	[OfficeCity] [varchar](1000) NULL,
	[OfficeState] [varchar](1000) NULL,
	[OfficeZip] [varchar](1000) NULL,
	[OfficePhone] [varchar](1000) NULL,
	[OfficeFax] [varchar](1000) NULL,
	[CellPhoneMobile] [varchar](1000) NULL,
	[EmailAddress] [varchar](1000) NULL,
	[Website] [varchar](1000) NULL,
	[DateCreated] [varchar](1000) NULL,
	[DateLastModified] [varchar](1000) NULL,
	[Active] [varchar](1000) NULL,
	[Delete] [varchar](1000) NULL,
	[Non-Profit Status] [varchar](1000) NULL,
	[Login] [varchar](1000) NULL,
	[UserType] [nvarchar](50) NULL
) ON [PRIMARY]

GO

SET ANSI_PADDING OFF
GO

