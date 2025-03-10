IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE Description = 'Broker Website Add Admin User'
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 17
		,'Broker Website Add Admin User'
		,1
END
GO

INSERT INTO EventTemplateAssociation (
	IdAccountGroup
	,IdAccount
	,IdEmailTemplate
	,IdNotificationType
	)
SELECT 0
	,0
	,87962
	,17