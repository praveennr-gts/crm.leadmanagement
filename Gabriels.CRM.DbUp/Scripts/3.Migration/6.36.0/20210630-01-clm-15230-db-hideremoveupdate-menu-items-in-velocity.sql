UPDATE Configuration_Feature
SET Configuration = JSON_MODIFY(Configuration, '$.enableDocumentManager', 'false')
WHERE IdAccountGroup = 10
	AND IdAccount = 83246

UPDATE Configuration_Feature
SET Configuration = JSON_MODIFY(Configuration, '$.enableWorkflowManager', 'false')
WHERE IdAccountGroup = 10
	AND IdAccount = 83246

DELETE
FROM Configuration_MenuLinks
WHERE IdWebsite = 561