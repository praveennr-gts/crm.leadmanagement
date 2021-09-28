IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_AgentNewListings'
			AND COLUMN_NAME = 'IdAccountgroup'
		)
BEGIN
	ALTER TABLE Configuration_AgentNewListings ADD IdAccountgroup INT

	UPDATE Configuration_AgentNewListings
	SET IdAccountgroup = 618
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_AgentNewListings'
			AND COLUMN_NAME = 'IdAccount'
		)
BEGIN
	ALTER TABLE Configuration_AgentNewListings ADD IdAccount INT

	UPDATE Configuration_AgentNewListings
	SET IdAccount = 0
END