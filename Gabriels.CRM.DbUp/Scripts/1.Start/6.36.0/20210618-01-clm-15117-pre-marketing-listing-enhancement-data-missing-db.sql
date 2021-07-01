IF NOT EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Listing_PocketListing'
                 AND COLUMN_NAME = 'BuiltYear') 
BEGIN
	
	ALTER TABLE Listing_PocketListing Add BuiltYear INT

END
GO

IF NOT EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Archive_Listing_PocketListing'
                 AND COLUMN_NAME = 'BuiltYear') 
BEGIN
	
	ALTER TABLE Archive_Listing_PocketListing Add BuiltYear INT

END
GO


