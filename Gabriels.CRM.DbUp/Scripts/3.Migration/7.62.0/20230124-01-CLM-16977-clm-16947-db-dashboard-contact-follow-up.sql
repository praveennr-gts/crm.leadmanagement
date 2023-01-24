UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewContactFollowup', 'true')
WHERE IdAccountGroup = 680
GO