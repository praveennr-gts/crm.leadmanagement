IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'PropertyWebsiteRequest'
			AND COLUMN_NAME = 'StripeSessionId'
		)
BEGIN
	ALTER TABLE [dbo].[PropertyWebsiteRequest] ADD [StripeSessionId] VARCHAR(100) 
END
