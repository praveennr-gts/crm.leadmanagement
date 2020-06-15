IF EXISTS (
		SELECT 1
		FROM Configuration_StopLeadIncoming
		WHERE IdWebsite = 412
		)
BEGIN
	UPDATE Configuration_StopLeadIncoming
	SET IdAccount = 3336
		,IdAccountgroup = 10
		,FromIdWebsite = 180
	WHERE IdWebsite = 412
END
ELSE
BEGIN
	INSERT INTO Configuration_StopLeadIncoming (
		IdWebsite
		,AllLeads
		,IdAccount
		,IdAccountGroup
		,FromIdWebsite
		,IdLeadType
		)
	SELECT 412
		,1
		,3336
		,10
		,180
		,NULL
END