DELETE FROM RolePermissions WHERE IdRole IN 
	(SELECT IdRole FROM Roles
	WHERE IdWebsite = 533 AND RoleName IN ('PMP – Designer', 'PMP – Agent'))

DELETE FROM Roles
WHERE IdWebsite = 533 AND RoleName IN ('PMP – Designer', 'PMP – Agent')