IF NOT EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'EnterListings_ManuallyEntered'
                 AND COLUMN_NAME = 'IsFeed') 
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered
	Add IsFeed [bit]
END
GO

IF EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'EnterListings_ManuallyEntered'
                 AND COLUMN_NAME = 'IsFeed') 
BEGIN
	UPDATE EnterListings_ManuallyEntered
	SET IsFeed = 0
	WHERE IdAccountgroup = 756
END