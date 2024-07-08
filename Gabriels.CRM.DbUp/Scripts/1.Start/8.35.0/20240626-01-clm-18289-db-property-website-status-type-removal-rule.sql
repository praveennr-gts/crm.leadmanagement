IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'PropertyWebsite_CancelSubscription'
		)
BEGIN
	CREATE TABLE PropertyWebsite_CancelSubscription (
		Id INT Identity(1, 1)
		,IdPropertyWebsite INT
		,IdListing NVARCHAR(300)
		,SubscriptionId VARCHAR(100)
		,IdRequest INT
		,DateCreated DATETIME
		,ProcessStatus INT
		,RetryStatus INT
		,IsCanceled INT
		,IsFeed BIT DEFAULT(1)
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'PropertyWebsite_PaidSubscription'
		)
BEGIN
	CREATE TABLE PropertyWebsite_PaidSubscription (
		Id INT Identity(1, 1)
		,IdAppuser INT
		,IdListing NVARCHAR(300)
		,SubscriptionId VARCHAR(100)
		,IdPaymentType INT
		,SubscriptionEndDate DATETIME
		,DateCreated DATETIME
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'PropertyWebsite_FeedListings'
		)
BEGIN
	CREATE TABLE PropertyWebsite_FeedListings (
		Id INT Identity(1, 1)
		,IdListing NVARCHAR(300)
		,SubscriptionId VARCHAR(100)
		,IdPropertyWebsite INT
		,IdRequest INT
		,FeedSent BIT
		)
END