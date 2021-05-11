


IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'LeadRecordAssociation'
			AND COLUMN_NAME IN (
				'ListingPrice'
				)
		)
BEGIN
	ALTER TABLE LeadRecordAssociation ADD ListingPrice MONEY

	
	ALTER TABLE LeadRecordAssociation ADD CONSTRAINT DF_LeadRecordAssociation_ListingPrice DEFAULT NULL
	FOR ListingPrice
END