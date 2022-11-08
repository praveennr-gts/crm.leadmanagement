IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Report_Configuration'
			AND COLUMN_NAME = 'IsDisplay'
		)
BEGIN
	ALTER TABLE Report_Configuration ADD IsDisplay INT NOT NULL DEFAULT(0)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Report_Configuration'
			AND COLUMN_NAME = 'IsPrint'
		)
BEGIN
	ALTER TABLE Report_Configuration ADD IsPrint INT NOT NULL DEFAULT(0)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Report_Configuration'
			AND COLUMN_NAME = 'IsSendNotification'
		)
BEGIN
	ALTER TABLE Report_Configuration ADD IsSendNotification INT NOT NULL DEFAULT(0)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Report_Configuration'
			AND COLUMN_NAME = 'IsDisplay'
		)
BEGIN
	UPDATE Report_Configuration
	SET IsDisplay = 1
	WHERE REPORTNAME IN (
			'E-Team Broker Stats Report'
			,'E-Team Referral Report'
			,'ETeam Company Lead Report'
			,'ETeam Referral Report - Deals'
			)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Report_Configuration'
			AND COLUMN_NAME = 'IsPrint'
		)
BEGIN
	UPDATE Report_Configuration
	SET IsPrint = 1
	WHERE REPORTNAME IN (
			'E-Team Broker Stats Report'
			,'E-Team Referral Report'
			,'ETeam Company Lead Report'
			,'ETeam Referral Report - Deals'
			)
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Report_Configuration'
			AND COLUMN_NAME = 'IsSendNotification'
		)
BEGIN
	UPDATE Report_Configuration
	SET IsSendNotification = 1
	WHERE REPORTNAME IN (
			'E-Team Broker Stats Report'
			,'E-Team Referral Report'
			,'ETeam Company Lead Report'
			,'ETeam Referral Report - Deals'
			)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM NotificationType
		WHERE [Description] = 'Request Reports Download'
		)
BEGIN
	INSERT INTO NotificationType (
		IdNotificationType
		,[Description]
		,IsActive
		)
	SELECT 65
		,'Request Reports Download'
		,1
END