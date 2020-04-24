IF OBJECT_ID('Configuration_EventType') IS NULL
BEGIN
	CREATE TABLE Configuration_EventType (
		IdEventType INT IDENTITY(1, 1) PRIMARY KEY
		,Name VARCHAR(200)
		,Section VARCHAR(200)
		)
END

GO

IF OBJECT_ID('Events_Templates') IS NULL
BEGIN
	CREATE TABLE Events_Templates (
		Id INT Identity(1, 1) PRIMARY KEY
		,IdEventType INT
		,IdTemplate INT
		,IdAppUser INT
		,DateCreated DATETIME
		)
END