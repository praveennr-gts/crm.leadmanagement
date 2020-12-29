IF NOT EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplateToken
		WHERE Token = 'Year'
		)
BEGIN
	INSERT INTO EmailTemplateToken (
		Token
		,Description
		)
	VALUES (
		'Year'
		,'Current Year'
		)
END
GO
