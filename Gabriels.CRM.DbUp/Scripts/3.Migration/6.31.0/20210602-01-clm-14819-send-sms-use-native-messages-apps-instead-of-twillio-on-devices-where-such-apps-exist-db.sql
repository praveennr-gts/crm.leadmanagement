IF EXISTS (
		SELECT 1
		FROM Configuration_Feature
		WHERE [Configuration] LIKE '%enableSendSMSToLead%'
		)
BEGIN
	UPDATE Configuration_Feature
	SET [Configuration] = REPLACE([Configuration], 'enableSendSMSToLead', 'enableTwilioSMSMessage')
	WHERE [Configuration] LIKE '%enableSendSMSToLead%'
END
GO

IF EXISTS (
		SELECT 1
		FROM AppUser_Features
		WHERE Features LIKE '%enableSendSMSToLead%'
		)
BEGIN
	UPDATE AppUser_Features
	SET Features = REPLACE(Features, 'enableSendSMSToLead', 'enableTwilioSMSMessage')
	WHERE Features LIKE '%enableSendSMSToLead%'
END
GO

UPDATE A
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableNativeSMSMessage', 'true')
FROM Configuration_Feature A
WHERE A.IdAccountGroup = 618
GO