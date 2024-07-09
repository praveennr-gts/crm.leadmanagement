IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'BrokerWebsite_AdminUsers'
		)
BEGIN
	CREATE TABLE BrokerWebsite_AdminUsers (
		IdWebsite INT
		,IdAppuser INT
		)
END