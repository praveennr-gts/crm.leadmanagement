IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EmailTemplateListingAlertSubject')
CREATE TABLE EmailTemplateListingAlertSubject(IdEmailTemplate INT,Subject VARCHAR(500))