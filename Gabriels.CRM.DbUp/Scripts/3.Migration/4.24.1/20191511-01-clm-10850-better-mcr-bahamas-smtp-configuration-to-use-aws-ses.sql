IF (DB_NAME() = 'CRM')
BEGIN
	UPDATE Configuration_CustomSMTP
	SET ConnectionString = '{"host": "email-smtp.us-east-1.amazonaws.com", "port": 587, "secure": true, "auth": {"user": "AKIAWOIAY5TBSEQ45H6E","pass": "BE4Hnjb/5Zz5RtRVrvPMmV2yzDNHJSu9vas0gVElUpE8"}}'
	WHERE IdAccountGroup = 585
END
GO
