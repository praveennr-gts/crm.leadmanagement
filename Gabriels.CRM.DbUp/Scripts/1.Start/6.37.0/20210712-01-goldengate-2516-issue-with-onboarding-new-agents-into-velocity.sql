IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'InternalProcessing_Cache_Agent'
			AND COLUMN_NAME = 'AgentEmail2'
		)
BEGIN
	ALTER TABLE InternalProcessing_Cache_Agent ADD AgentEmail2 VARCHAR(150)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'InternalProcessing_Agent_ContactInfo'
			AND COLUMN_NAME = 'AgentEmail2'
		)
BEGIN
	ALTER TABLE InternalProcessing_Agent_ContactInfo ADD AgentEmail2 VARCHAR(150)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_Agent_ContactInfo'
			AND COLUMN_NAME = 'AgentEmail2'
		)
BEGIN
	ALTER TABLE Cache_Agent_ContactInfo ADD AgentEmail2 VARCHAR(150)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_Agent'
			AND COLUMN_NAME = 'AgentEmail2'
		)
BEGIN
	ALTER TABLE Cache_Agent ADD AgentEmail2 VARCHAR(150)
END
GO

