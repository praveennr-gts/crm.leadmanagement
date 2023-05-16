IF OBJECT_ID(N'FollowUpNotificationEmail', N'U') IS NULL
BEGIN
	CREATE TABLE FollowUpNotificationEmail (IdContact INT PRIMARY KEY)
END