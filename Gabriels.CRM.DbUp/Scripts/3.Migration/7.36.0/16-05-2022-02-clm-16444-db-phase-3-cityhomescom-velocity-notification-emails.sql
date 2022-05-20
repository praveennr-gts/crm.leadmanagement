DECLARE @IdNotificationType INT

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation a
		JOIN EmailTemplate t ON a.IdEmailTemplate = t.IdEmailTemplate
		JOIN NotificationType N ON N.IdNotificationType = a.IdNotificationType
		WHERE t.IdAccountGroup = 680
			AND Name = 'Contact Upload completion'
			AND t.Active = 'Y'
			AND N.Description = 'ContactType Tag Notification'
		)
BEGIN
	SELECT @IdNotificationType = IdNotificationType
	FROM NotificationType
	WHERE Description = 'ContactType Tag Notification'

	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	SELECT 0
		,IdAccountGroup
		,IdEmailTemplate
		,@IdNotificationType
	FROM EmailTemplate
	WHERE IdAccountGroup = 680
		AND Name = 'Contact Upload completion'
		AND Active = 'Y'
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation a
		JOIN EmailTemplate t ON a.IdEmailTemplate = t.IdEmailTemplate
		JOIN NotificationType N ON N.IdNotificationType = a.IdNotificationType
		WHERE t.IdAccountGroup = 680
			AND Name = 'Download Contacts'
			AND t.Active = 'Y'
			AND Description = 'Request Contacts Download'
		)
BEGIN
	SELECT @IdNotificationType = IdNotificationType
	FROM NotificationType
	WHERE Description = 'Request Contacts Download'

	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	SELECT 0
		,IdAccountGroup
		,IdEmailTemplate
		,@IdNotificationType
	FROM EmailTemplate
	WHERE IdAccountGroup = 680
		AND Name = 'Download Contacts'
		AND Active = 'Y'
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation a
		JOIN EmailTemplate t ON a.IdEmailTemplate = t.IdEmailTemplate
		JOIN NotificationType N ON N.IdNotificationType = a.IdNotificationType
		WHERE t.IdAccountGroup = 680
			AND Name = 'Matching buyer for a listing'
			AND t.Active = 'Y'
			AND Description = 'Contact Type Match Notification'
		)
BEGIN
	SELECT @IdNotificationType = IdNotificationType
	FROM NotificationType
	WHERE Description = 'Contact Type Match Notification'

	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	SELECT 0
		,IdAccountGroup
		,IdEmailTemplate
		,@IdNotificationType
	FROM EmailTemplate
	WHERE IdAccountGroup = 680
		AND Name = 'Matching buyer for a listing'
		AND Active = 'Y'
END

IF EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation a
		JOIN EmailTemplate t ON a.IdEmailTemplate = t.IdEmailTemplate
		JOIN NotificationType N ON N.IdNotificationType = a.IdNotificationType
		WHERE t.IdAccountGroup = 680
			AND Name = 'Congratulations on purchasing your first Property Website'
			AND t.Active = 'Y'
			AND Description = 'Post Purchase Welcome Email - Property Website Notification'
		)
BEGIN
	DELETE
	FROM EventTemplateAssociation
	WHERE IdAccountGroup = 680
		AND IdNotificationType = 53
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation a
		JOIN EmailTemplate t ON a.IdEmailTemplate = t.IdEmailTemplate
		JOIN NotificationType N ON N.IdNotificationType = a.IdNotificationType
		WHERE t.IdAccountGroup = 680
			AND Name = 'Velocity CRM Welcome'
			AND t.Active = 'Y'
			AND Description = 'Post Purchase Welcome Email - Property Website Notification'
		)
BEGIN
	SELECT @IdNotificationType = IdNotificationType
	FROM NotificationType
	WHERE Description = 'Post Purchase Welcome Email - Property Website Notification'

	INSERT INTO EventTemplateAssociation (
		IdAccount
		,IdAccountGroup
		,IdEmailTemplate
		,IdNotificationType
		)
	SELECT 0
		,IdAccountGroup
		,IdEmailTemplate
		,@IdNotificationType
	FROM EmailTemplate
	WHERE IdAccountGroup = 680
		AND Name = 'Velocity CRM Welcome'
		AND Active = 'Y'
END