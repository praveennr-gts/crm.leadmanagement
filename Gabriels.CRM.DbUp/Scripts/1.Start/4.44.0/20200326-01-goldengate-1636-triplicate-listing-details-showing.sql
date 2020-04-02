IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'PrivateListingsQueryAccountFilterType'
		)
BEGIN
	ALTER TABLE Configuration_Website_Settings ADD PrivateListingsQueryAccountFilterType INT

	EXEC (
			'UPDATE Configuration_Website_Settings SET PrivateListingsQueryAccountFilterType =2 WHERE IdAccountGroup = 10
UPDATE Configuration_Website_Settings SET PrivateListingsQueryAccountFilterType =1 WHERE IdAccountGroup != 10'
			)
END
GO
