UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'allowExchangeSync', 'false')
WHERE IdAccountGroup = 526