IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ClientNotificationFromAddress'
		)
CREATE Table Configuration_ClientNotificationFromAddress(IdWebsite INT,FromAddress Varchar(100),IdSMTP INT)