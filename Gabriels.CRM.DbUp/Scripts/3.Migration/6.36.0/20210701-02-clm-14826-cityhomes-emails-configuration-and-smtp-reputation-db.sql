UPDATE Configuration_Feature
SET Configuration = dbo.fn_UpdateConfiguration(Configuration, 'enableSesVerification', 'true')
WHERE IdAccountGroup = 618

UPDATE Configuration_CustomSMTP
SET SESAccessKeyConfiguration = '{
	accessKeyId: "AKIAWOLPLQJ7GRXZERTE",
	secretAccessKey: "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",
	region: "us-east-2"
}'
WHERE IdAccountGroup = 618