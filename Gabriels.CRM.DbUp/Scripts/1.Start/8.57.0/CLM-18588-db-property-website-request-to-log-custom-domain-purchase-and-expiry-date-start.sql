IF OBJECT_ID(N'Listing_PropertyWebsite_CustomDomainDetails', N'U') IS NULL
BEGIN
	CREATE TABLE Listing_PropertyWebsite_CustomDomainDetails (
		IdDomain INT IDENTITY
		,DomainName VARCHAR(500)
		,DatePurchased DATETIME
		,DateExpired DATETIME
		,SubscriptionId VARCHAR(500)
		)
END
GO