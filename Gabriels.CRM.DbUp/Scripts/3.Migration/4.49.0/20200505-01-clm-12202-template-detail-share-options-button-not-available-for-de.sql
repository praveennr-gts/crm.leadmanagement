DECLARE @IdPermission INT

SET @IdPermission = (
		SELECT IdPermission
		FROM [Permissions]
		WHERE [Key] LIKE '%view-template-share-button%'
		)

SELECT DISTINCT a.IdRole
INTO #TEMP33
FROM Roles a
LEFT JOIN RolePermissions b ON a.IdRole = b.IdRole
	AND b.IdPermission = @IdPermission
WHERE a.IdWebsite = 526
	AND b.Idrole IS NULL

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT Idrole
	,@IdPermission
FROM #TEMP33