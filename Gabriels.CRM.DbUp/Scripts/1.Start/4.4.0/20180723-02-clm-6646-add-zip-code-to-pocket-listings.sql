IF NOT EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Listing_PocketListing'
                 AND COLUMN_NAME = 'ZipCode') 
ALTER TABLE Listing_PocketListing ADD ZipCode VARCHAR(50)