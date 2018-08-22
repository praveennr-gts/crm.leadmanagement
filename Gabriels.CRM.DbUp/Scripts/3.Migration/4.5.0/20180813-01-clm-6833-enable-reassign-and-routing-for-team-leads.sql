UPDATE Roles SET IdWebsite = 0 WHERE RoleName = 'Reassign Lead' AND IdWebsite = 526

IF(NOT EXISTS(SELECT * FROM Roles WHERE RoleName = 'Route Lead' AND IdWebsite = 0))
	INSERT INTO Roles(RoleName, IdWebsite)
	VALUES('Route Lead', 0)

IF(NOT EXISTS(SELECT * FROM RolePermissions WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Route Lead' AND IdWebsite = 0)
				AND IdPermission = (SELECT IDPERMISSION FROM Permissions WHERE [KEY] = 'route-lead')))
	INSERT INTO RolePermissions(IdRole, IdPermission)
	VALUES((SELECT IdRole FROM Roles WHERE RoleName = 'Route Lead' AND IdWebsite = 0), (SELECT IDPERMISSION FROM Permissions WHERE [KEY] = 'route-lead'))

IF (NOT EXISTS(
	SELECT * FROM AppUser_Context_Roles ACR INNER JOIN
	(SELECT DISTINCT IdAppUserContext, (SELECT IdRole FROM Roles WHERE RoleName = 'Route Lead' AND IdWebsite = 0) IdRole FROM AppUser_Context_Roles 
	WHERE IdAppUserContext IN
		(SELECT IdAppUserContext FROM APPUSER_CONTEXTS
		WHERE IDAPPUSER IN 
			(SELECT IDAPPUSER FROM AppUser A INNER JOIN Cache_ParentAccounts B
			ON A.IdAccountGroup =B.IdAccountGroup AND A.idaccount = B.IdAccount
			WHERE B.IdWebsite=279 AND IdRecord IN (SELECT IdAgent FROM TeamAgentAssociation WHERE IsTeamLeader = 'Y')))) TMP
	ON ACR.IdAppUserContext = TMP.IdAppUserContext AND ACR.IdRole = TMP.IdRole
))
	INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
	SELECT DISTINCT IdAppUserContext, (SELECT IdRole FROM Roles WHERE RoleName = 'Route Lead' AND IdWebsite = 0) FROM AppUser_Context_Roles 
	WHERE IdAppUserContext IN
		(SELECT IdAppUserContext FROM APPUSER_CONTEXTS
		WHERE IDAPPUSER IN 
			(SELECT IDAPPUSER FROM AppUser A INNER JOIN Cache_ParentAccounts B
			ON A.IdAccountGroup =B.IdAccountGroup AND A.idaccount = B.IdAccount
			WHERE B.IdWebsite=279 AND IdRecord IN (SELECT IdAgent FROM TeamAgentAssociation WHERE IsTeamLeader = 'Y')))

IF (NOT EXISTS(
	SELECT * FROM AppUser_Context_Roles ACR INNER JOIN
	(SELECT DISTINCT IdAppUserContext, (SELECT IdRole FROM Roles WHERE RoleName = 'Reassign Lead' AND IdWebsite = 0) IdRole FROM AppUser_Context_Roles 
	WHERE IdAppUserContext IN
		(SELECT IdAppUserContext FROM APPUSER_CONTEXTS
		WHERE IDAPPUSER IN 
			(SELECT IDAPPUSER FROM AppUser A INNER JOIN Cache_ParentAccounts B
			ON A.IdAccountGroup =B.IdAccountGroup AND A.idaccount = B.IdAccount
			WHERE B.IdWebsite=279 AND IdRecord IN (SELECT IdAgent FROM TeamAgentAssociation WHERE IsTeamLeader = 'Y')))) TMP
	ON ACR.IdAppUserContext = TMP.IdAppUserContext AND ACR.IdRole = TMP.IdRole
))
	INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
	SELECT DISTINCT IdAppUserContext, (SELECT IdRole FROM Roles WHERE RoleName = 'Reassign Lead' AND IdWebsite = 0) FROM AppUser_Context_Roles 
	WHERE IdAppUserContext IN
		(SELECT IdAppUserContext FROM APPUSER_CONTEXTS
		WHERE IDAPPUSER IN 
			(SELECT IDAPPUSER FROM AppUser A INNER JOIN Cache_ParentAccounts B
			ON A.IdAccountGroup =B.IdAccountGroup AND A.idaccount = B.IdAccount
			WHERE B.IdWebsite=279 AND IdRecord IN (SELECT IdAgent FROM TeamAgentAssociation WHERE IsTeamLeader = 'Y')))
