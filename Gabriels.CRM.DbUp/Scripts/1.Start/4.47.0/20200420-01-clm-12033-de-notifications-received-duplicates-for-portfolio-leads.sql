IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME = 'Configuration_WebsiteNonAgentIdAccount'
		)
BEGIN
	CREATE TABLE Configuration_WebsiteNonAgentIdAccount (
		Id INT Identity(1, 1)
		,IdWebsite INT
		,IdAccountGroup INT
		,IdAccount INT
		)

	INSERT INTO Configuration_WebsiteNonAgentIdAccount (
		IdWebsite
		,IdAccountGroup
		,IdAccount
		)
	SELECT 526
		,526
		,1
	
	UNION ALL
	
	SELECT 170
		,170
		,170
END