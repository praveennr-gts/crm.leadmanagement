IF EXISTS (
		SELECT *
		FROM Configuration_AgentWebsites
		WHERE AgentWebsiteUrl = 'http://johnmuennink.kuperrealty.com'
		)
BEGIN
	DELETE
	FROM Configuration_AgentWebsites
	WHERE AgentWebsiteUrl = 'http://johnmuennink.kuperrealty.com'
END