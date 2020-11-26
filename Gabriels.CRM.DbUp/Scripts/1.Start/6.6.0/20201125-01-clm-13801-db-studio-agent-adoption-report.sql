IF OBJECT_ID(N'UserActivateDeactivateLogs', N'U') IS NULL
BEGIN
	CREATE TABLE UserActivateDeactivateLogs (
		IdAppuser INT NOT NULL
		,Active CHAR(1)
		,LoggedDate DATETIME
		)
END
GO