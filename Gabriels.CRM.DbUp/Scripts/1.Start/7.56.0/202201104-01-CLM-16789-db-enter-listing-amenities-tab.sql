IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'EnterListings_ManuallyEntered_Amenities'
		)
BEGIN
	CREATE TABLE EnterListings_ManuallyEntered_Amenities (
		IdAccountGroup INT NOT NULL
		,IdAccount INT NOT NULL
		,IdListing NVARCHAR(100) NOT NULL
		,IdCode INT NOT NULL
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'EnterListings_Edited_Amenities'
		)
BEGIN
	CREATE TABLE EnterListings_Edited_Amenities (
		IdAccountGroup INT NOT NULL
		,IdAccount INT NOT NULL
		,IdListing NVARCHAR(100) NOT NULL
		,IdCode INT NOT NULL
		)
END
GO
