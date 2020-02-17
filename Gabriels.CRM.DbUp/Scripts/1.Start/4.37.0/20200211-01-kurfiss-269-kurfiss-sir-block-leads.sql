IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME = 'Configuration_StopLeadIncoming'
		)
BEGIN
	CREATE TABLE Configuration_StopLeadIncoming(
		IdNo INT Identity(1,1)
		,IdWebsite INT
		,AllLeads BIT
		,IdAccount INT
		,IdAccountGroup INT
		,FromIdWebsite INT
		,IdLeadType INT
		)
END