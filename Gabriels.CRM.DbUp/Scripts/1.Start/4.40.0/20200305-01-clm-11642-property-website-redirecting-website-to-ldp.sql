IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PropertyWebsite'
			AND COLUMN_NAME = 'EnableRedirect'
		)
BEGIN
	ALTER TABLE Listing_PropertyWebsite

	DROP COLUMN EnableRedirect
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Listing_PropertyWebsite'
			AND COLUMN_NAME = 'RedirectURL'
		)
BEGIN
	ALTER TABLE Listing_PropertyWebsite ADD RedirectURL VARCHAR(500)

	EXEC ('UPDATE Listing_PropertyWebsite SET RedirectURL = ''https://www.johndaugherty.com/id/''+IdListing WHERE IdListing LIKE ''536-%''')
END
GO

