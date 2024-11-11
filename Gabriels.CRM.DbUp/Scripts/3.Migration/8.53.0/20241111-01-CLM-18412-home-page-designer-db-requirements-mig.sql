IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_BrokerWebsite_HomePageTemplateCatecory
		)
BEGIN
	INSERT INTO Configuration_BrokerWebsite_HomePageTemplateCatecory (CategoryName)
	VALUES ('Progressive')
		,('Creative')
		,('Traditional')
END
GO