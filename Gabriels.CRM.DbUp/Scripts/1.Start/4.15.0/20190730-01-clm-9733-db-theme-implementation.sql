IF OBJECT_ID('Configuration_DashboardWidgets') IS NULL
	CREATE TABLE dbo.[Configuration_DashboardWidgets] (
		[IdWebsite] INT NOT NULL
		,[Configuration] [varchar](max) NULL
		,PRIMARY KEY (IdWebsite)
		)
GO

INSERT INTO dbo.[Configuration_DashboardWidgets] (
	[IdWebsite]
	,[Configuration]
	)
VALUES (
	0
	,
	'{"Widgets":[{"Type":"duplicatedContactsNotificationWidget","Permissions":["view-duplicated-contacts-notification-widget"],"FeatureFlag":"enableDuplicatedContactsNotificationWidget"},{"Type":"widgetsStats","Permissions":["view-widgets-stats-widget"],"FeatureFlag":"enableWidgetsStatsWidget"},{"Type":"followUpWidget","Permissions":["view-followup-lead"],"FeatureFlag":"enableFollowUpLead"},{"Type":"recentInquiriesWidget","Permissions":["view-recent-inquiries-widget"],"FeatureFlag":"enableRecentInquiriesWidget"},{"Type":"salesPipelineWidget","Permissions":["view-sales-pipeline-widget"],"FeatureFlag":"enableSalesPipelineWidget"},{"Type":"eventsWidget","Permissions":["view-calendar-widget"],"FeatureFlag":"enableCalendarWidget"},{"Type":"leadSummaryWidget","Permissions":["view-lead-summary-widget"],"FeatureFlag":"enableLeadSummaryWidget"},{"Type":"newListingsWidget","Permissions":["view-new-listings-widget"],"FeatureFlag":"enableNewListingsWidget"},{"Type":"marketingPulseWidget","Permissions":["view-market-pulse-widget"],"FeatureFlag":"enableMarketPulseWidget"},{"Type":"duplicatedContactsWidget","Permissions":["view-duplicated-contacts-widget"],"FeatureFlag":"enableDuplicatedContactWidget"},{"Type":"newsWidget","Permissions":["view-news-widget"],"FeatureFlag":"enableNewsWidget"}]}'
	)