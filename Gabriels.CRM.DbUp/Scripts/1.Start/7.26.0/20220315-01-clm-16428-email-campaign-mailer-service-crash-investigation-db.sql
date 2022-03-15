IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME = 'DripContactsImport'
		)
BEGIN
	CREATE TABLE [dbo].[DripContactsImport] (
		[Id] INT IDENTITY(1, 1)
		,[IdContact] [int] NULL
		,[IdCampaign] [int] NULL
		,[ActivityComments] [varchar](max) NULL
		,[ReplyToAddress] [varchar](4000) NULL
		,[ToAddress] [varchar](4000) NULL
		,[CCAddress] [varchar](4000) NULL
		,[BCCAddress] [varchar](4000) NULL
		,[IdRecords] [varchar](max) NULL
		,[FromAddress] [varchar](4000) NULL
		,[Subject] [nvarchar](200) NULL
		,[Body] [nvarchar](max) NULL
		,[BodyText] [nvarchar](max) NULL
		,[MassEmail] [char](1) NULL
		,[IdAgent] [varchar](50) NULL
		,[IdDripEmail] [int] NULL
		,[IdAccountGroup] [int] NULL
		,[IdAccount] [int] NULL
		,[AccountName] [varchar](500) NULL
		,[IdWebsite] [int] NULL
		,[PublicAccessToken] [varchar](500) NULL
		,[ValidationGuid] [varchar](500) NULL
		,[IsEmailSESVerfied] [bit] NULL
		,[ProcessStatus] [int]
		,[DateCreated] [DateTime]
		,[IdClient] INT
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME = 'Process_DripContactsImport'
		)
BEGIN
	CREATE TABLE [dbo].[Process_DripContactsImport] (
		[IdContact] [int] NULL
		,[IdCampaign] [int] NULL
		,[ActivityComments] [varchar](max) NULL
		,[ReplyToAddress] [varchar](4000) NULL
		,[ToAddress] [varchar](4000) NULL
		,[CCAddress] [varchar](4000) NULL
		,[BCCAddress] [varchar](4000) NULL
		,[IdRecords] [varchar](max) NULL
		,[FromAddress] [varchar](4000) NULL
		,[Subject] [nvarchar](200) NULL
		,[Body] [nvarchar](max) NULL
		,[BodyText] [nvarchar](max) NULL
		,[MassEmail] [char](1) NULL
		,[IdAgent] [varchar](50) NULL
		,[IdDripEmail] [int] NULL
		,[IdAccountGroup] [int] NULL
		,[IdAccount] [int] NULL
		,[AccountName] [varchar](500) NULL
		,[IdWebsite] [int] NULL
		,[PublicAccessToken] [varchar](500) NULL
		,[ValidationGuid] [varchar](500) NULL
		,[IsEmailSESVerfied] [bit] NULL
		,[IdClient] INT
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME = 'DripEmail_FailedLog'
		)
BEGIN
	CREATE TABLE [dbo].[DripEmail_FailedLog] (
		[Id] INT IDENTITY(1, 1)
		,[IdContact] [INT]
		,[IdCampaign] [INT]
		,[ErrorMessage] NVARCHAR(MAX)
		,[DateCreated] DATETIME
		)
END
GO

IF EXISTS (
		SELECT *
		FROM sys.objects
		WHERE type = 'P'
			AND name = 'usp_Utility_PushEmailQueue'
		)
	DROP PROCEDURE usp_Utility_PushEmailQueue
GO

IF type_id('[dbo].[DripContactsTVP]') IS NOT NULL
	DROP TYPE [dbo].[DripContactsTVP];

CREATE TYPE [dbo].[DripContactsTVP] AS TABLE (
	[IdContact] [int] NULL
	,[IdCampaign] [int] NULL
	,[ActivityComments] [varchar](max) NULL
	,[ReplyToAddress] [varchar](4000) NULL
	,[ToAddress] [varchar](4000) NULL
	,[CCAddress] [varchar](4000) NULL
	,[BCCAddress] [varchar](4000) NULL
	,[IdRecords] [varchar](max) NULL
	,[FromAddress] [varchar](4000) NULL
	,[Subject] [nvarchar](200) NULL
	,[Body] [nvarchar](max) NULL
	,[BodyText] [nvarchar](max) NULL
	,[MassEmail] [char](1) NULL
	,[IdAgent] [varchar](50) NULL
	,[IdDripEmail] [int] NULL
	,[IdAccountGroup] [int] NULL
	,[IdAccount] [int] NULL
	,[AccountName] [varchar](500) NULL
	,[IdWebsite] [int] NULL
	,[PublicAccessToken] [varchar](500) NULL
	,[ValidationGuid] [varchar](500) NULL
	,[IsEmailSESVerfied] [bit] NULL
	,[IdClient] INT NULL
	)
GO

