UPDATE Configuration_Feature
SET [Configuration] = dbo.udf_CRM_CLR_AddUpdatePropertyToJSON([Configuration], 'maxContactsRecordsCount', '10000')
WHERE IdAccountGroup = 10
	AND IdAccount = 601
GO
