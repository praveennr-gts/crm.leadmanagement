IF EXISTS (
		SELECT *
		FROM Configuration_AgentWebsites
		WHERE AgentWebsiteUrl = 'http://pammauldon.kuperrealty.com'
		)
BEGIN
	DELETE
	FROM Configuration_AgentWebsites
	WHERE AgentWebsiteUrl = 'http://pammauldon.kuperrealty.com'
END