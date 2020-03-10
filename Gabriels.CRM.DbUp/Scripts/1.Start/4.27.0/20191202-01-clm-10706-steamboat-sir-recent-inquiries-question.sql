IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_StopLeadIncoming')
CREATE TABLE Configuration_StopLeadIncoming(IdNo INT Identity(1,1),IdWebsite INT)