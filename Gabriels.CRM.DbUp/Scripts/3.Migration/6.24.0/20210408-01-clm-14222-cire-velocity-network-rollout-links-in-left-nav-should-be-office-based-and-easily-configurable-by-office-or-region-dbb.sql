IF NOT EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Configuration_MenuLinks'
                 AND COLUMN_NAME = 'AccountHierarchy') 

BEGIN
	ALTER TABLE configuration_menulinks Add AccountHierarchy NVARCHAR(300)
END
GO

IF  EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Configuration_MenuLinks'
                 AND COLUMN_NAME = 'AccountHierarchy') 

BEGIN
	
	UPDATE configuration_menulinks SET AccountHierarchy = '170/165/2/169/170' WHERE IdWebsite = 170
	UPDATE configuration_menulinks SET AccountHierarchy = '10/10/11/2144/2190/103' WHERE IdWebsite = 258
	UPDATE configuration_menulinks SET AccountHierarchy = '10/10/11/2144/2190/118' WHERE IdWebsite = 280
	UPDATE configuration_menulinks SET AccountHierarchy = '567/567/1' WHERE IdWebsite = 567
	UPDATE configuration_menulinks SET AccountHierarchy = '10/10/11/2144/2190/106' WHERE IdWebsite = 288
	UPDATE configuration_menulinks SET AccountHierarchy = '10/10/11/2144/2190/51' WHERE IdWebsite = 406
	UPDATE configuration_menulinks SET AccountHierarchy = '10/10/11/2144/2190/2746' WHERE IdWebsite = 412
	UPDATE configuration_menulinks SET AccountHierarchy = '585/585/1' WHERE IdWebsite = 585
	UPDATE configuration_menulinks SET AccountHierarchy = '598/598/1' WHERE IdWebsite = 598
	UPDATE configuration_menulinks SET AccountHierarchy = '10/10/11/2144/2190/83246' WHERE IdWebsite = 561

END
GO
