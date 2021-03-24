IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_PropertyWebsiteExpirationNotification'
			AND COLUMN_NAME = 'IdEmailTemplate'
		)
BEGIN
	ALTER TABLE Configuration_PropertyWebsiteExpirationNotification ADD IdEmailTemplate INT
END
GO

