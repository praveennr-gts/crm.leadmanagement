IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_ClientAddress')
CREATE TABLE Configuration_ClientAddress(IdAccountGroup INT,IdAccount INT,IdRegion INT,[Address] NVARCHAR(300))