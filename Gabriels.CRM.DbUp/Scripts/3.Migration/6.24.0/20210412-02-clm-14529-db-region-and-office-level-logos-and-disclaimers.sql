IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplateToken
		WHERE Token = 'Disclaimer'
		)
	INSERT INTO EmailTemplateToken (
		Token
		,Description
		)
	SELECT 'Disclaimer'
		,'Disclaimer'