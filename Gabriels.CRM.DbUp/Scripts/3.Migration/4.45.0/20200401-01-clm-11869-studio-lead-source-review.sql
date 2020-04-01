IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_WebsiteLeadTypes
		WHERE IdWebsite = 526
			AND [Name] = 'Web'
		)
BEGIN
	DELETE
	FROM Configuration_WebsiteLeadTypes
	WHERE [Name] = 'Elliman.com'
		AND IdWebsite = 526

	UPDATE Configuration_WebsiteLeadTypes
	SET [Name] = 'elliman.com'
		,[Key] = 'ellimancom'
	WHERE IdWebsite = 526
		AND [Name] = 'Web'
END
GO
