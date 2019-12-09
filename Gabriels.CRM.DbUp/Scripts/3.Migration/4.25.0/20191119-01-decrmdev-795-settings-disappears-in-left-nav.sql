DELETE a FROM RolePermissions a
inner join [Permissions] b
on a.IdPermission = b.IdPermission
inner join Roles c
on a.IdRole = c.IdRole
WHERE c.[RoleName] = 'Default Agent'
AND c.IdWebsite = 526
AND b.[Key] IN('view-pocket-listing','manage-users')