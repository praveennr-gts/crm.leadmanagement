
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Request Reports Download'
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		,IsActive
		)
	SELECT 65
		,'Request Reports Download'
		,1
END