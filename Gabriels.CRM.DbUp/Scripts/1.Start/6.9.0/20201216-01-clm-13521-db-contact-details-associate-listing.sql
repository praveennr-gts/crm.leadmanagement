IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_ListingEntryTypes'
		)
BEGIN
	CREATE TABLE Configuration_ListingEntryTypes (
		IdWebsite INT NOT NULL
		,IdEntryType INT NOT NULL
		,[Name] VARCHAR(100) NOT NULL
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadRecordAssociation'
			AND COLUMN_NAME = 'IdEntryType'
		)
BEGIN
	ALTER TABLE LeadRecordAssociation ADD IdEntryType INT

	ALTER TABLE LeadRecordAssociation ADD CONSTRAINT DF_LeadRecordAssociation_IdEntryType DEFAULT 1
	FOR IdEntryType
	
END
GO
