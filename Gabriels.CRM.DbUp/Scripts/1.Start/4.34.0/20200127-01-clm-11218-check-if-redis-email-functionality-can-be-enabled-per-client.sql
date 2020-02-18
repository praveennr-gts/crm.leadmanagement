IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_RedisClients'
		)
BEGIN
		CREATE TABLE Configuration_RedisClients(IdNo INT Identity(1,1),IdWebsite INT)

END