IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_Region_Zipcode'
		)
BEGIN
	CREATE TABLE Configuration_Region_Zipcode (
		IdRegionZipcode INT IDENTITY(1, 1)
		,RegionIdWebsite INT 
		,RegionName VARCHAR(50)
		,Zipcode VARCHAR(10)
		)
END
GO


