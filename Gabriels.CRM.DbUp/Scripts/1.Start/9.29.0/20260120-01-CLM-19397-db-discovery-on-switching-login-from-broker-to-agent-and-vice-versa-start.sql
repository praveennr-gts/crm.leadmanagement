IF OBJECT_ID(N'BrokerWebsite_AgentTemporaryLoginToken', N'U') IS NULL
BEGIN
	CREATE TABLE BrokerWebsite_AgentTemporaryLoginToken (
		IdAppuser INT
		,Token VARCHAR(500)
		,HasLoggedIn BIT DEFAULT(0)
		,LoginEmail VARCHAR(500)
		,IdAccountGroup INT
		,DateCreated DATETIME
		)
END
GO

IF OBJECT_ID(N'BrokerWebsite_RefreshCacheAgent', N'U') IS NULL
BEGIN
	CREATE TABLE BrokerWebsite_RefreshCacheAgent (
		IdAccount INT
		,IdAccountGroup INT
		,IdWebsite INT
		,IdAgent VARCHAR(300)
		,AgentNameFirst VARCHAR(300)
		,AgentNameLast VARCHAR(300)
		,AgentEmail VARCHAR(300)
		,AccountHierarchy NVARCHAR(400)
		,DateCreated DATETIME
		)
END