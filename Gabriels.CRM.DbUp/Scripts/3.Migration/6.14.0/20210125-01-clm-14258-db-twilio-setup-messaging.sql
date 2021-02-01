IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_TwilioSMSService
		WHERE IdAccountGroup = 10
			AND IdAccount = 749
			AND Channel = 100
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
		,'ACa9ba89c607c01534e1210e5156e606d8'
		,'2b080d0e265d666057bc9d38cd95628e'
		,'+12673234540'
		,'Y'
		,100
		)
END