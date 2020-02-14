UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAdminV4SSOWebsiteManagement', 'true')
WHERE [Configuration] LIKE '%"enableAdminV4SSO":true%'

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAdminV4SSOListingManagement', 'true')
WHERE [Configuration] LIKE '%"enableAdminV4SSO":true%'

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAdminV4SSOWebsiteManagement', 'false')
WHERE [Configuration] LIKE '%"enableAdminV4SSO":false%'

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAdminV4SSOListingManagement', 'false')
WHERE [Configuration] LIKE '%"enableAdminV4SSO":false%'

UPDATE Configuration_Feature
SET [Configuration] = REPLACE([Configuration], '"enableAdminV4SSO":true', '')

UPDATE Configuration_Feature
SET [Configuration] = REPLACE([Configuration], '"enableAdminV4SSO":false', '')

UPDATE Configuration_Feature
SET [Configuration] = REPLACE([Configuration], ',,', ',')

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAdminV4SSOListingManagement', 'false')
WHERE IdAccountGroup = 526

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAdminV4SSOWebsiteManagement', 'true')
WHERE IdAccountGroup = 526
GO