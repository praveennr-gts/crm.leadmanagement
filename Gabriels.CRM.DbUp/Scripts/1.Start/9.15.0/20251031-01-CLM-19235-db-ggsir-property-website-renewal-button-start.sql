IF OBJECT_ID(N'CustomDomain_Renewal_Request', N'U') IS NULL
BEGIN
	CREATE TABLE CustomDomain_Renewal_Request (
		Id INT IDENTITY(1, 1) NOT NULL
		,IdPropertyWebsite INT
		,IdWebsite INT
		,IdAppuser INT
		,IdListing VARCHAR(300)
		,DomainName VARCHAR(500)
		,DateCreated DATETIME
		,ProcessStatus INT
		)
END
GO

IF OBJECT_ID(N'PropertyWebsiteRenewalDomain', N'U') IS NULL
BEGIN
	CREATE TABLE PropertyWebsiteRenewalDomain (
		IdAppuser INT
		,DomainName VARCHAR(500)
		,DateExpired DATETIME
		)
END
GO

IF OBJECT_ID(N'AgentWebsiteRenewalDomain', N'U') IS NULL
BEGIN
	CREATE TABLE AgentWebsiteRenewalDomain (
		IdAppuser INT
		,DomainName VARCHAR(500)
		,DateExpired DATETIME
		)
END
GO
