IF NOT EXISTS (
		SELECT 1
		FROM sys.tables
		WHERE NAME = 'Configuration_Tags'
		)
BEGIN
	CREATE TABLE [dbo].[Configuration_Tags] (
		[IdTag] [int] IDENTITY(1, 1) NOT NULL
		,[Name] [varchar](500) NULL
		,[IsPredefined] [bit] NULL
		,[IdAccountGroup] [int] NULL
		,[IdAccount] [int] NULL
		,[Active] [bit] NULL
		,[IdAppUser] [int] NULL
		) ON [PRIMARY]
END
GO

IF TYPE_ID('[dbo].[ContactTagTVP]') IS NULL
	CREATE TYPE [dbo].[ContactTagTVP] AS TABLE (
		[IdTag] [int] NULL
		,[Name] [varchar](500) NULL
		,[IsPredefined] [bit] NULL
		,[Action] [varchar](20) NULL
		)
GO

IF TYPE_ID('[dbo].[NVarCharTVP]') IS NULL
	CREATE TYPE [dbo].[NVarCharTVP] AS TABLE ([Value] [nvarchar](100) NULL)
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactTag'
			AND COLUMN_NAME = 'IdTag'
		)
	ALTER TABLE ContactTag ADD IdTag INT