UPDATE dbo.Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableIdentityProviderRedirect', 'true')
WHERE IdAccountGroup = 526

