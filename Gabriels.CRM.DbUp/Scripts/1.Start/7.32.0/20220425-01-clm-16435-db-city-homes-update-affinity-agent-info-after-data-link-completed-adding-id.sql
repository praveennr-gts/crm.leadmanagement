IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_Press'
			AND COLUMN_NAME = 'Id'
		)
BEGIN
	ALTER TABLE AppUser_Press ADD [Id] INT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_Testimonials'
			AND COLUMN_NAME = 'Id'
		)
BEGIN
	ALTER TABLE AppUser_Testimonials ADD [Id] INT
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'TestimonialTVP'
		)
BEGIN
	DROP TYPE TestimonialTVP

	CREATE TYPE [dbo].[TestimonialTVP] AS TABLE (
		[Name] NVARCHAR(400) NOT NULL
		,DateCreated DATE NOT NULL
		,[Comment] VARCHAR(MAX) NOT NULL
		,[Id] INT
		)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'PressTVP'
		)
BEGIN
	DROP TYPE PressTVP

	CREATE TYPE [dbo].[PressTVP] AS TABLE (
		Title NVARCHAR(400) NOT NULL
		,[Image] NVARCHAR(600)
		,[Description] VARCHAR(MAX) NOT NULL
		,[Source] NVARCHAR(600)
		,[Url] NVARCHAR(600) NOT NULL
		,[DateCreated] DATE NOT NULL
		,[Id] INT
		)
END
GO
