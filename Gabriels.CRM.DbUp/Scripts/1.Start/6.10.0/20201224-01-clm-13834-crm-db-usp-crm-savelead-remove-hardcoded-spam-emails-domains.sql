IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_SpamLeadInquiryEmailDomain'
				)
BEGIN
	CREATE TABLE Configuration_SpamLeadInquiryEmailDomain (
	IdSpamEmailDomain INT IDENTITY(1, 1)
	,IdAccountGroup INT
	,IdAccount INT
	,BlockEmailDomain VARCHAR(500)
	)
END
GO