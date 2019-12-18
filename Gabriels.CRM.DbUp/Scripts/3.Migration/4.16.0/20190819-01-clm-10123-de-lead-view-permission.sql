IF (DB_NAME() = 'CRM_GTS')
BEGIN
	SELECT A.IdRecord
		,A.IdAppUser
	INTO #Consultant
	FROM Appuser A
	INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
	INNER JOIN AppUser_Context_Roles ACR ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Roles R ON ACR.IdRole = R.IdRole
	WHERE A.IdAccountGroup = 434
		AND R.RoleName IN ('Client Service Consultant')
		AND A.Active = 'Y'

	SELECT IdContact
	INTO #Contact
	FROM Contact A
	INNER JOIN #Consultant B ON A.IdAgent = B.IdRecord
	WHERE A.Active = 1
		AND A.IdAccountGroup = 434

	UPDATE C
	SET C.IdAppUserConsultant = A.IdAppUser
	FROM Contact C
	INNER JOIN #Consultant A ON A.IdRecord = C.IdAgent
	WHERE C.IdAccountGroup = 434
		AND C.Active = 1

	UPDATE C
	SET C.IdAgent = NULL
	FROM Contact C
	INNER JOIN #Consultant A ON A.IdRecord = C.IdAgent
	WHERE C.IdAccountGroup = 434
		AND C.Active = 1

	INSERT INTO ContactChangeLogs (
		IdContact
		,Action
		,IsProcessed
		,Source
		,DateCreated
		)
	SELECT IdContact
		,'Update'
		,0
		,'Manual'
		,GETDATE()
	FROM #Contact

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM dbo.[Permissions]
			WHERE [Key] = 'has-consultant-behavior'
			)
		INSERT INTO dbo.[Permissions] (
			[Key]
			,PermissionName
			,Category
			)
		SELECT 'has-consultant-behavior'
			,'Has Consultant Behavior'
			,'Contacts'

	DECLARE @IdPermission INT

	SELECT @IdPermission = IdPermission
	FROM [Permissions]
	WHERE [Key] = 'has-consultant-behavior'

	INSERT INTO dbo.[RolePermissions] (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,@IdPermission
	FROM [Roles] R
	LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
		AND @IdPermission = RP.IdPermission
	WHERE RP.IdRole IS NULL
		AND R.IdWebsite = 434
		AND R.RoleName = 'Client Service Consultant'

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM dbo.[Permissions]
			WHERE [Key] = 'has-manager-behavior'
			)
		INSERT INTO dbo.[Permissions] (
			[Key]
			,PermissionName
			,Category
			)
		SELECT 'has-manager-behavior'
			,'Has Manager Behavior'
			,'Contacts'

	SELECT @IdPermission = IdPermission
	FROM [Permissions]
	WHERE [Key] = 'has-manager-behavior'

	INSERT INTO dbo.[RolePermissions] (
		IdRole
		,IdPermission
		)
	SELECT R.IdRole
		,@IdPermission
	FROM [Roles] R
	LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
		AND @IdPermission = RP.IdPermission
	WHERE RP.IdRole IS NULL
		AND R.IdWebsite = 434
		AND R.RoleName IN ('Client Service Manager')
END
GO