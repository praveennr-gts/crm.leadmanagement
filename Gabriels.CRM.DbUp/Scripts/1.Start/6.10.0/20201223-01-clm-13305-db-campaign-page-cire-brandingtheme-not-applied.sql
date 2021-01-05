IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'Configuration_PreviewCampaignTemplate'
		)
BEGIN
	CREATE TABLE Configuration_PreviewCampaignTemplate (
		IdWebsite INT
		,Template NVARCHAR(MAX)
		)
END
GO

