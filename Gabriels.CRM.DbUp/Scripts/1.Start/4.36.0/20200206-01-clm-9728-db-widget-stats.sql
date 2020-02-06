IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME = 'Configuration_WidgestsStats'
		)
BEGIN
	CREATE TABLE Configuration_WidgestsStats(
		IdWebsite INT
		,[Configuration] VARCHAR(500)
		,DateCreated DATETIME
		,DateUpdated DATETIME
		)
END


IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_WidgestsStats
		WHERE IdWebsite = 0
		)
BEGIN
	INSERT INTO Configuration_WidgestsStats (
		IdWebsite
		,[Configuration]
		,DateCreated
		,DateUpdated
		)
	SELECT 0
		,'{"type":"widgetsStats","title":"","tabs": [{"type":"recentInquiries", "title":"New Leads", "dataField":"NewLeadsCount" },{"type":"news", "title": "Latest News", "dataField":"LatestNews"},{"type":"NewInquiries", "title": "New Inquoroes", "dataField":"NewInquiriesCount"},{"type":"newListings", "title":"New Exclusive Listings", "dataField":"NewExclusiveListingsCount" },{"Type":"upcomingEvents", "Title":"Upcoming Events", "dataField":"UpcomingEventsCount" },{"Type": "salesPipeline", "Title": "Sales", "dataField":"SalesCount" }]}'
		,GETDATE()
		,GETDATE()
END


