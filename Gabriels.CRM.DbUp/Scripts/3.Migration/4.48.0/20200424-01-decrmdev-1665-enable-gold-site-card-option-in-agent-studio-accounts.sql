IF (select db_name()) = 'CRM'
BEGIN
	UPDATE AF
	SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableWelcomeCards', 'true')
	FROM AppUser_Features AF
	INNER JOIN AppUser A ON A.IdAppUser = AF.IdAppUser
	INNER JOIN enableWelcomeCardsActivateAgents AA ON A.IdRecord = AA.IdAgent
	WHERE A.Active = 'Y'
		AND A.IdAccountGroup = 526

	INSERT INTO AppUser_Features (
		IdAppUser
		,Features
		)
	SELECT DISTINCT A.IdAppUser
		,'{"enableWelcomeCards":true}'
	FROM AppUser A
	INNER JOIN enableWelcomeCardsActivateAgents AA ON A.IdRecord = AA.IdAgent
	LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
	WHERE A.Active = 'Y'
		AND A.IdAccountGroup = 526
		AND AF.IdAppUser IS NULL
END