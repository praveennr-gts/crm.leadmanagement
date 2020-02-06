IF OBJECT_ID('Configuration_DealSides') IS NULL
BEGIN
	CREATE TABLE [dbo].[Configuration_DealSides](
			[IdWebsite] [int] NOT NULL,
			[IdDealSide] [int] NOT NULL,
			[Name] [nvarchar](200) NULL,
			[Description] [nvarchar](200) NULL,
		)

	ALTER TABLE Configuration_DealSides ADD CONSTRAINT PK_Configuration_DealSides PRIMARY KEY (IdDealSide)
END
GO

INSERT INTO Configuration_DealSides (
	IdWebsite
	,IdDealSide
	,[Name]
	,[Description]
	)
SELECT A.IdWebsite
	,A.IdDealSide
	,A.[Name]
	,A.[Description]
FROM (
	SELECT 0 IdWebsite
		,1 IdDealSide
		,'Buy Side' [Name]
		,'Buy Side' [Description]
	
	UNION ALL
	
	SELECT 0 IdWebsite
		,2 IdDealSide
		,'List Side' [Name]
		,'List Side' [Description]
	
	UNION ALL
	
	SELECT 0 IdWebsite
		,3 IdDealSide
		,'Both Sides' [Name]
		,'Both Sides' [Description]
	
	UNION ALL
	
	SELECT 0 IdWebsite
		,4 IdDealSide
		,'Rentals - Tenant Side' [Name]
		,'Rentals - Tenant Side' [Description]
	
	UNION ALL
	
	SELECT 0 IdWebsite
		,5 IdDealSide
		,'Rentals - Landlord Side' [Name]
		,'Rentals - Landlord Side' [Description]
	
	UNION ALL
	
	SELECT 0 IdWebsite
		,6 IdDealSide
		,'Rentals - Both Sides' [Name]
		,'Rentals - Both Sides' [Description]
	) A
LEFT JOIN Configuration_DealSides B ON A.IdDealSide = B.IdDealSide
WHERE B.IdDealSide IS NULL
GO
