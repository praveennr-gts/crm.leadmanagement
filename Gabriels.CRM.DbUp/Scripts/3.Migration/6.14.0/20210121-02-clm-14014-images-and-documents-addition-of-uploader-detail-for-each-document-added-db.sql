IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'File_Public'
			AND COLUMN_NAME = 'IdAppUserContext'
		)
BEGIN
	UPDATE File_Public
	SET IdAppUserContext = b.IdAppuserContext
	FROM File_Public a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAgent = b.IdAgent
	WHERE ISNULL(a.IdAgent, '') <> ''
END
GO

IF EXISTS (
		SELECT 1
		FROM File_Public
		WHERE ISNULL(IdAgent, '') <> ''
			AND IdAppuserContext IS NULL
		)
BEGIN
	UPDATE File_Public
	SET Active = 'N'
	WHERE ISNULL(IdAgent, '') <> ''
		AND IdAppuserContext IS NULL
END
GO

