--CREATE NEW ROLE 'City Realty Consultant' FOR DE
DECLARE @role NVARCHAR(50) = 'City Realty Consultant'
	,@idwebsite INT = 526

IF (
		NOT EXISTS (
			SELECT 1
			FROM Roles
			WHERE RoleName = @role
				AND IdWebsite = @idwebsite
			)
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	VALUES (
		@role
		,@idwebsite
		)

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = @role
				AND IdWebsite = @idwebsite
			)
		,IdPermission
	FROM Permissions WHERE PermissionName in 
	('View Deal',
	'View Reports',
	'View Incoming Spreadsheet',
	'View Outgoing Spreadsheet',
	'View Calendar',
	'Add Edit Event',
	'View Workflows',
	'View Contact',
	'Add Edit Contact',
	'Add Edit Tags',
	'Convert To Lead',
	'View Customer',
	'View Lead',
	'Add Edit Lead',
	'Reassign Lead',
	'Route Lead',
	'View All Leads',
	'View MLS Listing',
	'View Expired Listing',
	'View Sold Listings',
	'View Links',
	'View Teams',
	'View Template',
	'Add Edit Templates',
	'Send Email')
END

--CREATE NEW ROLE 'City Realty Manager' FOR DE
SET @role = 'City Realty Manager'

IF (
		NOT EXISTS (
			SELECT 1
			FROM Roles
			WHERE RoleName = @role
				AND IdWebsite = @idwebsite
			)
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	VALUES (
		@role
		,@idwebsite
		)

	INSERT INTO RolePermissions (
		IdRole
		,IdPermission
		)
	SELECT (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = @role
				AND IdWebsite = @idwebsite
			)
		,IdPermission
	FROM Permissions WHERE PermissionName in 
	('View Deal',
	'View Reports',
	'View Incoming Spreadsheet',
	'View Outgoing Spreadsheet',
	'View Calendar',
	'Add Edit Event',
	'View Workflows',
	'View Contact',
	'Add Edit Contact',
	'Add Edit Tags',
	'Convert To Lead',
	'View Customer',
	'View Lead',
	'Add Edit Lead',
	'Reassign Lead',
	'Route Lead',
	'View All Leads',
	'View MLS Listing',
	'View Expired Listing',
	'View Sold Listings',
	'View Links',
	'View Teams',
	'View Template',
	'Add Edit Templates',
	'Send Email')
END


