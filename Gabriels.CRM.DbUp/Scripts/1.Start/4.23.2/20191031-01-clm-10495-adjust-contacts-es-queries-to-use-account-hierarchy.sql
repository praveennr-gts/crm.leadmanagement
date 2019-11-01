IF OBJECT_ID('Cache_Websites_AccountHierarchy') IS NULL
CREATE TABLE dbo.Cache_Websites_AccountHierarchy(
	IdWebsite INT,
	AccountHierarchy NVARCHAR(200)
    )
GO
