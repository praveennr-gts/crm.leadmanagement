UPDATE Configuration_Feature 
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNewWebsiteInquiries', 'true') 
WHERE IdAccountGroup = 680
GO