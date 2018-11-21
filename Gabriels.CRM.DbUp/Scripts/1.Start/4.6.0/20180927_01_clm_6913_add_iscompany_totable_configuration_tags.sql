IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Configuration_Tags'
                 AND COLUMN_NAME = 'IsCompany') 
Alter Table Configuration_Tags add IsCompany BIT DEFAULT(0)