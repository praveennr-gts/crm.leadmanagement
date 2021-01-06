IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_AlertTypes'
			)
		)
BEGIN
	
	CREATE TABLE  Configuration_AlertTypes(IdAlertType INT, [Name] VARCHAR(300))

	INSERT INTO Configuration_AlertTypes(IdAlertType, [Name]) 
	SELECT 1,'New Listings'
	UNION ALL
	SELECT 2,'Open House'
	UNION ALL
	SELECT 3,'New Listings / Open House'
	UNION ALL
	SELECT 4,'Price Reduced'
	UNION ALL
	SELECT 5,'New Listings / Price Reduced'
	UNION ALL
	SELECT 6,'Open House / Price Reduced'
	UNION ALL
	SELECT 7,'New Listings / Price Reduced / Open House'

END
GO

IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_Website_AlertTypes'
			)
		)
BEGIN

	CREATE TABLE Configuration_Website_AlertTypes(IdWebsite INT, IdAlertType INT)

	INSERT INTO Configuration_Website_AlertTypes(IdWebsite, IdAlertType)
	SELECT 0,2
	UNION ALL
	SELECT 0,5
	UNION ALL
	SELECT 0,7

END
GO

IF EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'ListingAlerts'
                 AND COLUMN_NAME = 'AlertType') 
BEGIN
	EXEC sp_RENAME 'ListingAlerts.AlertType' , 'IdAlertType', 'COLUMN'
END				 
GO

IF EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'Configuration_ListingSearchTemplates'
                 AND COLUMN_NAME = 'AlertType') 
BEGIN
EXEC sp_RENAME 'Configuration_ListingSearchTemplates.AlertType' , 'IdAlertType', 'COLUMN'
END
GO

