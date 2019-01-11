IF NOT EXISTS (
		SELECT 1
		FROM EmailTemplateType
		WHERE IdEmailTemplateType = 1020
		)
	INSERT INTO EmailTemplateType
	SELECT 1020
		,'City Realty'
		,'City Realty Email Templates'