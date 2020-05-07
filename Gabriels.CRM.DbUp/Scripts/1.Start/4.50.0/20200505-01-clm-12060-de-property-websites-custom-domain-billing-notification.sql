IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PropertyWebsite'
			AND COLUMN_NAME = 'DateAddedInitialDedicatedDomain'
		)
BEGIN
	ALTER TABLE Listing_PropertyWebsite ADD DateAddedInitialDedicatedDomain DATETIME
END
GO
