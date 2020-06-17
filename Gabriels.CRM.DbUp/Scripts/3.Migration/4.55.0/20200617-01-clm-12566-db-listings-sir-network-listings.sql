UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableSIRNetworkListings', 'true')
WHERE IdAccountGroup = 10
GO