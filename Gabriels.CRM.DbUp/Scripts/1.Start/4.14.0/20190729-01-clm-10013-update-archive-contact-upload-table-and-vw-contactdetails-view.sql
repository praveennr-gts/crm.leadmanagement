IF EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Archive_Contact_Upload'
			AND COLUMN_NAME = 'Name'
		)
Alter Table Archive_Contact_Upload Drop Column Name