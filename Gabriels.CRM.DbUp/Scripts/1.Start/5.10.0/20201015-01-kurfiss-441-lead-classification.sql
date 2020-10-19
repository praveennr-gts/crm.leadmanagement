IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_SpamLeadInquiryMessages'
		)
BEGIN
	CREATE TABLE Configuration_SpamLeadInquiryMessages (
		IdSpamMessage INT Identity(1, 1)
		,IdAccountGroup INT
		,IdAccount INT
		,BlockMessageContent NVARCHAR(500)
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_LeadConversion_ContactTypes'
			AND COLUMN_NAME = 'IdLeadType'
		)
BEGIN
	ALTER TABLE Configuration_LeadConversion_ContactTypes ADD IdLeadType INT
END