IF OBJECT_ID(N'LogRenewReactivateDomain', N'U') IS NULL
BEGIN
	CREATE TABLE LogRenewReactivateDomain (
		IdListing VARCHAR(50)
		,IdPropertyWebsite INT
		,IdAppUserContext INT
		,RawResponse VARCHAR(MAX)
		,DomainName VARCHAR(500)
		,DomainId INT
		,OrderId VARCHAR(500)
		,TransactionID INT
		,ChargedAmount MONEY
		,ExpiredDate DATETIME
		,LoggedDate DATETIME
		)
END