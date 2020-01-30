IF OBJECT_ID('Configuration_DealSides') IS NULL
BEGIN
	CREATE TABLE Configuration_DealSides (
		IdWebsite INT NOT NULL
		,IdDealSide INT NOT NULL
		,Name NVARCHAR(100)
		)

	ALTER TABLE Configuration_DealSides ADD CONSTRAINT PK_Configuration_DealSides PRIMARY KEY (IdDealSide)
END
GO

INSERT INTO Configuration_DealSides (
	IdWebsite
	,IdDealSide
	,Name
	)
SELECT A.IdWebsite
	,A.IdDealSide
	,A.Name
FROM (
	SELECT 0 IdWebsite
		,1 IdDealSide
		,'Buy Side' Name
	
	UNION ALL
	
	SELECT 0 IdWebsite
		,2 IdDealSide
		,'List Side' Name
	
	UNION ALL
	
	SELECT 0 IdWebsite
		,3 IdDealSide
		,'Both Sides' Name
	
	UNION ALL
	
	SELECT 0 IdWebsite
		,4 IdDealSide
		,'Rentals - Tenant Side' Name
	
	UNION ALL
	
	SELECT 0 IdWebsite
		,5 IdDealSide
		,'Rentals - Landlord Side' Name
	
	UNION ALL
	
	SELECT 0 IdWebsite
		,6 IdDealSide
		,'Rentals - Both Sides' Name
	) A
LEFT JOIN Configuration_DealSides B ON A.IdDealSide = B.IdDealSide
WHERE B.IdDealSide IS NULL
GO
