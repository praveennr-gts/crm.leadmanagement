UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableFavoriteTemplates', 'true')
WHERE IdAccountGroup = 526
GO
