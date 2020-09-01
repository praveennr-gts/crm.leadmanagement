---To Insert Role
IF NOT EXISTS (
		SELECT 1
		FROM Roles
		WHERE RoleName = 'Team Leader'
			AND IdWebsite = 526
		)
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		,RoleLevel
		)
	SELECT 'Team Leader'
		,526
		,NULL

DECLARE @IdRole INT

SELECT @IdRole = IdRole
FROM Roles
WHERE RoleName = 'Team Leader'
	AND IdWebsite = 526

DELETE
FROM RolePermissions
WHERE IdRole = @IdRole

---To assign all permission of Default Agent Role to Team Leader Role
INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT @IdRole
	,IdPermission
FROM RolePermissions
WHERE IdRole IN (
		SELECT IdRole
		FROM Roles
		WHERE RoleName = 'Default Agent'
			AND IdWebsite = 526
		)

---Update Teams Leaders from Default Agent Role to Team Leader Role
UPDATE e
SET e.IdRole = @IdRole
FROM Team a
INNER JOIN TeamAgentAssociation b ON a.IdTeam = b.IdTeam
INNER JOIN AppUser c ON a.IdAccountGroup = c.IdAccountGroup
	AND b.IdAgent = c.IdRecord
INNER JOIN AppUser_Contexts d ON c.IdAppUser = d.IdAppUser
INNER JOIN AppUser_Context_Roles e ON d.IdAppUserContext = e.IdAppUserContext
INNER JOIN Roles f ON e.IdRole = f.IdRole
	AND f.RoleName = 'Default Agent'
WHERE a.IdAccountGroup = 526
	AND IsTeamLeader = 'Y'
	AND c.active = 'Y'
	AND a.Active = 'Y'

---Update Role Name in AppUser_Contexts table
UPDATE d
SET d.Name = 'Team Leader'
FROM Team a
INNER JOIN TeamAgentAssociation b ON a.IdTeam = b.IdTeam
INNER JOIN AppUser c ON a.IdAccountGroup = c.IdAccountGroup
	AND b.IdAgent = c.IdRecord
INNER JOIN AppUser_Contexts d ON c.IdAppUser = d.IdAppUser
INNER JOIN AppUser_Context_Roles e ON d.IdAppUserContext = e.IdAppUserContext
INNER JOIN Roles f ON e.IdRole = f.IdRole
	AND f.RoleName = 'Team Leader'
WHERE a.IdAccountGroup = 526
	AND IsTeamLeader = 'Y'
	AND c.active = 'Y'
	AND a.Active = 'Y'