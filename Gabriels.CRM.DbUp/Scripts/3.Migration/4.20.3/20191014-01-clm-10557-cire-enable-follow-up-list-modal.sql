UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableFollowUpLead', 'true')
WHERE IdAccountGroup = 170
	AND IdAccount = 170
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = 170
		)
BEGIN
	INSERT INTO Configuration_FollowUpLead (
		IdWebsite
		,Rules
		,DailyRunTime
		,WeeklyRunTime
		,MonthlyRunTime
		)
	VALUES (
		170
		,'{"new-10": 3, "hot-30": 10, "warm-40": 30, "cold-50": 180, "closed-60": 120, "network-91": 60, "business-92": 90}'
		,'13:00:00.0000000'
		,'08:30:00.0000000'
		,'09:00:00.0000000'
		)
END