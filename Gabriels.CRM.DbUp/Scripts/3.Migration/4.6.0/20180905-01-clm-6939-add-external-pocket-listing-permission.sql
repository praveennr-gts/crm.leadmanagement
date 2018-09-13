IF NOT EXISTS (
		SELECT 1
		FROM Permissions
		WHERE [Key] = 'add-edit-external-pocket-listing'
		)
BEGIN
	INSERT INTO Permissions (
		[Key]
		,PermissionName
		,Category
		)
	VALUES (
		'add-edit-external-pocket-listing'
		,'Add Edit External Pocket Listing'
		,'Listings'
		)
END

--CREATE NEW ROLE 'Assistant Administrator' FOR GGSIR
DECLARE @role NVARCHAR(50) = 'Assistant Administrator'
	,@idwebsite INT = 561

IF (
		NOT EXISTS (
			SELECT 1
			FROM Roles
			WHERE RoleName = @role
				AND IdWebsite = @idwebsite
			)
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	VALUES (
		@role
		,@idwebsite
		)

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = @role
				AND IdWebsite = @idwebsite
			)
		,IdPermission
	FROM RolePermissions
	WHERE IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = @role
				AND IdWebsite = 0
			)

	UPDATE AR
	SET AR.IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = @role
				AND IdWebsite = @idwebsite
			)
	FROM AppUser_Context_Roles AR
	INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext
	WHERE A.IdAppUser IN (
			SELECT A.IdAppUser
			FROM AppUser A
			INNER JOIN Cache_ParentAccounts B ON A.IdAccountGroup = B.idaccountgroup
				AND A.idaccount = B.IdAccount
			WHERE B.IdWebsite = @idwebsite
			)
		AND AR.IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = @role
				AND IdWebsite = 0
			)
END

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions
		WHERE IdRole = (
				SELECT IDROLE
				FROM ROLES
				WHERE ROLENAME = 'Assistant Administrator'
					AND IdWebsite = @idwebsite
				)
			AND IdPermission = (
				SELECT IDPERMISSION
				FROM PERMISSIONS
				WHERE [KEY] = 'add-edit-external-pocket-listing'
				)
		)
	INSERT INTO dbo.RolePermissions (
		IDROLE
		,IDPERMISSION
		) (
		SELECT IDROLE
		,(
			SELECT IDPERMISSION
			FROM PERMISSIONS
			WHERE [KEY] = 'add-edit-external-pocket-listing'
			) FROM ROLES WHERE ROLENAME IN ('Assistant Administrator')
		AND IdWebsite = @idwebsite
		)

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions
		WHERE IdRole = (
				SELECT IDROLE
				FROM ROLES
				WHERE ROLENAME = 'Marketing Manager'
					AND IdWebsite = @idwebsite
				)
			AND IdPermission = (
				SELECT IDPERMISSION
				FROM PERMISSIONS
				WHERE [KEY] = 'add-edit-external-pocket-listing'
				)
		)
	INSERT INTO dbo.RolePermissions (
		IDROLE
		,IDPERMISSION
		) (
		SELECT IDROLE
		,(
			SELECT IDPERMISSION
			FROM PERMISSIONS
			WHERE [KEY] = 'add-edit-external-pocket-listing'
			) FROM ROLES WHERE ROLENAME IN ('Marketing Manager')
		AND IdWebsite = @idwebsite
		)

GO

DECLARE @IDEWEBSITE INT = 0
DECLARE @PERMISSION NVARCHAR(50) = 'view-pocket-listing'
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator' AND IdWebsite = @IDEWEBSITE) 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator' AND IdWebsite = @IDEWEBSITE), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
END

GO

DECLARE @IDEWEBSITE INT = 561
DECLARE @PERMISSION NVARCHAR(50) = 'view-pocket-listing'
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator' AND IdWebsite = @IDEWEBSITE) 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
BEGIN
	INSERT INTO dbo.RolePermissions(IDROLE, IDPERMISSION) 
	VALUES((SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator' AND IdWebsite = @IDEWEBSITE), (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = @PERMISSION))
END
