UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'DeleteSpamContact', 'true')
WHERE IdAccountGroup = 680
GO