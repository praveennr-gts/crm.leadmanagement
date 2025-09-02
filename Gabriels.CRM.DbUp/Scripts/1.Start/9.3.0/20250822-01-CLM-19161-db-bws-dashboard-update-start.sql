IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'BrokerWebsite_TrialPeriod'
			AND COLUMN_NAME = 'IsBrokerWebsiteVisited'
		)
BEGIN
	ALTER TABLE BrokerWebsite_TrialPeriod ADD IsBrokerWebsiteVisited BIT DEFAULT(0)
END
GO
