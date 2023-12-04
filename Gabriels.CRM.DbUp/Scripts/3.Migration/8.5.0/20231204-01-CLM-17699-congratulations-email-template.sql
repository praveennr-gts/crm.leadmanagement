IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Congratulations Email for Agent Website'
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 67
		,'Congratulations Email for Agent Website'
		,1
END
GO
