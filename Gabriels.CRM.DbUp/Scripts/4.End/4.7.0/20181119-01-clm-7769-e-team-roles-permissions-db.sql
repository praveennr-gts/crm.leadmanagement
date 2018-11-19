

IF NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = 'City Realty Consultant')
BEGIN
	INSERT INTO Roles(RoleName,IdWebsite)
	SELECT 'City Realty Consultant',526
END

GO

IF NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = 'City Realty Manager')
BEGIN
	INSERT INTO Roles(RoleName,IdWebsite)
	SELECT 'City Realty Manager',526
END

GO

DECLARE @IdRole INT

IF NOT EXISTS (SELECT 1 FROM RolePermissions 
			WHERE IdRole IN (SELECT IdRole FROM Roles WHERE RoleName = 'City Realty Consultant') )

SET @IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'City Realty Consultant')

INSERT INTO RolePermissions(IdRole,IdPermission)
SELECT @IdRole,Value 
FROM dbo.Split('0,1,2,3,5,6,8,10,11,16,23,24,26,28,34,35,38,40,41,48,75,76,77,78,81,82,123',',')

GO

IF NOT EXISTS (SELECT 1 FROM RolePermissions 
			WHERE IdRole IN (SELECT IdRole FROM Roles WHERE RoleName = 'City Realty Manager') )

SET @IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'City Realty Manager')

INSERT INTO RolePermissions(IdRole,IdPermission)
SELECT @IdRole,Value 
FROM dbo.Split('0,1,2,3,5,6,8,10,11,16,23,24,26,28,34,35,38,40,41,48,75,76,77,78,81,82,123',',')