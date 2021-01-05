IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ElasticSearch'
			AND COLUMN_NAME = 'Enabled'
		)
	ALTER TABLE Configuration_ElasticSearch DROP COLUMN Enabled