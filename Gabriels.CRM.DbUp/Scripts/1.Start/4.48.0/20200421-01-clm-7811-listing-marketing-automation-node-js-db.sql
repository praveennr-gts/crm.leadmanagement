IF OBJECT_ID('Configuration_MkListingAutomation_NotificationTemplate') IS NULL
BEGIN

CREATE TABLE [dbo].[Configuration_MkListingAutomation_NotificationTemplate](
	[IdWebsite] [int] NULL,
	[IdNotificationType] [int] NULL,
	[IdTemplate] [int] NULL,
	[Subject] [varchar](200) NULL,
	[CCEmailAddress] [varchar](200) NULL,
	[BCCEmailAddress] [varchar](200) NULL,
	[FromAddress] [varchar](200) NULL,
	[IdSMTPConfig] [int] NULL
) ON [PRIMARY]

END

GO

IF OBJECT_ID('MKListingAutomation_AnnouncementNotification_Content') IS NULL
BEGIN

CREATE TABLE [dbo].[MKListingAutomation_AnnouncementNotification_Content](
	[IdWebsite] [int] NULL,
	[IdListing] [varchar](50) NULL,
	[IdMkListingAutomation] [int] NULL,
	[Body] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
END

GO

IF OBJECT_ID('MkListingAutomation_Notification') IS NULL
BEGIN

CREATE TABLE [dbo].[MkListingAutomation_Notification](
	[IdMkListingAutomation] [int] NULL,
	[IdAppUser] [int] NULL,
	[NotificationBody] [varchar](max) NULL,
	[IdStatus] [int] NULL,
	[ValidationToken] [varchar](500) NULL,
	[IdNotificationType] [int] NULL,
	[DateSent] [datetime] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]

END

GO

IF OBJECT_ID('MkListingAutomation_Templates') IS NULL
BEGIN

CREATE TABLE [dbo].[MkListingAutomation_Templates](
	[IdMkListingAutomation] [int] NULL,
	[IdEmailTemplate] [int] NULL
) ON [PRIMARY]

END

GO


IF OBJECT_ID('MkListingAutomation_Campaign') IS NULL
BEGIN

CREATE TABLE [dbo].[MkListingAutomation_Campaign](
	[IdMkListingAutomation] [int] NULL,
	[IdCampaign] [int] NULL
) ON [PRIMARY]

END

GO


IF OBJECT_ID('Configuration_MkListingAutomation_Template') IS NULL
BEGIN

CREATE TABLE [dbo].[Configuration_MkListingAutomation_Template](
	[IdWebsite] [int] NULL,
	[Subject] [varchar](200) NULL,
	[CCEmailAddress] [varchar](200) NULL,
	[BCCEmailAddress] [varchar](200) NULL
) ON [PRIMARY]

END

GO

IF OBJECT_ID('Configuration_MkListingAutomation_NotficationType') IS NULL
BEGIN

CREATE TABLE [dbo].[Configuration_MkListingAutomation_NotficationType](
	[IdNotificationType] [int] NULL,
	[NotificationName] [varchar](200) NULL
) ON [PRIMARY]

END

GO


IF OBJECT_ID('Configuration_MkListingAutomation_AutomationType') IS NULL
BEGIN

CREATE TABLE [dbo].[Configuration_MkListingAutomation_AutomationType](
	[IdAutomationType] [int] NULL,
	[AutomationType] [varchar](30) NULL
) ON [PRIMARY]

END

GO

IF OBJECT_ID('MkListingAutomation') IS NULL
BEGIN

CREATE TABLE [dbo].[MkListingAutomation](
	[IdMkListingAutomation] [int] IDENTITY(1,1) NOT NULL,
	[IdWebsite] [int] NULL,
	[IdListing] [varchar](30) NULL,
	[ListingAddressDisplay] [varchar](500) NULL,
	[IdAgent] [varchar](200) NULL,
	[IdAutomationType] [int] NULL,
	[ProcessStatus] [int] NULL,
	[IdPropertyWebsiteRequest] [int] NULL,
	[DateCreated] [datetime] NULL,
	[DateCompleted] [datetime] NULL
) ON [PRIMARY]

END

GO






