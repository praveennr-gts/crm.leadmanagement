IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ServiceProvider'
			AND COLUMN_NAME = 'IdAppuser'
		)
BEGIN
	UPDATE ServiceProvider
	SET IdAppuser = (
			SELECT TOP 1 IdAppuser
			FROM Appuser
			WHERE IdAccountGroup = 10
				AND IdAccount = 601
				AND Active = 'Y'
				AND RecordType = 3
			ORDER BY IdAppuser
			)
	WHERE IdAccountGroup = 10
		AND IdAccount = 601

	UPDATE ServiceProvider
	SET IdAppuser = (
			SELECT TOP 1 IdAppuser
			FROM Appuser
			WHERE IdAccountGroup = 10
				AND IdAccount = 948
				AND Active = 'Y'
				AND RecordType = 3
			ORDER BY IdAppuser
			)
	WHERE IdAccountGroup = 10
		AND IdAccount = 948

	UPDATE ServiceProvider
	SET IdAppuser = (
			SELECT TOP 1 IdAppuser
			FROM Appuser
			WHERE IdAccountGroup = 10
				AND IdAccount = 83246
				AND Active = 'Y'
				AND RecordType = 3
			ORDER BY IdAppuser
			)
	WHERE IdAccountGroup = 10
		AND IdAccount = 83246

	UPDATE ServiceProvider
	SET IdAppuser = (
			SELECT TOP 1 IdAppuser
			FROM Appuser
			WHERE IdAccountGroup = 170
				AND IdAccount IN (
					SELECT IdAccount
					FROM Cache_ParentAccounts
					WHERE IdWebsite = 170
					)
				AND Active = 'Y'
				AND RecordType = 3
			ORDER BY IdAppuser
			)
	WHERE IdAccountGroup = 170
		AND IdAccount IN (
			SELECT IdAccount
			FROM Cache_ParentAccounts
			WHERE IdWebsite = 170
			)

	UPDATE ServiceProvider
	SET IdAppuser = (
			SELECT TOP 1 IdAppuser
			FROM Appuser
			WHERE IdAccountGroup = 279
				AND Active = 'Y'
				AND RecordType = 4
			ORDER BY IdAppuser
			)
	WHERE IdAccountGroup = 279

	UPDATE ServiceProvider
	SET IdAppuser = (
			SELECT TOP 1 IdAppuser
			FROM Appuser
			WHERE IdAccountGroup = 493
				AND Active = 'Y'
				AND RecordType = 3
			ORDER BY IdAppuser
			)
	WHERE IdAccountGroup = 493

	UPDATE ServiceProvider
	SET IdAppuser = (
			SELECT TOP 1 IdAppuser
			FROM Appuser
			WHERE IdAccountGroup = 552
				AND Active = 'Y'
				AND RecordType = 3
			ORDER BY IdAppuser
			)
	WHERE IdAccountGroup = 552

	UPDATE ServiceProvider
	SET IdAppuser = (
			SELECT TOP 1 IdAppuser
			FROM Appuser
			WHERE IdAccountGroup = 598
				AND Active = 'Y'
				AND RecordType = 3
			ORDER BY IdAppuser
			)
	WHERE IdAccountGroup = 598
END