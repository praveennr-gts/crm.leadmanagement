IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings')
CREATE TABLE Configuration_Website_Settings(IdWebsite INT,ListingsQueryAccountFilterType INT)

