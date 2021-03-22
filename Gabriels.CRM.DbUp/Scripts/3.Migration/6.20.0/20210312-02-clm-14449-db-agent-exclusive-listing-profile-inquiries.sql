

Update Configuration_Website_Settings SET LeadNotificationForNonRegisteredAgents=1 WHERE IdWebsite=618

GO

IF NOT EXISTS(Select 1 FROM Configuration_NotificationTemplateButtons
WHERE IdWebsite=618 AND IdNotificationType=20)
INSERT INTO Configuration_NotificationTemplateButtons(IdWebsite,IdNotificationType,ButtonNames)
Select 618,20,'Go To Contact,Reply'

GO

IF NOT EXISTS(Select 1 FROM Configuration_NotificationTemplateButtons
WHERE IdWebsite=618 AND IdNotificationType=21)
INSERT INTO Configuration_NotificationTemplateButtons(IdWebsite,IdNotificationType,ButtonNames)
Select 618,21,'Go To Contact,Reply'

GO


IF NOT EXISTS(Select 1 FROM ActivityType WHERE ActivityType=1024)
Begin

Insert Into ActivityType(ActivityType,Description)
Select 1024,'Notification Reply'

INSERT INTO Configuration_LeadActivity(IdWebsite,Activitytype,Description,AllowLogActivity)
Select IdWebsite,1024,'Notification Reply','Y'
FROM Configuration_LeadActivity Where Activitytype=1

END