-- Disable cross-marketing for all clients and keep it enabled only for DE
UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCrossMarketing', 'false')
GO
UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableCrossMarketing', 'true')
WHERE IdAccountGroup = 526 AND IdAccount=0
