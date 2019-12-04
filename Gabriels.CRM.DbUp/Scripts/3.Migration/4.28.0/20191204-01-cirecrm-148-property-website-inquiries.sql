UPDATE Configuration_Feature
SET IdAccount = 0,IdNotificationPreference = 3
WHERE IdAccountGroup = 170
	AND IdAccount = 170
GO

UPDATE Configuration_Website_Settings
SET IdAccount = 0
WHERE IdAccountGroup = 170
	AND IdAccount = 170
GO
