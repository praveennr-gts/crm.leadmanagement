IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_EmailTemplates
		WHERE IdWebsite = 605
			AND IdEmailTemplateType = 10
		)
BEGIN
	INSERT INTO Configuration_EmailTemplates (
		IdWebsite
		,IdEmailTemplateType
		,ShowDefaultTemplates
		,ShowDefaultTemplatesForAgents
		)
	VALUES (
		605
		,10
		,0
		,0
		)
END
GO