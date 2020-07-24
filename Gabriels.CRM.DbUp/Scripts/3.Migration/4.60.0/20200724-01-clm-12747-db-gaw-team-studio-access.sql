IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Team'
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	SELECT 'Team'
		,526
END

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] = 'view-welcome-cards-option'
LEFT JOIN RolePermissions RP ON RP.IdRole = R.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE R.IdWebsite = 526
	AND R.RoleName = 'Team'
	AND RP.IdRole IS NULL

DECLARE @AppUser_Contexts TABLE (ID INT)

INSERT INTO AppUser_Contexts (
	IdAppUser
	,IdAccountGroup
	,IdAccount
	,IdAgent
	,[Name]
	,IsDefault
	)
OUTPUT INSERTED.IdAppUserContext
INTO @AppUser_Contexts(ID)
SELECT AC.IdAppUser
	,AC.IdAccountGroup
	,T.IdAccount
	,T.IdTeam
	,'Team'
	,0
FROM AppUser_Contexts AC
INNER JOIN TeamAgentAssociation TA ON AC.IdAgent = TA.IdAgent
INNER JOIN Team T ON TA.IdTeam = T.IdTeam
LEFT JOIN AppUser_Contexts D ON AC.IdAppUser = D.IdAppUser
	AND AC.IdAgent = D.IdAgent
WHERE AC.IdAccountGroup = 526
	AND T.Active = 'Y'
	AND D.IdAgent IS NULL
	AND T.[Name] NOT IN (
		'DE Clearing Center Manager'
		,'DE Clearing Center Consultant'
		,'City Realty Manager'
		,'DE Rentals Team'
		,'City Realty Consultant'
		)

INSERT INTO AppUser_Context_Roles
SELECT ID
	,R.IdRole
FROM @AppUser_Contexts
INNER JOIN Roles R ON R.RoleName = 'Team'
	AND R.IdWebsite = 526