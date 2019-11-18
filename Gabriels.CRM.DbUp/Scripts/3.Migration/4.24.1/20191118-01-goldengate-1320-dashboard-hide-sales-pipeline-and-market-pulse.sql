UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableSalesPipelineWidget', 'false')
WHERE IdAccountGroup = 10 and IdAccount=83246
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMarketPulseWidget', 'false')
WHERE IdAccountGroup = 10 and IdAccount=83246
GO