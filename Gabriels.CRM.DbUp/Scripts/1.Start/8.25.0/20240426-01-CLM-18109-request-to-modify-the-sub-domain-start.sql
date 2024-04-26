IF OBJECT_ID(N'Configuration_PropertyWebsite_Subdomains', N'U') IS NULL
BEGIN
	CREATE TABLE Configuration_PropertyWebsite_Subdomains (
		IdWebsite INT
		,DomainName VARCHAR(500)
		)
END
GO