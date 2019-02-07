IF OBJECT_ID('Configuration_ContactSecondaryOwners') IS NULL
BEGIN
	CREATE TABLE dbo.Configuration_ContactSecondaryOwners (
		IdWebsite INT
		,AssignmentType VARCHAR(200)
		,IdRole INT CONSTRAINT PK_Configuration_ContactSecondaryOwners PRIMARY KEY (
			IdWebsite
			,AssignmentType
			)
		)
END
GO

IF OBJECT_ID('ContactSecondaryOwners') IS NULL
BEGIN
	CREATE TABLE dbo.ContactSecondaryOwners (
		IdContact INT
		,IdAppUser INT
		,IdAccountGroup INT
		,IdAccount INT
		,IdAgent VARCHAR(50)
		,AssignmentType VARCHAR(200)
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM sys.table_types
		WHERE [name] = 'SecondaryOwnerTVP'
		)
BEGIN
	CREATE TYPE [dbo].[SecondaryOwnerTVP] AS TABLE (
		[IdAppUser] [INT] NULL
		,[IdAccountGroup] [INT] NULL
		,[IdAccount] [INT] NULL
		,[IdAgent] [VARCHAR](50) NULL
		,[AssignmentType] [VARCHAR](200) NULL
		)
END
GO
