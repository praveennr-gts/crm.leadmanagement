UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePocketListing', 'false')
WHERE IdAccountGroup = 526
GO