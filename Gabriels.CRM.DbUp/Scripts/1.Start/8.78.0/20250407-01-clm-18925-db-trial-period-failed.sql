IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Day One - Upon Accessing Tools'
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		,[IsActive]
		)
	SELECT 86
		,'Day One - Upon Accessing Tools'
		,1
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Day 11 - 72 Hours Before Trial Ends'
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		,[IsActive]
		)
	SELECT 87
		,'Day 11 - 72 Hours Before Trial Ends'
		,1
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Day 13 - 24 Hours Before Trial Ends'
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		,[IsActive]
		)
	SELECT 88
		,'Day 13 - 24 Hours Before Trial Ends'
		,1
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Day 14 - Final Day of Trial Period'
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		,[IsActive]
		)
	SELECT 89
		,'Day 14 - Final Day of Trial Period'
		,1
END
GO

IF dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment') = 'Development'
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM EventTemplateAssociation
			WHERE IdNotificationType = 86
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
			,41187
			,86
	END
	GO

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM EventTemplateAssociation
			WHERE IdNotificationType = 87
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
			,41189
			,87
	END
	GO

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM EventTemplateAssociation
			WHERE IdNotificationType = 88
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
			,41190
			,88
	END
	GO

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM EventTemplateAssociation
			WHERE IdNotificationType = 89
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
			,41191
			,89
	END
	GO

	UPDATE EmailTemplate
	SET IdAccount = 0
		,IdAccountGroup = 0
	WHERE IdEmailTemplate IN (
			41187
			,41189
			,41190
			,41191
			)
END
GO

IF dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment') = 'Production'
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM EventTemplateAssociation
			WHERE IdNotificationType = 86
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
			,88412
			,86
	END
	GO

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM EventTemplateAssociation
			WHERE IdNotificationType = 87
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
			,88413
			,87
	END
	GO

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM EventTemplateAssociation
			WHERE IdNotificationType = 88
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
			,88415
			,88
	END
	GO

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM EventTemplateAssociation
			WHERE IdNotificationType = 89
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
			,88416
			,89
	END
	GO

	UPDATE EmailTemplate
	SET IdAccount = 0
		,IdAccountGroup = 0
	WHERE IdEmailTemplate IN (
			88412
			,88413
			,88415
			,88416
			)
END