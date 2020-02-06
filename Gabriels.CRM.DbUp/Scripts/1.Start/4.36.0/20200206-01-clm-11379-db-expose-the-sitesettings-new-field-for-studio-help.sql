IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'AgentHelpIconEmail'
		)
BEGIN
	EXEC sp_rename 'Configuration_Website_Settings.AgentHelpIconEmail'
		,'AgentHelpIconInfo'
		,'COLUMN';
END
GO
