IF OBJECT_ID('Brokers_ManuallyEntered') IS NULL
BEGIN

CREATE TABLE [dbo].[MkAutomation_Settings](
	[IdWebsite] [int] NULL,
	[IdTemplateEmail] [int] NULL,
	[TemplateName] [nvarchar](300) NULL,
	[AutomaticallySendEblast] [bit] NULL,
	[SendToNonCompanyAgents] [bit] NULL,
	[SendToAllCompanyAgents] [bit] NULL,
	[SendToCompanyAgentsArea] [bit] NULL,
	[SendToMatchingBuyers] [bit] NULL,
	[SendToPrivateGroup] [bit] NULL,
	[SendToSharedGroups] [bit] NULL,
	[SendToTags] [bit] NULL,
	[CreatePropertyWebsite] [bit] NULL,
	[IdPropertyWebsiteTemplate] [int] NULL,
	[ShareOnSocialMedia] [bit] NULL,
	[IdAppUser] [int] NULL
) ON [PRIMARY]

END

GO

IF OBJECT_ID('MkAutomation_SendTo_Tags') IS NULL
BEGIN

CREATE TABLE [dbo].[MkAutomation_SendTo_Tags](
	[IdWebsite] [int] NULL,
	[IdTag] [int] NULL
) ON [PRIMARY]

END

GO

IF OBJECT_ID('Configuration_PropertyWebsites_Themes') IS NULL
BEGIN

CREATE TABLE [dbo].[Configuration_PropertyWebsites_Themes](
	[IdWebsite] [int] NULL,
	[IdPropertyWebsiteTheme] [int] NULL,
	[ThemeName] [nvarchar](300) NULL,
	[AccountHierarchy] [nvarchar](200) NULL
) ON [PRIMARY]

END

GO

IF OBJECT_ID('MkAutomation_PrintTemplates') IS NULL
BEGIN

CREATE TABLE [dbo].[MkAutomation_PrintTemplates](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[IdWebsite] [int] NULL,
	[IdTemplate] [int] NULL,
	[TemplateName] [nvarchar](300) NULL
) ON [PRIMARY]

END

GO


