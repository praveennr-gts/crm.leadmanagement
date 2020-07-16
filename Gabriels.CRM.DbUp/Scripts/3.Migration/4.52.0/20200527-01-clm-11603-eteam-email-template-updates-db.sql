DECLARE @IdPermission INT

SELECT DISTINCT Idrole INTO #TEMP FROM Roles WHERE IdWebsite = 526 and RoleName like '%Consultant%'

SET @IdPermission = (SELECT IdPermission FROM Permissions WHERE [key] = 'delete-template')

IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdPermission = @IdPermission and Idrole in(SELECT Idrole FROM #TEMP))
BEGIN
INSERT INTO RolePermissions(IdRole,IdPermission)
SELECT Idrole,@IdPermission FROM #TEMP
END