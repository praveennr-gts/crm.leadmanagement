IF OBJECT_ID('FavoriteEmailTemplates') IS NULL
BEGIN
	CREATE TABLE FavoriteEmailTemplates (
		IdAppUser INT NOT NULL
		,IdEmailTemplate INT NOT NULL		
		)

	ALTER TABLE FavoriteEmailTemplates ADD CONSTRAINT FK_FavoriteEmailTemplates FOREIGN KEY (IdEmailTemplate) REFERENCES EmailTemplate (IdEmailTemplate)
END
GO
