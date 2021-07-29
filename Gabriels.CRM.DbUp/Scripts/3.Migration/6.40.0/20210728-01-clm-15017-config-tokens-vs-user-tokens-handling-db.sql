IF EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplateToken
		WHERE Token = 'Year'
		)
BEGIN
	DELETE
	FROM EmailTemplateToken
	WHERE Token = 'Year'
END