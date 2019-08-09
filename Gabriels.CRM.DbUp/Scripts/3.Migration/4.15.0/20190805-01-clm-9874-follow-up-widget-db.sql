IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE COLUMN_NAME = 'Configuration'
			AND TABLE_NAME = 'Configuration_FollowUpLead'
		)
BEGIN
	UPDATE Configuration_FollowUpLead
	SET [Configuration] = '{"type":"followUpWidget","title":"Follow-up List","tabs":[{"type":"hot-30","title":"Hot"},{"type":"warm-40","title":"Warm"},{"type":"cold-50","title":"Cold"}],"pageSize":8,"permissions":["view-followup-lead"],"featureFlag":"enableFollowUpLead"}'
	WHERE IdWebsite = 0

	UPDATE Configuration_FollowUpLead
	SET [Configuration] = '{"type":"followUpWidget","title":"Follow-up List","tabs":[{"type":"new-10","title":"New"},{"type":"hot-30","title":"Hot"},{"type":"warm-40","title":"Warm"},{"type":"cold-50","title":"Cold"},{"type":"closed-60","title":"Closed"}],"pageSize":8,"permissions":["view-followup-lead"],"featureFlag":"enableFollowUpLead"}'
	WHERE IdWebsite = 434

	UPDATE Configuration_FollowUpLead
	SET [Configuration] = '{"type":"followUpWidget","title":"Follow-up List","tabs":[{"type":"new-10","title":"New"},{"type":"hot-30","title":"Hot"},{"type":"warm-40","title":"Warm"},{"type":"cold-50","title":"Cold"},{"type":"sphere-1301","title":"Sphere"},{"type":"vendor-1302","title":"Vendor"},{"type":"past-clients-1300","title":"Past Clients"}],"pageSize":8,"permissions":["view-followup-lead"],"featureFlag":"enableFollowUpLead"}'
	WHERE IdWebsite = 526

	UPDATE Configuration_FollowUpLead
	SET [Configuration] = '{"type":"followUpWidget","title":"Follow-up List","tabs":[{"type":"new-10","title":"New"},{"type":"hot-30","title":"Hot"},{"type":"warm-40","title":"Warm"},{"type":"cold-50","title":"Cold"},{"type":"sphere-1301","title":"Sphere"},{"type":"vendor-1302","title":"Vendor"},{"type":"past-clients-1300","title":"Past Clients"}],"pageSize":8,"permissions":["view-followup-lead"],"featureFlag":"enableFollowUpLead"}'
	WHERE IdWebsite = 561
END
GO

