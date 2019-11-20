UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAgentHelpIcon', 'true')
WHERE IdAccountGroup = 526
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'AgentHelpIconEmail'
		)
	ALTER TABLE Configuration_Website_Settings ADD AgentHelpIconEmail NVARCHAR(500) NULL
GO

UPDATE Configuration_Website_Settings
SET AgentHelpIconEmail = 'studiohelp@gabriels.net'
WHERE IdWebsite = 526
GO
