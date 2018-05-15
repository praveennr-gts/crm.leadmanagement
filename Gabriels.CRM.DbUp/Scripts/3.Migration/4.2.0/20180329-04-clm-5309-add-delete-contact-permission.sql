INSERT INTO Permissions([Key],PermissionName,Category)
VALUES('delete-contact', 'Delete Contact', 'Contacts')

INSERT INTO RolePermissions(IdRole, IdPermission)
SELECT IdRole, (SELECT IdPermission FROM Permissions WHERE [Key] = 'delete-contact') FROM Roles WHERE RoleName IN ('Master Admin', 'Default Agent')