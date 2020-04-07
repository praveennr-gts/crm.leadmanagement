IF OBJECT_ID('Configuration_Report_Role') IS NULL
BEGIN
	CREATE TABLE dbo.Configuration_Report_Role  (
		IdReport INT,IdRole INT
		)
		
END

GO