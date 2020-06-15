IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_StopLeadIncoming'
			AND COLUMN_NAME = 'PortfolioLeads'
		)
BEGIN
	ALTER TABLE Configuration_StopLeadIncoming ADD PortfolioLeads BIT
	
	UPDATE Configuration_StopLeadIncoming SET PortfolioLeads = 1 WHERE IdWebsite = 412
END
	

