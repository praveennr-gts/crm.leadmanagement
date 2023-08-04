UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewEvents', 'true') 
WHERE IdAccountGroup = 680
GO