UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'deleteSpamContact', 'true')
WHERE IdAccountGroup = 680
GO