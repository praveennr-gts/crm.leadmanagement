IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME = 'Configuration_PropertyWebsite'
		)
BEGIN
	CREATE TABLE Configuration_PropertyWebsite (
		IdWebsite INT
		,MonthsToExpiration INT
		)

	INSERT INTO Configuration_PropertyWebsite (
		IdWebsite
		,MonthsToExpiration
		)
	SELECT 274
		,12
	
	UNION ALL
	
	SELECT 279
		,12
	
	UNION ALL
	
	SELECT 536
		,12
	
	UNION ALL
	
	SELECT 0
		,6
END