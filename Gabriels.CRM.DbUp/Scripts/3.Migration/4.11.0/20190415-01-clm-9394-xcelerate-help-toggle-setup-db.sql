IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Appuser'
			AND COLUMN_NAME = 'ConfluenceHelpEnabled'
		)
BEGIN
	ALTER TABLE Appuser ADD ConfluenceHelpEnabled BIT

	ALTER TABLE Appuser ADD CONSTRAINT DF_AppUser_ConfluenceHelpEnabled DEFAULT 1
	FOR ConfluenceHelpEnabled

	UPDATE AppUser
	SET ConfluenceHelpEnabled = 1
END
GO
