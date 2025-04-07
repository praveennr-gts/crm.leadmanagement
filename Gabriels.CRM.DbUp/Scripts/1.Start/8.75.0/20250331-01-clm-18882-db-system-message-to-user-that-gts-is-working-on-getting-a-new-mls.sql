IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Velocity Add New MLS Notification'
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		,[IsActive]
		)
	SELECT 85
		,'Velocity Add New MLS Notification'
		,1
END
GO

IF dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment') = 'Development'
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM EventTemplateAssociation
			WHERE IdNotificationType = 85
			)
	BEGIN
		INSERT INTO EventTemplateAssociation (
			IdAccount
			,IdAccountGroup
			,IdEventType
			,IdEmailTemplate
			,IdNotificationType
			)
		SELECT 0
			,0
			,NULL
			,41181
			,85
	END

	UPDATE EmailTemplate
	SET IdAccount = 0
		,IdAccountGroup = 0
	WHERE IdEmailTemplate = 41181
END
GO

IF dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment') = 'Production'
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM EventTemplateAssociation
			WHERE IdNotificationType = 85
			)
	BEGIN
		INSERT INTO EventTemplateAssociation (
			IdAccount
			,IdAccountGroup
			,IdEventType
			,IdEmailTemplate
			,IdNotificationType
			)
		SELECT 0
			,0
			,NULL
			,88313
			,85
	END

	UPDATE EmailTemplate
	SET IdAccount = 0
		,IdAccountGroup = 0
	WHERE IdEmailTemplate = 88313
END