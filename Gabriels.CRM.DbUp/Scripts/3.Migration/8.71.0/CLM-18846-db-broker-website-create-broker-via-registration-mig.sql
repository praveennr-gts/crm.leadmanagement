IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE Description = 'Broker Website Registration'
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 18
		,'Broker Website Registration'
		,1
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation
		WHERE IdAccountGroup = 0
			AND IdAccount = 0
			AND IdNotificationType = 18
		)
BEGIN
	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	SELECT 0
		,0
		,88053
		,18
END
GO

