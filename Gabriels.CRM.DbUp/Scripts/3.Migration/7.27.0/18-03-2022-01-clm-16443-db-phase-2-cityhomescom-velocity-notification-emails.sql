

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE Description = 'Property Website Not Purchased'
			AND IdNotificationType = 56
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		)
	SELECT 56
		,'Property Website Not Purchased'
END


GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation
		WHERE IdNotificationType = 56
			AND IdAccountGroup = 680
			AND IdEmailTemplate IN (
				SELECT IdEmailTemplate
				FROM EmailTemplate
				WHERE Name = 'CityHomesAgentFallbackNotification - PropertyWebsite'
				AND  IdAccountGroup = 680
				AND Active ='Y'
				)
		)
BEGIN
	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	SELECT 0
		,680
		,IdEmailTemplate
		,56
	FROM EmailTemplate
	WHERE Name = 'CityHomesAgentFallbackNotification - PropertyWebsite'
	AND  IdAccountGroup = 680
				AND Active ='Y'
END
GO