UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewLeadSummary', 'true') 
WHERE IdAccountGroup = 680
GO