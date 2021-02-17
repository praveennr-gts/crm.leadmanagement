IF NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Log_StoredProcedure_Call'
			)
BEGIN

CREATE TABLE Log_StoredProcedure_Call (
		IdNo INT Identity(1, 1)
		,StoredProcedureName VARCHAR(300)
		,CallDate DATETIME DEFAULT(GetDate())
		,IP_Address VARCHAR(200)
		,IdNotificationType INT
		)
	END