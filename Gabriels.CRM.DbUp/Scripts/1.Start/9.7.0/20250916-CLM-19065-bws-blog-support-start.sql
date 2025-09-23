IF OBJECT_ID(N'BrokerWebsite_Blog_Request', N'U') IS NULL
BEGIN
	CREATE TABLE BrokerWebsite_Blog_Request (
		Id INT IDENTITY(1, 1)
		,Idwebsite INT NOT NULL
		,ClientName VARCHAR(1000)
		,DomainName VARCHAR(500) NOT NULL
		,ProcessStatus INT NOT NULL DEFAULT(0)
		,RetryStatus INT NOT NULL DEFAULT(0)
		,DateCreated DATETIME
		,DateCompleted DATETIME
		)
END
GO
