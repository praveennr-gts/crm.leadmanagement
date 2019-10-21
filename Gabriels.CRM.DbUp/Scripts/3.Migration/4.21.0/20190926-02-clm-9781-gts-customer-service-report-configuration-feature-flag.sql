UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCustomerServiceReport', 'true')
WHERE IdAccountGroup = 434 AND IdAccount = 435