IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'Archive_Saved_Searches_Listings'
		)
BEGIN
	CREATE TABLE Archive_Saved_Searches_Listings (
		Id NUMERIC NOT NULL
		,IdClient INT
		,EntryType NVARCHAR(100)
		,Channel NVARCHAR(50)
		,IdUser INT
		,CallString NVARCHAR(4000)
		,Title NVARCHAR(400)
		,IdWebsite INT
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'Saved_Searches_Listings'
		)
BEGIN
	CREATE TABLE Saved_Searches_Listings (
		Id NUMERIC NOT NULL
		,IdClient INT
		,EntryType NVARCHAR(100)
		,Channel NVARCHAR(50)
		,IdUser INT
		,CallString NVARCHAR(4000)
		,Title NVARCHAR(400)
		,IdWebsite INT
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = N'Configuration_SavedSearchesListings_Notifications'
		)
BEGIN
	CREATE TABLE Configuration_SavedSearchesListings_Notifications (
		IdWebsite INT
		,IsEnabled BIT
		)
END
GO