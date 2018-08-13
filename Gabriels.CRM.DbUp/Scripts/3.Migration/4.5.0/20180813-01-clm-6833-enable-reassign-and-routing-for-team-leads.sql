UPDATE Roles SET IdWebsite = 0 WHERE RoleName = 'Reassign Lead' AND IdWebsite = 526
	
INSERT INTO Roles(RoleName, IdWebsite)
VALUES('Route Lead', 0)

INSERT INTO RolePermissions(IdRole, IdPermission)
VALUES((SELECT IdRole FROM Roles WHERE RoleName = 'Route Lead' AND IdWebsite = 0), (SELECT IDPERMISSION FROM Permissions WHERE [KEY] = 'route-lead'))

INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
	SELECT DISTINCT IdAppUserContext, (SELECT IdRole FROM Roles WHERE RoleName = 'Route Lead' AND IdWebsite = 0) FROM AppUser_Context_Roles 
	WHERE IdAppUserContext IN
		(SELECT IdAppUserContext FROM APPUSER_CONTEXTS
		WHERE IDAPPUSER IN 
			(SELECT IDAPPUSER FROM AppUser A INNER JOIN Cache_ParentAccounts B
			ON A.IdAccountGroup =B.IdAccountGroup AND A.idaccount = B.IdAccount
			WHERE B.IdWebsite=279 AND IdRecord IN (SELECT IdAgent FROM TeamAgentAssociation WHERE IsTeamLeader = 'Y')))

INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
	SELECT DISTINCT IdAppUserContext, (SELECT IdRole FROM Roles WHERE RoleName = 'Reassign Lead' AND IdWebsite = 0) FROM AppUser_Context_Roles 
	WHERE IdAppUserContext IN
		(SELECT IdAppUserContext FROM APPUSER_CONTEXTS
		WHERE IDAPPUSER IN 
			(SELECT IDAPPUSER FROM AppUser A INNER JOIN Cache_ParentAccounts B
			ON A.IdAccountGroup =B.IdAccountGroup AND A.idaccount = B.IdAccount
			WHERE B.IdWebsite=279 AND IdRecord IN (SELECT IdAgent FROM TeamAgentAssociation WHERE IsTeamLeader = 'Y')))
