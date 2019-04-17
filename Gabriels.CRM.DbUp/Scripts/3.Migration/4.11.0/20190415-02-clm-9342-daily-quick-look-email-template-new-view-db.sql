IF NOT EXISTS (
		SELECT 1
		FROM EmailTemplateType
		WHERE IdEmailTemplateType = 80
		)
	INSERT INTO EmailTemplateType (
		IdEmailTemplateType
		,NAME
		,Description
		)
	SELECT 80
		,'Daily Quick Look Template'
		,'Daily Quick Look Template'
GO

UPDATE Configuration_Feature
SET Configuration = dbo.[fn_UpdateConfiguration](Configuration, 'enableDailyQuickLookEmail', 'true')
WHERE IdAccountGroup = 526