IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_EnterListings_Representation'
		)
BEGIN
	CREATE TABLE [dbo].[Configuration_EnterListings_Representation] (
		[IdRep] [int]
		,[Name] [nvarchar](300)
		)

	INSERT INTO [Configuration_EnterListings_Representation] (
		[IdRep]
		,[Name]
		)
	SELECT 1
		,'Buyer Represented'
	
	UNION ALL
	
	SELECT 2
		,'Seller Represented'
	
	UNION ALL
	
	SELECT 3
		,'Buyer & Seller Represented'
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered'
			AND COLUMN_NAME = 'IdRepresentation'
		)
BEGIN
	ALTER TABLE EnterListings_ManuallyEntered ADD IdRepresentation INT
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'EnterListings_Edited'
			AND COLUMN_NAME = 'IdRepresentation'
		)
BEGIN
	ALTER TABLE EnterListings_Edited ADD IdRepresentation INT
END