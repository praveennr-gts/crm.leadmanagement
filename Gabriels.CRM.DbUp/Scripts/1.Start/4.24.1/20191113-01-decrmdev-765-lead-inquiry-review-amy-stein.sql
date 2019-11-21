IF OBJECT_ID('Configuration_LeadMapping') IS NULL
CREATE TABLE dbo.Configuration_LeadMapping(
	IdWebsite INT,
	AgentCheck Bit
    )
GO