IF OBJECT_ID('dbo.vw_AppUser_AppUserContexts', 'V') IS NOT NULL
BEGIN
	DROP VIEW dbo.vw_AppUser_AppUserContexts
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'ContactMobile'
		)
BEGIN
	EXEC sp_RENAME 'AppUser.ContactMobile'
		,'PrimaryPhone'
		,'COLUMN'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'SecondaryPhone'
		)
BEGIN
	ALTER TABLE AppUser ADD SecondaryPhone VARCHAR(500)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'PrimaryPhoneType'
		)
BEGIN
	ALTER TABLE AppUser ADD PrimaryPhoneType INT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'SecondaryPhoneType'
		)
BEGIN
	ALTER TABLE AppUser ADD SecondaryPhoneType INT
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'Configuration_PhoneTypes'
		)
BEGIN
	CREATE TABLE Configuration_PhoneTypes (
		IdPhoneType INT IDENTITY(1, 1) PRIMARY KEY
		,[Name] VARCHAR(200)
		)

	INSERT INTO Configuration_PhoneTypes ([Name])
	VALUES ('Mobile')
		,('Work')
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'AppUser_Testimonials'
		)
BEGIN
	CREATE TABLE AppUser_Testimonials (
		IdAppuser INT NOT NULL
		,[Name] NVARCHAR(400) NOT NULL
		,DateCreated DATE NOT NULL
		,[Comment] VARCHAR(MAX) NOT NULL
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'AppUser_Press'
		)
BEGIN
	CREATE TABLE AppUser_Press (
		IdAppuser INT NOT NULL
		,Title NVARCHAR(400) NOT NULL
		,[Image] NVARCHAR(600)
		,[Description] VARCHAR(MAX) NOT NULL
		,[Source] NVARCHAR(600)
		,[Url] NVARCHAR(600) NOT NULL
		,[DateCreated] DATE NOT NULL
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'AppUser_ServiceAreas'
		)
BEGIN
	CREATE TABLE AppUser_ServiceAreas (
		IdAppuser INT NOT NULL
		,[Priority] INT NOT NULL
		,[IdRegion] DECIMAL(21, 0)
		,IdRegionsFull NVARCHAR(500)
		,[Location] NVARCHAR(400)
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'TestimonialTVP'
		)
BEGIN
	CREATE TYPE [dbo].[TestimonialTVP] AS TABLE (
		[Name] NVARCHAR(400) NOT NULL
		,DateCreated DATE NOT NULL
		,[Comment] VARCHAR(MAX) NOT NULL
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'PressTVP'
		)
BEGIN
	CREATE TYPE [dbo].[PressTVP] AS TABLE (
		Title NVARCHAR(400) NOT NULL
		,[Image] NVARCHAR(600)
		,[Description] VARCHAR(MAX) NOT NULL
		,[Source] NVARCHAR(600)
		,[Url] NVARCHAR(600) NOT NULL
		,[DateCreated] DATE NOT NULL
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM sys.types
		WHERE is_table_type = 1
			AND name = 'ServiceAreaTVP'
		)
BEGIN
	CREATE TYPE [dbo].[ServiceAreaTVP] AS TABLE (
		[Priority] INT NOT NULL
		,[IdRegion] DECIMAL(21, 0)
		,IdRegionsFull NVARCHAR(500)
		,[Location] NVARCHAR(400)
		)
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'AppUser_Phones'
		)
BEGIN
	DROP TABLE AppUser_Phones
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'AppUser_PrimaryServiceArea'
		)
BEGIN
	DROP TABLE AppUser_PrimaryServiceArea
END
GO

IF (OBJECT_ID('usp_CRM_GetAppUser_PrimaryServiceArea') IS NOT NULL)
BEGIN
	DROP PROCEDURE usp_CRM_GetAppUser_PrimaryServiceArea
END
GO

IF (OBJECT_ID('usp_CRM_UpdateAppUser_PrimaryServiceArea') IS NOT NULL)
BEGIN
	DROP PROCEDURE usp_CRM_UpdateAppUser_PrimaryServiceArea 
END
GO










