IF (
		EXISTS (
			SELECT name
			FROM master.dbo.sysdatabases
			WHERE name = 'CRM_Dev'
			)
		)
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Auxiliary_Agent
			WHERE AgentEmail = 'decityrealty-manager'
			)
	BEGIN
		INSERT INTO Auxiliary_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,Active
			)
		SELECT 'Brokers'
			,537
			,526
			,526
			,'537-AUXCityRealtyManager'
			,'City Realty'
			,'Manager'
			,'decityrealty-manager'
			,'Y';
	END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Auxiliary_Agent
			WHERE AgentEmail = 'declearingcenter-manager'
			)
	BEGIN
		INSERT INTO Auxiliary_Agent (
			AdminGroup
			,IdAccount
			,IdAccountGroup
			,IdWebsite
			,IdAgent
			,AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,Active
			)
		SELECT 'Brokers'
			,537
			,526
			,526
			,'537-AUXClearingCenterManager'
			,'Clearing Center'
			,'Manager'
			,'declearingcenter-manager'
			,'Y';
	END

	UPDATE a
	SET a.Idrecord = b.IdAgent
	FROM AppUser a
	INNER JOIN Auxiliary_Agent b ON a.email = b.AgentEmail
	WHERE a.IdAppUser IN (
			1795
			,1796
			)
		AND ISNULL(a.IdRecord, '') = ''
END