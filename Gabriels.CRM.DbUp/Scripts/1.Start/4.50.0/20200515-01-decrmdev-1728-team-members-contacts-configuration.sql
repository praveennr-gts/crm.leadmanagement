IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Teams'
			AND COLUMN_NAME = 'DisableTeamMembercontact'
		)
BEGIN
	ALTER TABLE Configuration_Teams ADD DisableTeamMembercontact BIT
END
GO