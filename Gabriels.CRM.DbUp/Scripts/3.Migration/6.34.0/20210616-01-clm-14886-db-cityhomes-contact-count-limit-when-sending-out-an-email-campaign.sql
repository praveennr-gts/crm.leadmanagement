IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 13
		)
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		)
	SELECT 13
		,'Campaign Email Exceeded Allowed Limit'