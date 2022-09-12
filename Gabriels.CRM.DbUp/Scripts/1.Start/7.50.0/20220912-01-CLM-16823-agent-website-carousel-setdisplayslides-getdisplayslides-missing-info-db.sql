IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsiteMediaCarousel_DisplayOption'
			AND COLUMN_NAME = 'AutoActivate'
		)
BEGIN

	ALTER TABLE AgentWebsiteMediaCarousel_DisplayOption
	Add AutoActivate BIT

END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsiteMediaCarousel_DisplayOption'
			AND COLUMN_NAME = 'AutoUpdateListings'
		)
BEGIN

	ALTER TABLE AgentWebsiteMediaCarousel_DisplayOption
	Add AutoUpdateListings BIT

END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'AgentWebsiteMediaCarousel_DisplayOption'
			AND COLUMN_NAME = 'UseMediaInRandomOrder'
		)
BEGIN

	ALTER TABLE AgentWebsiteMediaCarousel_DisplayOption
	Add UseMediaInRandomOrder BIT

END
GO