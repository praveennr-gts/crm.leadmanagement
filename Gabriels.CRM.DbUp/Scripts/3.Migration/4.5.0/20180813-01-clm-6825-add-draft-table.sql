IF EXISTS (
		SELECT *
		FROM sys.tables
		WHERE NAME = 'TemplateDrafts'
		)
	DROP TABLE TemplateDrafts

	CREATE TABLE TemplateDrafts (
		IdAppuser INT NOT NULL
		,IdTemplate INT
		,TemplateType INT NOT NULL
		,TemplateName VARCHAR(200)
		,TemplateContent VARCHAR(MAX)
		,DocumentMetaData VARCHAR(MAX)
		,LastSavedDate DATETIME DEFAULT(Getdate())
		)