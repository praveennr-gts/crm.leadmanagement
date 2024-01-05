IF OBJECT_ID(N'TrackAgentWebsiteMarketingEmail', N'U') IS NULL
BEGIN
	CREATE TABLE TrackAgentWebsiteMarketingEmail (
		Id INT IDENTITY NOT NULL
		,IdCampaignEmail INT
		,IdContact INT
		,IdDripEmail INT
		,ProcessStatus INT
		,DateCreated DATETIME
		)
END
GO