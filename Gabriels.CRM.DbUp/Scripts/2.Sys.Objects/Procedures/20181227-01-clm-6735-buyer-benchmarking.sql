IF NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE Description = 'Showing'
		)
	AND NOT EXISTS (
		SELECT 1
		FROM ActivityType
		WHERE ActivityType = 133
		)
BEGIN
	INSERT INTO ActivityType (
		ActivityType
		,Description
		)
	SELECT 133
		,'Showing'
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'CampaignEmailImpressions'
			AND COLUMN_NAME = 'Region'
		)
	ALTER TABLE CampaignEmailImpressions ADD Region VARCHAR(200)