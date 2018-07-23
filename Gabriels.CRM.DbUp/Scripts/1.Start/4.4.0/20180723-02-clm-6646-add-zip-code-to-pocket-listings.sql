IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Listing_PocketListing'
                 AND COLUMN_NAME = 'ZipCode') 
Alter table Listing_PocketListing Add ZipCode VARCHAR(50)