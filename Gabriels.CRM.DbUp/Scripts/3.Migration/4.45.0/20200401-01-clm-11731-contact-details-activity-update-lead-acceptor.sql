DECLARE @ActivityType INT

SELECT @ActivityType = MAX(ActivityType) + 1
FROM ActivityType

INSERT INTO ActivityType (
	ActivityType
	,[Description]
	)
SELECT A.ActivityType
	,A.[Description]
FROM (
	SELECT @ActivityType ActivityType
		,'Lead Routing Completed - CR Consultant Acknowledged' [Description]
	
	UNION ALL
	
	SELECT @ActivityType + 1 ActivityType
		,'Lead Routing Completed - CR Manager Acknowledged' [Description]
	
	UNION ALL
	
	SELECT @ActivityType + 2 ActivityType
		,'Lead Routing Completed - CC Consultant Acknowledged' [Description]
	
	UNION ALL
	
	SELECT @ActivityType + 3 ActivityType
		,'Lead Routing Completed - CC Manager Acknowledged' [Description]
	) A
LEFT JOIN ActivityType B ON A.[Description] = B.[Description]
WHERE B.ActivityType IS NULL
GO
