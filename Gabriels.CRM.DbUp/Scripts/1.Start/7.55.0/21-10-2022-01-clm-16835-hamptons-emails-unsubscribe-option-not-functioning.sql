

IF NOT EXISTS (
		SELECT *
		FROM sys.tables
		WHERE name = 'Configuration_Disclaimer_IdWebSite'
		)
BEGIN
	CREATE TABLE Configuration_Disclaimer_IdWebSite (
		IdWebSite INT UNIQUE NOT NULL
		,Disclaimer NVARCHAR(500)
		)
END
GO
