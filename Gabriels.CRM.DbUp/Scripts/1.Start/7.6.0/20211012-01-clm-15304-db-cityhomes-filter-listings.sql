IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_AmenitiesType'
		)
BEGIN
	CREATE TABLE Configuration_AmenitiesType (IdAmenitiestype INT IDENTITY(1,1),Name VARCHAR(200),[Key] VARCHAR(200),IdWebsite INT)
END
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Finished Basement')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Finished Basement',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Garage Attached')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Garage Attached',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Garage Detached')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Garage Detached',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Off Street Parking')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Off Street Parking',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Public Parking')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Public Parking',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Assigned Parking')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Assigned Parking',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Above Ground Pool')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Above Ground Pool',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='In Ground Pool')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'In Ground Pool',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Clubhouse')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Clubhouse',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Elevator')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Elevator',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Master Bath')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Master Bath',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Exercise Room')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Exercise Room',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Fireplace')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Fireplace',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Privacy')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Privacy',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Security')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Security',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Walk-in Closets')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Walk-in Closets',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Wine Cellar')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Wine Cellar',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Lake Views')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Lake Views',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Central Air Conditioning')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Central Air Conditioning',0

IF NOT EXISTS(SELECT TOP 1 1 FROM Configuration_AmenitiesType WHERE Name='Ductless Air Conditioning')
INSERT INTO Configuration_AmenitiesType(Name,IdWebsite)
Select 'Ductless Air Conditioning',0

UPDATE Configuration_AmenitiesType
SET [Key]=Lower(dbo.[fn_GenerateSlug](NAME) + '-type')
WHERE [Key] IS NULL
