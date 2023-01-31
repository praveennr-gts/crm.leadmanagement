IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'PropertyWebsiteEdits'
		)
BEGIN
	CREATE TABLE PropertyWebsiteEdits (
		[IdPropertyWebsite] [int] NOT NULL,
		[PropertyDetails] [nvarchar](max) NULL,
		[HomeScreenVideo] BIT NOT NULL
		)
END
GO