IF EXISTS (
		SELECT *
		FROM ContactGroup
		WHERE Name = 'BREA contacts'
			AND IdAccountGroup = 585
		)
BEGIN
	UPDATE Contact
	SET Active = 0
	WHERE Active = 1
		AND IdAccountGroup = 585
		AND IdContactGroup IN (
			SELECT IdContactGroup
			FROM ContactGroup
			WHERE Name = 'BREA contacts'
				AND IdAccountGroup = 585
			)
END
GO
IF EXISTS (
		SELECT *
		FROM ContactGroup
		WHERE Name = 'BREA contacts'
			AND IdAccountGroup = 585
		)
BEGIN
	UPDATE ContactGroup
	SET Name = 'BREA List'
	WHERE Name = 'BREA contacts'
		AND IdAccountGroup = 585
END