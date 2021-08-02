UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableScheduleEmailByTimeZone', 'true')
WHERE IdAccountGroup = 618