UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAgentAuthorizedLogInAs', 'true')
WHERE IdAccountGroup = 526
GO

UPDATE AppUser
SET AuthorizeLoginAs = 0
WHERE IdAccountGroup = 526
	AND RecordType = 2
GO
