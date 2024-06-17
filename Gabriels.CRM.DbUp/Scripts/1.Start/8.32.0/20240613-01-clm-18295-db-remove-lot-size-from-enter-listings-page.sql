IF EXISTS (SELECT TOP 1 1
               FROM   INFORMATION_SCHEMA.COLUMNS
               WHERE  TABLE_NAME = 'EnterListings_ManuallyEntered'
                      AND COLUMN_NAME = 'SqMeterLotSize')
  BEGIN
      ALTER TABLE EnterListings_ManuallyEntered
        DROP COLUMN SqMeterLotSize
  END
GO