IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_EmailProcessStatus
		WHERE IdEmailProcessStatus = 8
		)
BEGIN
	INSERT INTO Configuration_EmailProcessStatus (
		IdEmailProcessStatus
		,[Name]
		)
	SELECT 8
		,'InProgress'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM CampaignEmailStatus
		WHERE IdValidationStatus = 2
		)
BEGIN
	INSERT INTO CampaignEmailStatus (
		IdValidationStatus
		,[Name]
		,[Description]
		)
	SELECT 2
		,'Email Not Sent'
		,'Campaign Email Not Sent'
END