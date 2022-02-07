IF NOT EXISTS (
		SELECT TOP 1 1
		FROM UINotificationType
		WHERE IdUINotificationType = 4
		)
	INSERT INTO UINotificationType (
		UINotificationName
		)
	SELECT 'New Email Confirmation Notification'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_UINotification
		WHERE IdUINotificationType = 4
			AND IdWebsite = 680
		)
	INSERT INTO Configuration_UINotification (
		IdUINotificationType
		,UINotificationName
		,UINotificationData
		,IdWebsite
		,AllowRead
		,AllowRemove
		,IsRegistrationNotification
		)
	SELECT 4
		,'New Email Confirmation Notification'
		,'{"Message":"Confirm new primary email and update username","isLink":false,"className":"false","urlData":false}'
		,680
		,0
		,0
		,1
