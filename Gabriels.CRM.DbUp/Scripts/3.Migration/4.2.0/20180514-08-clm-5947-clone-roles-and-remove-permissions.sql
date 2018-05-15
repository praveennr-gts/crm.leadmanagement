

DECLARE	@role NVARCHAR(50) = 'Master Admin',
@newRole NVARCHAR(50) = 'Master Admin - 533',
@idwebsite INT = 533

IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @newRole))
BEGIN 
	INSERT INTO Roles(RoleName)
	VALUES(@newRole)
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @newRole),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
	
	UPDATE AR
	SET
		AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @newRole)
	FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
	WHERE A.IdAppUser IN (
						SELECT A.IdAppUser FROM AppUser A
						INNER JOIN Cache_ParentAccounts B
						On A.IdAccountGroup =B .idaccountgroup
						AND A.idaccount = B.IdAccount
						WHERE B.IdWebsite=@idwebsite)
	AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
END


DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Master Admin - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-listing-expenses')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Master Admin - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showing-instructions')
	
DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Master Admin - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showings')
GO

DECLARE	@role NVARCHAR(50) = 'Default Agent',
@newRole NVARCHAR(50) = 'Default Agent - 533',
@idwebsite INT = 533

IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @newRole))
BEGIN 
	INSERT INTO Roles(RoleName)
	VALUES(@newRole)
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @newRole),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
	
	UPDATE AR
	SET
		AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @newRole)
	FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
	WHERE A.IdAppUser IN (
						SELECT A.IdAppUser FROM AppUser A
						INNER JOIN Cache_ParentAccounts B
						On A.IdAccountGroup =B .idaccountgroup
						AND A.idaccount = B.IdAccount
						WHERE B.IdWebsite=@idwebsite)
	AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
END


DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Default Agent - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-listing-expenses')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Default Agent - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showing-instructions')
	
DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Default Agent - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showings')
GO

DECLARE	@role NVARCHAR(50) = 'PMP – Designer',
@newRole NVARCHAR(50) = 'PMP – Designer - 533',
@idwebsite INT = 533

IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @newRole))
BEGIN 
	INSERT INTO Roles(RoleName)
	VALUES(@newRole)
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @newRole),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
	
	UPDATE AR
	SET
		AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @newRole)
	FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
	WHERE A.IdAppUser IN (
						SELECT A.IdAppUser FROM AppUser A
						INNER JOIN Cache_ParentAccounts B
						On A.IdAccountGroup =B .idaccountgroup
						AND A.idaccount = B.IdAccount
						WHERE B.IdWebsite=@idwebsite)
	AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
END


DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'PMP – Designer - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-listing-expenses')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'PMP – Designer - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showing-instructions')
	
DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'PMP – Designer - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showings')
GO

DECLARE	@role NVARCHAR(50) = 'PMP – Agent',
@newRole NVARCHAR(50) = 'PMP – Agent - 533',
@idwebsite INT = 533

IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @newRole))
BEGIN 
	INSERT INTO Roles(RoleName)
	VALUES(@newRole)
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @newRole),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
	
	UPDATE AR
	SET
		AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @newRole)
	FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
	WHERE A.IdAppUser IN (
						SELECT A.IdAppUser FROM AppUser A
						INNER JOIN Cache_ParentAccounts B
						On A.IdAccountGroup =B .idaccountgroup
						AND A.idaccount = B.IdAccount
						WHERE B.IdWebsite=@idwebsite)
	AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
END


DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'PMP – Agent - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-listing-expenses')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'PMP – Agent - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showing-instructions')
	
DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'PMP – Agent - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showings')
GO

DECLARE	@role NVARCHAR(50) = 'Admin - General Manager',
@newRole NVARCHAR(50) = 'Admin - General Manager - 533',
@idwebsite INT = 533

IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @newRole))
BEGIN 
	INSERT INTO Roles(RoleName)
	VALUES(@newRole)
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @newRole),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
	
	UPDATE AR
	SET
		AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @newRole)
	FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
	WHERE A.IdAppUser IN (
						SELECT A.IdAppUser FROM AppUser A
						INNER JOIN Cache_ParentAccounts B
						On A.IdAccountGroup =B .idaccountgroup
						AND A.idaccount = B.IdAccount
						WHERE B.IdWebsite=@idwebsite)
	AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
END


DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Admin - General Manager - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-listing-expenses')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Admin - General Manager - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showing-instructions')
	
DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Admin - General Manager - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showings')
GO

DECLARE	@role NVARCHAR(50) = 'Assistant Administrator',
@newRole NVARCHAR(50) = 'Assistant Administrator - 533',
@idwebsite INT = 533

IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @newRole))
BEGIN 
	INSERT INTO Roles(RoleName)
	VALUES(@newRole)
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @newRole),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
	
	UPDATE AR
	SET
		AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @newRole)
	FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
	WHERE A.IdAppUser IN (
						SELECT A.IdAppUser FROM AppUser A
						INNER JOIN Cache_ParentAccounts B
						On A.IdAccountGroup =B .idaccountgroup
						AND A.idaccount = B.IdAccount
						WHERE B.IdWebsite=@idwebsite)
	AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
END


DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Assistant Administrator - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-listing-expenses')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Assistant Administrator - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showing-instructions')
	
DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Assistant Administrator - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showings')
GO

DECLARE	@role NVARCHAR(50) = 'Marketing Manager',
@newRole NVARCHAR(50) = 'Marketing Manager - 533',
@idwebsite INT = 533

IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @newRole))
BEGIN 
	INSERT INTO Roles(RoleName)
	VALUES(@newRole)
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @newRole),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
	
	UPDATE AR
	SET
		AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @newRole)
	FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
	WHERE A.IdAppUser IN (
						SELECT A.IdAppUser FROM AppUser A
						INNER JOIN Cache_ParentAccounts B
						On A.IdAccountGroup =B .idaccountgroup
						AND A.idaccount = B.IdAccount
						WHERE B.IdWebsite=@idwebsite)
	AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
END


DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Marketing Manager - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-listing-expenses')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Marketing Manager - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showing-instructions')
	
DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Marketing Manager - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showings')
GO

DECLARE	@role NVARCHAR(50) = 'Lead Manager',
@newRole NVARCHAR(50) = 'Lead Manager - 533',
@idwebsite INT = 533

IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @newRole))
BEGIN 
	INSERT INTO Roles(RoleName)
	VALUES(@newRole)
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @newRole),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
	
	UPDATE AR
	SET
		AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @newRole)
	FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
	WHERE A.IdAppUser IN (
						SELECT A.IdAppUser FROM AppUser A
						INNER JOIN Cache_ParentAccounts B
						On A.IdAccountGroup =B .idaccountgroup
						AND A.idaccount = B.IdAccount
						WHERE B.IdWebsite=@idwebsite)
	AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role)
END


DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Lead Manager - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-listing-expenses')

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Lead Manager - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showing-instructions')
	
DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Lead Manager - 533')
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [KEY] = 'view-showings')
GO


