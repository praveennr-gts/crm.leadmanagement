IF NOT EXISTS (
		SELECT 1
		FROM EmailTemplateListingAlertSubject
		WHERE IdEmailTemplate = 46332
		)
BEGIN
	INSERT INTO EmailTemplateListingAlertSubject
	SELECT 46332
		,'Listing Alert - Curated for you on {{Date}}'
END