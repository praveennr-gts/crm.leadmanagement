IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 51
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	VALUES (
		51
		,'Post Purchase Welcome Email - Agent Website Notification'
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 52
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	VALUES (
		52
		,'Post Purchase Welcome Email - Free Account/Velocity CRM Notification'
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 53
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	VALUES (
		53
		,'Post Purchase Welcome Email - Property Website Notification'
		)
END
GO