UPDATE Configuration_Feature
SET Configuration = JSON_MODIFY(Configuration, '$.enableDashboardWidgetsBasedOnConfig ', 'true')
WHERE IdAccountGroup = 618

UPDATE Configuration_Feature
SET Configuration = JSON_MODIFY(Configuration, '$.enableEventsWidget  ', 'true')
WHERE IdAccountGroup = 618

IF EXISTS (
		SELECT 1
		FROM Configuration_DashboardWidgets
		WHERE IdWebsite = 618
		)
	DELETE FROM Configuration_DashboardWidgets
	WHERE IdWebsite = 618

INSERT INTO Configuration_DashboardWidgets (IdWebsite, Configuration, AccountHierarchy)
VALUES (618, '{"Widgets":[{"Type":"followUpWidget","Permissions":["view-followup-lead"],"Layout":"full","FeatureFlag":"enableFollowUpLead"},{"Type":"recentInquiriesWidget","Permissions":[],"Layout":"full","FeatureFlag":"enableRecentInquiriesWidget"},{"Type":"salesPipelineWidget","Permissions":["view-sales-pipeline-widget"],"Layout":"half","FeatureFlag":"enableSalesPipelineWidget"},{"Type":"eventsWidget","Permissions":[],"Layout":"half","FeatureFlag":"enableEventsWidget"},{"Type":"leadSummaryWidget","Permissions":["view-lead-summary-widget"],"Layout":"full","FeatureFlag":"enableLeadSummaryWidget"},{"Type":"marketingPulseWidget","Permissions":["view-market-pulse-widget"],"Layout":"half","FeatureFlag":"enableMarketPulseWidget"}]}', NULL)

GO
