IF OBJECT_ID(N'dbo.AgentWebsite_SSL_Certificate_Request', N'U') IS NULL
BEGIN
	CREATE TABLE AgentWebsite_SSL_Certificate_Request (
		Id INT IDENTITY(1, 1) PRIMARY KEY
		,IdRequest INT
		,IdAppUser INT
		,DomainName VARCHAR(500) NOT NULL
		,SubscriptionId VARCHAR(200)
		,ProcessStatus INT NOT NULL DEFAULT(0)
		,RetryStatus BIT NOT NULL DEFAULT(0)
		,DateCreated DATETIME
		,DateCompleted DATETIME
		)
END
GO