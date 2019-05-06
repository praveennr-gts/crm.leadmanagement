DECLARE	@role NVARCHAR(50) = 'Default Agent',
@idwebsite INT = 258

IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite))
BEGIN 
	INSERT INTO Roles(RoleName, IdWebsite)
	VALUES(@role, @idwebsite)
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT 
		(SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite),
		IdPermission
	FROM RolePermissions
	WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = 0)
	
	UPDATE AR
	SET
		AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite)
	FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
	WHERE A.IdAppUser IN (
						SELECT A.IdAppUser FROM AppUser A
						INNER JOIN Cache_ParentAccounts B
						On A.IdAccountGroup =B .idaccountgroup
						AND A.idaccount = B.IdAccount
						WHERE B.IdWebsite=@idwebsite)
	AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = 0)
END



DECLARE @permission NVARCHAR(50) = 'view-template';

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite)
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [Key] = @permission)

SET	@role  = 'PMP – Agent'

UPDATE AR
SET
	AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite)
FROM AppUser_Context_Roles AR INNER JOIN AppUser_Contexts A ON AR.IdAppUserContext = A.IdAppUserContext 
WHERE A.IdAppUser IN (
					SELECT A.IdAppUser FROM AppUser A
					INNER JOIN Cache_ParentAccounts B
					On A.IdAccountGroup =B .idaccountgroup
					AND A.idaccount = B.IdAccount
					WHERE B.IdWebsite=@idwebsite)
AND AR.IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = 0)

DELETE FROM RolePermissions
WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = @role AND IdWebsite = @idwebsite)
	AND IdPermission = (SELECT IdPermission FROM Permissions WHERE [Key] = @permission)