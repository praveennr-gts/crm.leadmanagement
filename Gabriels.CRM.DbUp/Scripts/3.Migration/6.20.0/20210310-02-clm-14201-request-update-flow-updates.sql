
IF NOT EXISTS (SELECT 1 FROM ActivityType WHERE ActivityType=1170)
BEGIN 
INSERT INTO ActivityType (
	ActivityType
	,Description
	)
SELECT 1170
	,'Request Update Reply'

END
	
GO
IF NOT EXISTS (SELECT 1 FROM Configuration_LeadActivity WHERE Activitytype=1170 AND IdWebsite=526)
BEGIN 
INSERT INTO Configuration_LeadActivity (
	IdWebsite
	,Activitytype
	,Description
	,AllowLogActivity
	,SortOrder
	)
SELECT 526
	,1170
	,'Request Update Reply'
	,'Y'
	,23

END
GO

IF NOT EXISTS (SELECT 1 FROM NotificationType WHERE IdNotificationType =40)
BEGIN
INSERT INTO NotificationType(IdNotificationType, Description)
VALUES (
	40
	,'Request Lead Update'
	)	
END 
GO


IF NOT EXISTS (SELECT 1 FROM NotificationType WHERE IdNotificationType =44)
BEGIN
INSERT INTO NotificationType(IdNotificationType, Description)
VALUES (
	44
	,'Reply To Request Lead Update'
	)
END 
GO
