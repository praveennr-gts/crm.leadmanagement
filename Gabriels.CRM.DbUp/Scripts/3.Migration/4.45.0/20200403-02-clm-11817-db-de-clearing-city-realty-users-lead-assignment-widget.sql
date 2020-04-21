Update a
set a.IsAssignedThroughRouting=1
From Contact a 
Inner Join Lead b
ON a.IdContact=b.IdContact
Inner Join Log_LeadRoutingLeads c
On b.Idlead=c.IdLead
Inner Join ContactSecondaryOwners d
On b.IdContact=d.IdContact

GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Permissions
		WHERE [key] = 'view-lead-assignment-widget'
		)
BEGIN
	INSERT INTO Permissions (
		PermissionName
		,[Key]
		,Category
		)
	SELECT 'View Lead Assignment Widget'
		,'view-lead-assignment-widget'
		,'Sync'
END
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.[Key] = 'view-lead-assignment-widget'
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE RP.IdRole IS NULL
AND R.IdWebsite = 526
AND R.RoleName IN('City Realty Consultant','City Realty Manager','Clearing Center Manager','Clearing Center Consultant')
