-- If we haven't convert it yet
IF NOT EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Listing_PocketListing'
                 AND COLUMN_NAME = 'Active'
				 AND DATA_TYPE = 'bit')

BEGIN TRANSACTION 
	EXEC sp_RENAME 'Listing_PocketListing.Active' , 'ActiveTemp', 'COLUMN' -- rename existing column to activetemp
	GO
	ALTER TABLE Listing_PocketListing ADD Active BIT NOT NULL CONSTRAINT active_temp_constraint DEFAULT 0 -- add active column with the desired type
	GO
	UPDATE Listing_PocketListing SET Active = (CASE WHEN ActiveTemp = 'Y' THEN 1 ELSE 0 END ); -- update the value 
	GO
	ALTER TABLE Listing_PocketListing DROP CONSTRAINT active_temp_constraint -- drop default constraint
	GO	
	ALTER TABLE Listing_PocketListing DROP COLUMN ActiveTemp -- drop temp column
	GO	
COMMIT TRANSACTION
GO