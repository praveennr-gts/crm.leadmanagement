UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableApprovalQueue', 'false')
WHERE IdAccountGroup = 526
GO
