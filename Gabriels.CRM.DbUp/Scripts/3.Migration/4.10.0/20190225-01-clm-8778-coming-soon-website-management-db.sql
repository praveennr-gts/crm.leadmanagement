IF NOT EXISTS (
		SELECT 1
		FROM EmailTemplateType
		WHERE IdEmailTemplateType = 70
		)
	INSERT INTO EmailTemplateType (
		IdEmailTemplateType
		,NAME
		,Description
		)
	SELECT 70
		,'Coming Soon Property Website Template'
		,'Coming Soon Property Website Template'