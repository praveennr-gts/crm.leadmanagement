IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_CorpRegionWebsiteMapping')
BEGIN

CREATE TABLE Configuration_CorpRegionWebsiteMapping(CorpIdWebsite INT,RegionIdWebsite INT)

END