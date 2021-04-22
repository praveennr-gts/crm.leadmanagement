

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadRecordAssociation'
			AND COLUMN_NAME IN (
				'PropertyType'
				,'Bathroom'
				,'Bedroom'
				)
		)
BEGIN
	ALTER TABLE LeadRecordAssociation ADD PropertyType VARCHAR(50)
		,Bathroom VARCHAR(50)
		,Bedroom VARCHAR(50)

	ALTER TABLE LeadRecordAssociation ADD CONSTRAINT DF_LeadRecordAssociation_PropertyType DEFAULT NULL
	FOR PropertyType

	ALTER TABLE LeadRecordAssociation ADD CONSTRAINT DF_LeadRecordAssociation_Bathroom DEFAULT NULL
	FOR Bathroom

	ALTER TABLE LeadRecordAssociation ADD CONSTRAINT DF_LeadRecordAssociation_Bedroom DEFAULT NULL
	FOR Bedroom
END
GO


