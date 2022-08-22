

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation A
		INNER JOIN NotificationType B ON B.IdNotificationType = A.IdNotificationType
		INNER JOIN EmailTemplate E ON E.IdEmailTemplate = A.IdEmailTemplate
		WHERE A.IdAccountGroup = 680
			AND B.Description = 'Velocity CRM Not Purchased'
			AND E.Name = 'CityHomesAgentFallbackNotification - VelocityCRM'
			AND E.Active = 'Y'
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
		,59
	FROM EmailTemplate
	WHERE Name = 'CityHomesAgentFallbackNotification - VelocityCRM'
	AND Active = 'Y'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation A
		INNER JOIN NotificationType B ON B.IdNotificationType = A.IdNotificationType
		INNER JOIN EmailTemplate E ON E.IdEmailTemplate = A.IdEmailTemplate
		WHERE A.IdAccountGroup = 680
			AND B.Description = 'Agent Website Not Purchased'
			AND E.Name = 'CityHomesAgentFallbackNotification - VelocityCRM'
			AND  E.Active = 'Y'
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
		,60
	FROM EmailTemplate
	WHERE Name = 'CityHomesAgentFallbackNotification - VelocityCRM'
		AND IdAccountGroup = 680
		AND Active = 'Y'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation A
		INNER JOIN NotificationType B ON B.IdNotificationType = A.IdNotificationType
		INNER JOIN EmailTemplate E ON E.IdEmailTemplate = A.IdEmailTemplate
		WHERE A.IdAccountGroup = 680
			AND B.Description = 'Your Follow Up List Daily'
			AND E.Name = 'Your Follow Up List Daily'
			AND E.Active = 'Y'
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
		,61
	FROM EmailTemplate
	WHERE Name = 'Your Follow Up List Daily'
		AND IdAccountGroup = 680
		AND Active = 'Y'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation A
		INNER JOIN NotificationType B ON B.IdNotificationType = A.IdNotificationType
		INNER JOIN EmailTemplate E ON E.IdEmailTemplate = A.IdEmailTemplate
		WHERE A.IdAccountGroup = 680
			AND B.Description = 'Your Follow Up List Weekly'
			AND E.Name = 'Your Follow Up List Weekly'
			AND E.Active = 'Y'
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
		,62
	FROM EmailTemplate
	WHERE Name = 'Your Follow Up List Weekly'
		AND IdAccountGroup = 680
		AND Active = 'Y'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation A
		INNER JOIN NotificationType B ON B.IdNotificationType = A.IdNotificationType
		INNER JOIN EmailTemplate E ON E.IdEmailTemplate = A.IdEmailTemplate
		WHERE A.IdAccountGroup = 680
			AND B.Description = 'Your Follow Up List Monthly'
			AND E.Name = 'Your Follow Up List Monthly'
			AND E.Active = 'Y'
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
		,63
	FROM EmailTemplate
	WHERE Name = 'Your Follow Up List Monthly'
		AND IdAccountGroup = 680
		AND Active = 'Y'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation A
		INNER JOIN NotificationType B ON B.IdNotificationType = A.IdNotificationType
		INNER JOIN EmailTemplate E ON E.IdEmailTemplate = A.IdEmailTemplate
		WHERE A.IdAccountGroup = 680
			AND B.Description = 'Velocity CRM Welcome'
			AND E.Name = 'Velocity CRM Welcome'
			AND Active = 'Y'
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
		,64
	FROM EmailTemplate
	WHERE Name = 'Velocity CRM Welcome'
		AND IdAccountGroup = 680
		AND Active = 'Y'
END

