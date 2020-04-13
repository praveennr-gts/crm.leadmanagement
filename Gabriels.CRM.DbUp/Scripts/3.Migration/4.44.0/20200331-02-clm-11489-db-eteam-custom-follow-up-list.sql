IF NOT EXISTS (
		SELECT 1
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = 526
			AND AssignmentType = 'city-realty'
		)
	INSERT INTO Configuration_FollowUpLead (
		IdWebsite
		,Rules
		,DailyRunTime
		,WeeklyRunTime
		,MonthlyRunTime
		,Configuration
		,AccountHierarchy
		,AssignmentType
		)
	SELECT 526
		,'{  "new-10": 0.1,  "hot-30": 1,  "warm-40": 5,  "cold-50": 30, "Attempted to Contact-800":3, "Incubate Long Term-810":180 }'
		,'13:00:00.0000000'
		,'08:30:00.0000000'
		,'09:00:00.0000000'
		,NULL
		,'526/526/1'
		,'city-realty'

GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = 526
			AND AssignmentType = 'clearing-center'
		)
	INSERT INTO Configuration_FollowUpLead (
		IdWebsite
		,Rules
		,DailyRunTime
		,WeeklyRunTime
		,MonthlyRunTime
		,Configuration
		,AccountHierarchy
		,AssignmentType
		)
	SELECT 526
		,'{  "new-10": 0.1,  "hot-30": 1,  "warm-40": 5,  "cold-50": 30, "Attempted to Contact-800":3, "Incubate Long Term-810":180 }'
		,'13:00:00.0000000'
		,'08:30:00.0000000'
		,'09:00:00.0000000'
		,NULL
		,'526/526/1'
		,'clearing-center'