IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_TwilioSMSService
		WHERE IdAccountGroup = 10
			AND IdAccount = 749
		)
BEGIN
	INSERT INTO Configuration_TwilioSMSService (
		IdAccountGroup
		,IdAccount
		,TwilioAccountSID
		,TwilioAuthToken
		,MessagingPhoneNumber
		,Active
		,Channel
		)
	VALUES (
		10
		,749
		,'AC722f7e4e98cafb840278697fa3e007ac'
		,'f7511980c5320f0caeabcca5112ef090'
		,'+15132015139'
		,'Y'
		,10
		)
END