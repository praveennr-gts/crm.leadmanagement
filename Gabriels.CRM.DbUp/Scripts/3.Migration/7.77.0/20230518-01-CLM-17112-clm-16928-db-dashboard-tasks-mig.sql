IF OBJECT_ID(N'Configuration_TaskStatus', N'U') IS NOT NULL
BEGIN
	INSERT INTO Configuration_TaskStatus (
		IdTaskStatus
		,Name
		)
	SELECT 10
		,'To Do'
	
	UNION
	
	SELECT 20
		,'Done'
	
	UNION
	
	SELECT - 10
		,'Delete'
END
GO

IF OBJECT_ID(N'Configuration_TaskPriority', N'U') IS NOT NULL
BEGIN
	INSERT INTO Configuration_TaskPriority (
		IdTaskPriority
		,Name
		)
	SELECT 10
		,'Low'
	
	UNION
	
	SELECT 20
		,'Medium'
	
	UNION
	
	SELECT 30
		,'High'
END
GO
