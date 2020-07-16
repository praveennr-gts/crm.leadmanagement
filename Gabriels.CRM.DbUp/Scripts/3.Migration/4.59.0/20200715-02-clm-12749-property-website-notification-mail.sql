IF NOT EXISTS (
		SELECT 1
		FROM Configuration_Website_Notification
		WHERE IdWebsite = 561
			AND IdNotificationType = 8
		)
	INSERT INTO Configuration_Website_Notification (
		IdWebsite
		,IdNotificationType
		,Active
		)
	VALUES (
		561
		,8
		,0
		)