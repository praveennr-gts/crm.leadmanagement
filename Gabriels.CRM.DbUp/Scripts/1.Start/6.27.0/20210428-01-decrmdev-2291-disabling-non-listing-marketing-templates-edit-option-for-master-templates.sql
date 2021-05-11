IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_EmailTemplate_AllowUpdate'
		)
BEGIN
	CREATE TABLE Configuration_EmailTemplate_AllowUpdate (IdEmailTemplate INT,IdRole INT)
END
GO