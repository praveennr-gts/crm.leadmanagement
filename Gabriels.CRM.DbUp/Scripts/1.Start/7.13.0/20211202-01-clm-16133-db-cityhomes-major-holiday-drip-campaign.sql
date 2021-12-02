IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'DripMarketingWorkflow'
			AND COLUMN_NAME = 'IsRepeat'
		)
BEGIN
	ALTER TABLE DripMarketingWorkflow ADD IsRepeat BIT DEFAULT 0
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'RepeatedDripCamapigns'
		)
BEGIN
	CREATE TABLE RepeatedDripCamapigns (
		Id INT Identity(1, 1)
		,IdDripMarketingWorkflow INT
		,IdCampaign INT
		,IdAppUserContext INT
		,IdLead INT
		,CreatedBy VARCHAR(150)
		,DateCreated DATETIME
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'Archive_RepeatedDripCamapigns'
		)
BEGIN
	CREATE TABLE Archive_RepeatedDripCamapigns (
		Id INT
		,IdDripMarketingWorkflow INT
		,IdCampaign INT
		,IdAppUserContext INT
		,IdLead INT
		,CreatedBy VARCHAR(150)
		,DateCreated DATETIME
		)
END
GO