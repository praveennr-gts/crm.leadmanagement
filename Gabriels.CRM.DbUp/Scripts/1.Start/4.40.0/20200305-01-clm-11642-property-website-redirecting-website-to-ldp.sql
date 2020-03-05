IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PropertyWebsite'
			AND COLUMN_NAME = 'EnableRedirect'
		)
BEGIN
	ALTER TABLE Listing_PropertyWebsite ADD EnableRedirect BIT

	EXEC ('UPDATE Listing_PropertyWebsite SET EnableRedirect = 1 WHERE IdListing LIKE ''536-%''')
END
GO
