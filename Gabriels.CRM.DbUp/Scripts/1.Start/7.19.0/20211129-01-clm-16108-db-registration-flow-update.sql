IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser_PrimaryServiceArea'
		)
BEGIN
	CREATE TABLE AppUser_PrimaryServiceArea (
		IdPrimaryServiceArea INT IDENTITY(1, 1)
		,IdAppUser INT
		,PrimaryServiceArea VARCHAR(200)
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'IsDataLinkCompleted'
		)
BEGIN
	ALTER TABLE AppUser ADD IsDataLinkCompleted BIT DEFAULT(0)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'DoNotResendVerificationEmail'
		)
BEGIN
	ALTER TABLE AppUser ADD DoNotResendVerificationEmail BIT DEFAULT(0)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AppUser'
			AND COLUMN_NAME = 'DoNotShowPrimaryServiceAreaModel'
		)
BEGIN
	ALTER TABLE AppUser ADD DoNotShowPrimaryServiceAreaModel BIT DEFAULT(0)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_UINotification'
			AND COLUMN_NAME = 'IsRegistrationNotification'
		)
BEGIN
	ALTER TABLE Configuration_UINotification ADD IsRegistrationNotification BIT DEFAULT(0)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_Agent_RegisteredUsers'
		)
BEGIN
	CREATE TABLE Cache_Agent_RegisteredUsers (
		AdminGroup VARCHAR(50)
		,IdAccount INT NOT NULL
		,IdAccountGroup INT NOT NULL
		,IdWebsite INT NOT NULL
		,IdAgent VARCHAR(50) NOT NULL
		,AgentNameFirst VARCHAR(50)
		,AgentNameLast VARCHAR(50)
		,AgentEmail VARCHAR(150)
		,AgentPhonePrimary VARCHAR(50)
		,AccountHierarchy VARCHAR(100)
		)

	ALTER TABLE [Cache_Agent_RegisteredUsers] ADD CONSTRAINT [PK_Cache_Agent_RegisteredUsers] PRIMARY KEY CLUSTERED (
		[IdWebsite] ASC
		,[IdAgent] ASC
		)
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_Agent_ContactInfo_RegisteredUsers'
		)
BEGIN
	CREATE TABLE Cache_Agent_ContactInfo_RegisteredUsers (
		AdminGroup VARCHAR(50)
		,IdAccount INT NOT NULL
		,IdAccountGroup INT NOT NULL
		,IdWebsite INT NOT NULL
		,IdAgent VARCHAR(50) NOT NULL
		,AgentNameFirst VARCHAR(50)
		,AgentNameLast VARCHAR(50)
		,AgentEmail VARCHAR(150)
		,AgentPhonePrimary VARCHAR(50)
		,AccountHierarchy VARCHAR(100)
		)

	ALTER TABLE [Cache_Agent_ContactInfo_RegisteredUsers] ADD CONSTRAINT [PK_Cache_Agent_ContactInfo_RegisteredUsers] PRIMARY KEY CLUSTERED (
		[IdWebsite] ASC
		,[IdAgent] ASC
		)
END