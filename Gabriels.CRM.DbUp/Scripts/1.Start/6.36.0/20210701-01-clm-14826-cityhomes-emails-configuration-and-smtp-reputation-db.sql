IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'AppUser'
				AND COLUMN_NAME = 'IsEmailSESVerfied'
			)
		)
BEGIN
	ALTER TABLE AppUser ADD IsEmailSESVerfied BIT
END
GO

IF EXISTS (
		SELECT *
		FROM sys.objects
		WHERE type = 'P'
			AND NAME = 'usp_Utility_PushEmailQueue'
		)
	DROP PROCEDURE usp_Utility_PushEmailQueue
GO

IF EXISTS (
		SELECT *
		FROM sys.types
		WHERE is_table_type = 1
			AND NAME = 'DripContactsTVP'
		)
	DROP TYPE [dbo].[DripContactsTVP]
GO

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
	)
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'Queue_Email'
				AND COLUMN_NAME = 'IsEmailSESVerfied'
			)
		)
BEGIN
	ALTER TABLE Queue_Email ADD IsEmailSESVerfied BIT
END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'Queue_Email_GGSIR'
				AND COLUMN_NAME = 'IsEmailSESVerfied'
			)
		)
BEGIN
	ALTER TABLE Queue_Email_GGSIR ADD IsEmailSESVerfied BIT
END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'Queue_Email_ListSIR'
				AND COLUMN_NAME = 'IsEmailSESVerfied'
			)
		)
BEGIN
	ALTER TABLE Queue_Email_ListSIR ADD IsEmailSESVerfied BIT
END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.COLUMNS
			WHERE TABLE_NAME = 'Configuration_CustomSMTP'
				AND COLUMN_NAME = 'SESAccessKeyConfiguration'
			)
		)
BEGIN
	ALTER TABLE Configuration_CustomSMTP ADD SESAccessKeyConfiguration VARCHAR(500)
END