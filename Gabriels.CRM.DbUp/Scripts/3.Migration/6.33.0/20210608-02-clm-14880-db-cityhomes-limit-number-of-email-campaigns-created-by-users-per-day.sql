UPDATE Configuration_Feature
SET Configuration = JSON_MODIFY(Configuration, '$.enableEmailSendingCountLimit', 'true')
WHERE IdAccountGroup = 618