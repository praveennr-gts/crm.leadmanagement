UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'allowExchangeServerSync', 'false')
WHERE IdAccountGroup = 526