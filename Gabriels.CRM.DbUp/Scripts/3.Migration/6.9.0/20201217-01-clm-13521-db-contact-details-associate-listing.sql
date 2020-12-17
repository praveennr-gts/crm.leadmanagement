IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ListingEntryTypes
		WHERE IdWebsite = 0
		)
BEGIN
	INSERT INTO Configuration_ListingEntryTypes (
		IdWebsite
		,IdEntryType
		,[Name]
		)
	SELECT 0
		,1
		,'Inquiry'
	
	UNION ALL
	
	SELECT 0
		,2 
		,'Manually Added'
END

UPDATE LeadRecordAssociation
SET IdEntryType = 2
WHERE ReferrerUrl IS NULL AND IdEntryType IS NULL

UPDATE LeadRecordAssociation
SET IdEntryType = 1
WHERE IdEntryType IS NULL
GO
