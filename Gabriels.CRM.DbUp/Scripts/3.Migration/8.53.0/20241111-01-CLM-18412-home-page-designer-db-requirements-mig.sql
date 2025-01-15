IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_BrokerWebsite_HomePageTemplateCategory
		)
BEGIN
	INSERT INTO Configuration_BrokerWebsite_HomePageTemplateCategory (CategoryName)
	VALUES ('Progressive')
		,('Creative')
		,('Traditional')
END
GO