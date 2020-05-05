IF NOT EXISTS (
		SELECT 1
		FROM Configuration_EventType
		WHERE Name = 'SocialMediaTemplateCreated'
		)
	INSERT INTO Configuration_EventType (
		Name
		,Section
		)
	SELECT 'SocialMediaTemplateCreated'
		,'Templates'
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_EventType
		WHERE Name = 'SocialMediaTemplateDownloaded'
		)
	INSERT INTO Configuration_EventType (
		Name
		,Section
		)
	SELECT 'SocialMediaTemplateDownloaded'
		,'Templates'
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_EventType
		WHERE Name = 'PrintTemplateDownloaded'
		)
	INSERT INTO Configuration_EventType (
		Name
		,Section
		)
	SELECT 'PrintTemplateDownloaded'
		,'Templates'