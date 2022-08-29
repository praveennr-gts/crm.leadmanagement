IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Velocity CRM Not Purchased'
			AND IdNotificationType = 59
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	SELECT 59
		,'Velocity CRM Not Purchased'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Agent Website Not Purchased'
			AND IdNotificationType = 60
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	SELECT 60
		,'Agent Website Not Purchased'
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Your Follow Up List Daily'
			AND IdNotificationType = 61
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	SELECT 61
		,'Your Follow Up List Daily'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Your Follow Up List Weekly'
			AND IdNotificationType = 62
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	SELECT 62
		,'Your Follow Up List Weekly'
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Your Follow Up List Monthly'
			AND IdNotificationType = 63
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	SELECT 63
		,'Your Follow Up List Monthly'
END
GO
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Velocity CRM Welcome'
			AND IdNotificationType = 64
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		)
	SELECT 64
		,'Velocity CRM Welcome'
END
GO

UPDATE NotificationType SET IsActive = 0
WHERE Description IN (
'Support'
,'Lead Conflict'
,'New Listing SMS Notification'
,'Project Management Notifications'
,'Data Link Model Notification'
,'AE - Confirmation Receipt'
,'AE - Reassign Task'
,'AE - Staff Routing Confirmation'
,'AE - Submission on Task'
,'AE - Ticket Created'
,'AE - Ticket Updated'
,'AE - Ticket Inactivity Over 24 hours'
,'PMP- New listing Notification'
)

GO
