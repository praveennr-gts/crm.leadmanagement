


UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'ViewSendEmailContactType', 'false')
FROM Configuration_Feature A
WHERE IdAccountGroup=618

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'ViewSendEmailLeadSource ', 'false')
FROM Configuration_Feature A
WHERE IdAccountGroup=618

