;WITH AppUserContext_CTE (
	IdAppUserContext
	,Count
	)
AS (
	SELECT b.IdAppUserContext
		,count(b.IdAppUserContext)
	FROM AppUser_Contexts a
	INNER JOIN AppUser_Context_Roles b ON a.IdAppUserContext = b.IdAppUserContext
	GROUP BY b.IdAppUserContext
	)
UPDATE a
SET a.[Name] = d.RoleName
FROM AppUser_Contexts a
INNER JOIN AppUser_Context_Roles b ON a.IdAppUserContext = b.IdAppUserContext
INNER JOIN AppUserContext_CTE c ON a.IdAppUserContext = c.IdAppUserContext
INNER JOIN Roles d ON b.IdRole = d.IdRole
WHERE c.[count] < 2
	AND a.[Name] <> d.RoleName