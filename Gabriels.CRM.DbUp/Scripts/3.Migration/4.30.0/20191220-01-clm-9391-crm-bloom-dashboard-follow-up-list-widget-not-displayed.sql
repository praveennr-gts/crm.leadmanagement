UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableFollowUpLead', 'true')
WHERE IdAccountGroup = 279
GO
