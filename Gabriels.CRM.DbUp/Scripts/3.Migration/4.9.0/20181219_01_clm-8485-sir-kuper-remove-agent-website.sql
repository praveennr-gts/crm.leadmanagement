IF EXISTS (
		SELECT *
		FROM Configuration_AgentWebsites
		WHERE AgentWebsiteUrl = 'http://tatianamckeen.kuperrealty.com'
		)
BEGIN
	DELETE
	FROM Configuration_AgentWebsites
	WHERE AgentWebsiteUrl = 'http://tatianamckeen.kuperrealty.com'
END