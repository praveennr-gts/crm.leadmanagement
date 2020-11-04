IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_ActivityLogTag_Mapping'
		)
BEGIN
	CREATE TABLE Configuration_ActivityLogTag_Mapping (
	    IdWebsite INT
		,ActivityType INT
		,IdTag INT
		)

	ALTER TABLE Configuration_ActivityLogTag_Mapping ADD CONSTRAINT FK_Configuration_ActivityLogTag_Mapping_ActivityType FOREIGN KEY (ActivityType) REFERENCES ActivityType (ActivityType)

	ALTER TABLE Configuration_ActivityLogTag_Mapping ADD CONSTRAINT FK_Configuration_ActivityLogTag_Mapping_IdTag FOREIGN KEY (IdTag) REFERENCES Configuration_Tags (IdTag)
END
GO
