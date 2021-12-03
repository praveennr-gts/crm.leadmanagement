IF NOT EXISTS (
		SELECT TOP 1 1
		FROM sys.tables
		WHERE name = 'Cache_Agent_RegisteredUsers'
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
		FROM sys.tables
		WHERE name = 'Cache_Agent_ContactInfo_RegisteredUsers'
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