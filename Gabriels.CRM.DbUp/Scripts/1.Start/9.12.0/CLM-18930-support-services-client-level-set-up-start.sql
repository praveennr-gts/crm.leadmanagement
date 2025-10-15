IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_SupportService_TicketTypes'
			AND COLUMN_NAME = 'IdWebsite'
		)
BEGIN
	ALTER TABLE Configuration_SupportService_TicketTypes ADD IdWebsite INT
END
GO
