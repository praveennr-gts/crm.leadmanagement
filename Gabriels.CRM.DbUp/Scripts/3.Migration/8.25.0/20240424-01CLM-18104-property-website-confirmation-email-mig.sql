IF NOT EXISTS (
		SELECT TOP 1 1 Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE idwebsite = 180
			AND IdNotificationType = 8
		)
BEGIN
	INSERT INTO Configuration_NotificationEmail_CarbonCopy_Recipients (
		IdWebsite
		,IdNotificationType
		,CCAddress
		,BCCAddress
		)
	SELECT 180
		,8
		,''
		,'michael@gabriels.net,tmorgan@gabriels.net,karthikbalaji@gabriels.net,praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net'
END
GO