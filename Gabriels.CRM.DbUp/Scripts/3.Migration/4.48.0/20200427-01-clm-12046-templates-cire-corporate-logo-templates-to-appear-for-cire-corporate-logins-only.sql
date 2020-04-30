IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_EmailTemplates
		WHERE IdWebsite = 170
			AND IdEmailTemplateType = 20
		)
BEGIN
	INSERT INTO Configuration_EmailTemplates (
		IdWebsite
		,IdEmailTemplateType
		,ShowDefaultTemplates
		,ShowDefaultTemplatesForAgents
		)
	VALUES (
		170
		,20
		,1
		,0
		)
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_EmailTemplates
		WHERE IdWebsite = 607
			AND IdEmailTemplateType = 20
		)
BEGIN
	INSERT INTO Configuration_EmailTemplates (
		IdWebsite
		,IdEmailTemplateType
		,ShowDefaultTemplates
		,ShowDefaultTemplatesForAgents
		)
	VALUES (
		607
		,20
		,0
		,0
		)
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_EmailTemplates
		WHERE IdWebsite = 600
			AND IdEmailTemplateType = 20
		)
BEGIN
	INSERT INTO Configuration_EmailTemplates (
		IdWebsite
		,IdEmailTemplateType
		,ShowDefaultTemplates
		,ShowDefaultTemplatesForAgents
		)
	VALUES (
		600
		,20
		,0
		,0
		)
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_EmailTemplates
		WHERE IdWebsite = 617
			AND IdEmailTemplateType = 20
		)
BEGIN
	INSERT INTO Configuration_EmailTemplates (
		IdWebsite
		,IdEmailTemplateType
		,ShowDefaultTemplates
		,ShowDefaultTemplatesForAgents
		)
	VALUES (
		617
		,20
		,0
		,0
		)
END