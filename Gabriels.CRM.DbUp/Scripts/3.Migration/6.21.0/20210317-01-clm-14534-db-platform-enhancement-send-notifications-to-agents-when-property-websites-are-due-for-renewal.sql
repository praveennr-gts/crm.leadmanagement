IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PropertyWebsiteExpirationNotification
		WHERE IdWebsite = 0
		)
BEGIN
	INSERT INTO Configuration_PropertyWebsiteExpirationNotification (
		IdWebsite
		,DayToBeNotified
		,FromAddress
		,BccAddress
		,Active
		,IdEmailTemplate
		)
	SELECT 0
		,15
		,'Velocity CRM <crm@gabriels.net>'
		,'praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net'
		,1
		,IdEmailTemplate
	FROM EmailTemplate
	WHERE [Name] = 'Property website expiry notice'
	
	UNION
	
	SELECT 0
		,2
		,'Velocity CRM <crm@gabriels.net>'
		,'praveen@gabriels.net,ragul@gabriels.net,ramkumar@gabriels.net'
		,1
		,IdEmailTemplate
	FROM EmailTemplate
	WHERE [Name] = 'Property website expiry notice'
END
GO