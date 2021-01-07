IF EXISTS (SELECT 1
               FROM   INFORMATION_SCHEMA.COLUMNS
               WHERE  TABLE_NAME = 'Listing_PropertyWebsite'
                      AND COLUMN_NAME = 'SiteSettings'
                      )
  BEGIN
      ALTER TABLE Listing_PropertyWebsite
        DROP COLUMN SiteSettings
  END
GO

IF EXISTS (SELECT 1
               FROM   INFORMATION_SCHEMA.COLUMNS
               WHERE  TABLE_NAME = 'Listing_PropertyWebsite_Log'
                      AND COLUMN_NAME = 'SiteSettings'
                      )
  BEGIN
      ALTER TABLE Listing_PropertyWebsite_Log
        DROP COLUMN SiteSettings
  END
GO

IF EXISTS (SELECT 1
               FROM   INFORMATION_SCHEMA.COLUMNS
               WHERE  TABLE_NAME = 'Archive_Listing_PropertyWebsite'
                      AND COLUMN_NAME = 'SiteSettings'
                      )
  BEGIN
      ALTER TABLE Archive_Listing_PropertyWebsite
        DROP COLUMN SiteSettings
  END
GO