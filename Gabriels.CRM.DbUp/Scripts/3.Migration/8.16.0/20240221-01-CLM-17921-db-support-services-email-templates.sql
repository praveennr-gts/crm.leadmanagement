IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 71
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 71
		,'Request Submission Confirmation - Agent'
		,1
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 72
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 72
		,'Request Submission Confirmation - Support Member'
		,1
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 73
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 73
		,'Service Request Approved - Agent'
		,1
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 74
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 74
		,'Service Request Approved - Support Member'
		,1
END
GO
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 75
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 75
		,'Service Request Declined - Agent'
		,1
END
GO
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 76
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 76
		,'Service Request Declined - Support Member'
		,1
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 77
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 77
		,'Custom Request Approved - Agent'
		,1
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 78
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 78
		,'Custom Request Approved - Support Member'
		,1
END
GO
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 79
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 79
		,'Custom Request Declined - Agent'
		,1
END
GO
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 80
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 80
		,'Custom Request Declined - Support Member'
		,1
END
GO
IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE IdNotificationType = 81
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,Description
		,IsActive
		)
	SELECT 81
		,'Replied Your Request - Agent'
		,1
END
GO

