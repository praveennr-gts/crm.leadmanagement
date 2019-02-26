IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_Contact_Upload'
		)
	CREATE TABLE [dbo].[Archive_Contact_Upload] (
		[DateAdded] DATETIME DEFAULT(Getdate())
		,[IdContact] [int] NOT NULL
		,[IdParentContact] [int] NULL
		,[IdContactGroup] [int] NULL
		,[IdAgent] [varchar](50) NOT NULL
		,[IdAccount] [int] NOT NULL
		,[IdAccountGroup] [int] NOT NULL
		,[Name] [nvarchar](100) NOT NULL
		,[ExtraInfo] [varchar](max) NULL
		,[DateCreated] [datetime] NOT NULL
		,[Active] [bit] NULL
		,[SubscribedToEmails] [bit] NULL
		,[DateModified] [datetime] NULL
		,[Consultant] [varchar](200) NULL
		,[Title] [varchar](32) NULL
		,[IdCompany] [int] NULL
		,[AdditionalInfo] [varchar](max)
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_Contact_Note_Upload'
		)
	CREATE TABLE [dbo].[Archive_Contact_Note_Upload] (
		[DateAdded] DATETIME DEFAULT(Getdate())
		,[IdContactNote] [int] NOT NULL
		,[IdContact] [int] NULL
		,[Note] [nvarchar](max) NOT NULL
		,[DateCreated] [datetime] NOT NULL
		,[IdUser] [int] NULL
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archvie_ContactTag_Upload'
		)
	CREATE TABLE [dbo].[Archvie_ContactTag_Upload] (
		[DateAdded] DATETIME DEFAULT(Getdate())
		,[IdNo] [int] NOT NULL
		,[IdContact] [int] NULL
		,[Tag] [varchar](500) NULL
		,[Active] [bit] NULL
		,[IdTag] [int] NULL
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archvie_ContactPhones_Upload'
		)
	CREATE TABLE [dbo].[Archvie_ContactPhones_Upload] (
		[DateAdded] DATETIME DEFAULT(Getdate())
		,[IdContactPhone] [int] NOT NULL
		,[IdContact] [int] NOT NULL
		,[IdPhoneType] [int] NOT NULL
		,[Phone] [varchar](100) NULL
		,[Verified] [bit] NOT NULL
		,[Primary] [bit] NOT NULL
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archvie_ContactEmails_Upload'
		)
	CREATE TABLE [dbo].[Archvie_ContactEmails_Upload] (
		[DateAdded] DATETIME DEFAULT(Getdate())
		,[IdContactEmail] [int] NOT NULL
		,[IdContact] [int] NOT NULL
		,[Email] [varchar](200) NOT NULL
		,[Verified] [bit] NOT NULL
		,[Primary] [bit] NOT NULL
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archvie_ContactAddresses_Upload'
		)
	CREATE TABLE [dbo].[Archvie_ContactAddresses_Upload] (
		[DateAdded] DATETIME DEFAULT(Getdate())
		,[IdContactAddress] [int] NOT NULL
		,[IdContact] [int] NOT NULL
		,[Address1] [varchar](150) NULL
		,[Address2] [varchar](150) NULL
		,[City] [varchar](50) NOT NULL
		,[State] [varchar](50) NULL
		,[Zip] [varchar](20) NULL
		,[Country] [varchar](30) NOT NULL
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_ContactTypes_Upload'
		)
	CREATE TABLE [dbo].[Archive_ContactTypes_Upload] (
		[DateAdded] DATETIME DEFAULT(Getdate())
		,[IdContact] INT NOT NULL
		,[IdContactType] INT NOT NULL
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_ContactPreference_Upload'
		)
	CREATE TABLE [dbo].[Archive_ContactPreference_Upload] (
		[DateAdded] DATETIME DEFAULT(Getdate())
		,[IdContact] [int] NOT NULL
		,[ResidentialBudget] [decimal](14, 2) NULL
		,[CommercialBudget] [decimal](14, 2) NULL
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_RenterPreference_Upload'
		)
	CREATE TABLE [dbo].[Archive_RenterPreference_Upload] (
		[DateAdded] DATETIME DEFAULT(Getdate())
		,[IdContact] [int] NOT NULL
		,[Budget] [decimal](14, 2) NULL
		)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactElasticSearchBackups'
		)
	CREATE TABLE ContactElasticSearchBackups (
		IdAppUser INT
		,Data NVARCHAR(MAX)
		)