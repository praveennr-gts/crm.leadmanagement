IF NOT EXISTS (
		SELECT TOP 1 1
		FROM UINotificationType
		WHERE IdUINotificationType = 5
		)
	INSERT INTO UINotificationType (UINotificationName)
	SELECT 'Verify Primary Email Address'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_UINotification
		WHERE IdUINotificationType = 5
			AND IdWebsite = 680
		)
	INSERT INTO Configuration_UINotification (
		IdUINotificationType
		,UINotificationName
		,UINotificationData
		,IdWebsite
		,AllowRead
		,AllowRemove
		)
	SELECT 5
		,'Verify Primary Email Address'
		,'{"Message":"You’ve received an email to verify your primary email address. Once verified, your username will be updated to the primary email address.","isLink":false,"className":"false","urlData":false}'
		,680
		,0
		,0

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM UINotificationType
		WHERE IdUINotificationType = 6
		)
	INSERT INTO UINotificationType (UINotificationName)
	SELECT 'Verify Amazon Primary Email Address'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_UINotification
		WHERE IdUINotificationType = 6
			AND IdWebsite = 680
		)
	INSERT INTO Configuration_UINotification (
		IdUINotificationType
		,UINotificationName
		,UINotificationData
		,IdWebsite
		,AllowRead
		,AllowRemove
		)
	SELECT 6
		,'Verify Amazon Primary Email Address'
		,'{"Message":"You’ve received an email from Amazon to verify your primary email address. Once verified, your username will be updated to the primary email address and your ability to send and receive emails through Velocity will be reactivated.","isLink":false,"className":"false","urlData":false}'
		,680
		,0
		,0