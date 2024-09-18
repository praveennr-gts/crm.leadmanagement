IF OBJECT_ID(N'BrokerWebsite_AgentWebsiteCreatedLog', N'U') IS NULL
BEGIN
	CREATE TABLE BrokerWebsite_AgentWebsiteCreatedLog (
		Id INT IDENTITY(1, 1) NOT NULL
		,IdWebsite INT
		,IdAgent VARCHAR(300)
		,DateCreated DATETIME DEFAULT(GETDATE())
		,ProcessStatus BIT DEFAULT(0)
		,Status BIT DEFAULT(1)
		,IsTeam BIT
		,DateDeactivated DATETIME
		)
END
GO

IF OBJECT_ID(N'BrokerWebsite_AgentWebsiteDefaultDefaultPayLoad', N'U') IS NULL
BEGIN
	CREATE TABLE BrokerWebsite_AgentWebsiteDefaultDefaultPayLoad (DefaultPayLoad VARCHAR(MAX))
END
GO