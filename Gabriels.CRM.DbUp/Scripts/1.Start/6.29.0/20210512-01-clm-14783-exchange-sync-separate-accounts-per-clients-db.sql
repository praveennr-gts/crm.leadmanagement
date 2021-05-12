IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_ExchangeSync'
			)
		)
BEGIN
	CREATE TABLE Configuration_ExchangeSync (
		[IdWebsite] INT
		,[Key] NVARCHAR(MAX)
		)
END
GO