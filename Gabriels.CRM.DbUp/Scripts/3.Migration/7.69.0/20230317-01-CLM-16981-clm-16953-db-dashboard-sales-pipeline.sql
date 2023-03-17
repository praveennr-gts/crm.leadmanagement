UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewSalesPipeline', 'true') 
WHERE IdAccountGroup = 680
GO