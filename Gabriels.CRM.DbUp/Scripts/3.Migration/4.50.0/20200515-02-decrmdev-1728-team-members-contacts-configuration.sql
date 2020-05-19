IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Teams
		WHERE IdTeam IN (
				'df181109112152670430'
				,'df190514174952656250'
				)
			AND IdAccountGroup = 526
		)
BEGIN
	INSERT INTO Configuration_Teams (
		IdAccountGroup
		,IdTeam
		,DisableTeamMembercontact
		)
	VALUES (
		526
		,'df181109112152670430'
		,1
		)
		,(
		526
		,'df190514174952656250'
		,1
		)
END
GO