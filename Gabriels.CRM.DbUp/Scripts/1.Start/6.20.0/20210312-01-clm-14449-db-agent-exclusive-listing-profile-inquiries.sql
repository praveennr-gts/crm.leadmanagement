IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_NotificationTemplateButtons'
				)
BEGIN
	CREATE TABLE Configuration_NotificationTemplateButtons (
	IdWebsite INT,IdNotificationType INT,ButtonNames VARCHAR(200), Primary Key(IdWebsite,IdNotificationType))
END
GO