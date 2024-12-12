IF OBJECT_ID(N'Listing_PropertyWebsite_CustomDomainDetails', N'U') IS NULL
BEGIN
	CREATE TABLE Listing_PropertyWebsite_CustomDomainDetails (
		IdDomain INT IDENTITY
		,DomainName VARCHAR(500) UNIQUE
		,DatePurchased DATETIME
		,DateExpired DATETIME
		,DateRenewed DATETIME
		,SubscriptionId VARCHAR(500)
		)
END
GO

IF OBJECT_ID(N'Listing_PropertyWebsite_CustomDomainRenewal', N'U') IS NULL
BEGIN
	CREATE TABLE Listing_PropertyWebsite_CustomDomainRenewal (
		Id INT Identity(1, 1)
		,DomainName NVARCHAR(300)
		,DomainExpiredDate DATETIME
		,DateCreated DATETIME
		,ProcessStatus INT
		,RetryStatus INT
		)
END
GO