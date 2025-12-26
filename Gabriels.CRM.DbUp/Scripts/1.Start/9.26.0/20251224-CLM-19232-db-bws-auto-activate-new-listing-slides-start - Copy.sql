IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'BrokerWebsiteMediaCarousel_DisplayOption'
			AND COLUMN_NAME = 'AutoActivate'
		)
BEGIN
	ALTER TABLE BrokerWebsiteMediaCarousel_DisplayOption

	DROP COLUMN AutoActivate;
END