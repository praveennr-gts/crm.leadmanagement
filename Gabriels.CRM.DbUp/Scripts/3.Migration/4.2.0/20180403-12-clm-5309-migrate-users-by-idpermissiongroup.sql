-----To Insert Roles
IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = 'Admin - General Manager'))
	INSERT INTO Roles(RoleName)
	SELECT 'Admin - General Manager'
IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = 'Assistant Administrator'))
	INSERT INTO Roles(RoleName)
	SELECT 'Assistant Administrator'
IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = 'Marketing Manager'))
	INSERT INTO Roles(RoleName)
	SELECT 'Marketing Manager'
IF(NOT EXISTS(SELECT 1 FROM Roles WHERE RoleName = 'Lead Manager'))
	INSERT INTO Roles(RoleName)
	SELECT 'Lead Manager'

----To add Permission for  'Admin - General Manager' role
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-calendar'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-calendar'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-event'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-event'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'reassign-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'reassign-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'route-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'route-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-all-leads'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-all-leads'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mylisting'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mylisting'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mls-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mls-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-expired-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-expired-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-pocket-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-pocket-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-pocket-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-pocket-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-listing-enhancement'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-listing-enhancement'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'schedule-showings'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'schedule-showings'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-workflows'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-workflows'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-workflow'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-workflow'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-workflow'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-workflow'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listing-alert'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-listing-alert'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-listing-alert'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-listing-alert'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'archive-campaign'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'archive-campaign'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mass-email-details'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mass-email-details'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-template'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-template'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-templates'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-templates'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-template'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-template'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-xcelerate-library-template'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-xcelerate-library-template'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'edit-xcelerate-library-template'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'edit-xcelerate-library-template'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'send-email'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'send-email'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-download-agent-listing-images'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-download-agent-listing-images'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-download-agent-headshot'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-download-agent-headshot'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-change-agent-headshot'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-change-agent-headshot'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-agent-marketing-images'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-agent-marketing-images'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-charts-images'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-charts-images'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-contact'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-contact'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'download-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'download-contact'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'upload-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'upload-contact'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'create-tags'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'create-tags'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'create-groups-teams'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'create-groups-teams'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'convert-to-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'convert-to-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'edit-commission'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'edit-commission'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'upload-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'upload-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-download-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-download-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-reports'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-reports'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-review'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-review'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-teams'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-teams'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-team'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-team'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'manage-users'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'manage-users'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'login-as-user'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'login-as-user'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-rsvp-events'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-rsvp-events'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-rsvp-event'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-rsvp-event'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-aod-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-aod-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-aq-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-aq-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-pmp-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-pmp-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-ae-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-ae-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'pmp-mk-approval'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'pmp-mk-approval'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'pmp-postcard-designer'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'pmp-postcard-designer'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'aq-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'aq-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'aq-approval'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'aq-approval'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'aod-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'aod-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'pmp-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'pmp-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'ae-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'ae-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-dashboard'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-dashboard'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-offline-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-offline-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-agent-branding'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-agent-branding'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-company-template'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-company-template'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listing-marketing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-listing-marketing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-branding'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-branding'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-teams'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-teams'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-incoming-spreadsheet'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-incoming-spreadsheet'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-outgoing-spreadsheet'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-outgoing-spreadsheet'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-sold-listings'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-sold-listings'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-links'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-links'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-db-offline-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-db-offline-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-company-images'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-company-images'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-print-order'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-print-order'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-customer'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-customer'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-vendor'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-vendor'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-company-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-company-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Admin - General Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-contact'
END


---To add Permission for  'Assistant Administrator' role
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-calendar'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-calendar'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-event'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-event'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mylisting'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mylisting'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mls-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mls-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-expired-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-expired-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-pocket-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-pocket-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-pocket-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-pocket-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-listing-enhancement'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-listing-enhancement'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'schedule-showings'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'schedule-showings'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-workflows'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-workflows'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-workflow'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-workflow'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-workflow'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-workflow'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listing-alert'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-listing-alert'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-listing-alert'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-listing-alert'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'archive-campaign'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'archive-campaign'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mass-email-details'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mass-email-details'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-template'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-template'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-templates'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-templates'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-template'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-template'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-xcelerate-library-template'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-xcelerate-library-template'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'edit-xcelerate-library-template'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'edit-xcelerate-library-template'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'send-email'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'send-email'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-download-agent-listing-images'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-download-agent-listing-images'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-download-agent-headshot'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-download-agent-headshot'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-change-agent-headshot'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-change-agent-headshot'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-agent-marketing-images'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-agent-marketing-images'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-charts-images'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-charts-images'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'edit-commission'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'edit-commission'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'upload-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'upload-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-download-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-download-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-reports'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-reports'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-review'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-review'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-teams'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-teams'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-team'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-team'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'manage-users'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'manage-users'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'login-as-user'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'login-as-user'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-rsvp-events'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-rsvp-events'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-rsvp-event'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-rsvp-event'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-aod-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-aod-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-aq-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-aq-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-pmp-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-pmp-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-ae-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-ae-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'pmp-mk-approval'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'pmp-mk-approval'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'pmp-postcard-designer'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'pmp-postcard-designer'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'aq-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'aq-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'aq-approval'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'aq-approval'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'aod-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'aod-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'pmp-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'pmp-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'ae-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'ae-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-dashboard'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-dashboard'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-offline-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-offline-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-agent-branding'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-agent-branding'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-company-template'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-company-template'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listing-marketing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-listing-marketing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-branding'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-branding'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-teams'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-teams'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-incoming-spreadsheet'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-incoming-spreadsheet'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-outgoing-spreadsheet'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-outgoing-spreadsheet'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-sold-listings'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-sold-listings'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-links'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-links'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-db-offline-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-db-offline-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-company-images'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-company-images'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-print-order'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-print-order'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-customer'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-customer'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-vendor'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-vendor'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-company-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'view-company-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Assistant Administrator') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-contact'
END


---To add Permission for  'Marketing Manager' role
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-calendar'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-calendar'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-event'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-event'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mylisting'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mylisting'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mls-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mls-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-expired-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-expired-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-pocket-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-pocket-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-pocket-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-pocket-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-listing-enhancement'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-listing-enhancement'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'schedule-showings'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'schedule-showings'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-workflows'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-workflows'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-workflow'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-workflow'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-workflow'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-workflow'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listing-alert'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-listing-alert'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-listing-alert'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-listing-alert'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'archive-campaign'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'archive-campaign'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mass-email-details'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mass-email-details'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'edit-commission'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'edit-commission'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'upload-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'upload-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-download-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-download-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-reports'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-reports'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-review'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-review'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-aod-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-aod-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-aq-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-aq-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-pmp-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-pmp-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-ae-task'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-ae-task'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'pmp-mk-approval'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'pmp-mk-approval'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'pmp-postcard-designer'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'pmp-postcard-designer'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'aq-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'aq-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'aq-approval'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'aq-approval'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'aod-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'aod-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'pmp-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'pmp-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'ae-task-admin'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'ae-task-admin'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-dashboard'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-dashboard'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-offline-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-offline-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-incoming-spreadsheet'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-incoming-spreadsheet'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-outgoing-spreadsheet'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-outgoing-spreadsheet'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-sold-listings'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-sold-listings'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-links'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-links'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-db-offline-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-db-offline-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-company-images'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-company-images'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-print-order'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-print-order'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-customer'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-customer'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-vendor'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-vendor'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-company-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-company-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Marketing Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-contact'
END


---To add Permission for  'Lead Manager' role
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-calendar'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-calendar'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-event'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-event'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'reassign-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'reassign-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'route-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'route-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-myportfolio-users'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-myportfolio-users'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-all-leads'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-all-leads'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mylisting'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mylisting'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mls-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mls-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-expired-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-expired-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-pocket-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-pocket-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-pocket-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-pocket-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-listing-enhancement'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-listing-enhancement'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'schedule-showings'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'schedule-showings'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-workflows'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-workflows'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-workflow'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-workflow'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-workflow'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-workflow'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-listing-alert'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-listing-alert'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-listing-alert'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-listing-alert'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'archive-campaign'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'archive-campaign'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-mass-email-details'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-mass-email-details'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-contact'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-contact'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'download-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'download-contact'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'upload-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'upload-contact'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'create-tags'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'create-tags'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'create-groups-teams'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'create-groups-teams'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'convert-to-lead'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'convert-to-lead'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-deal'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-deal'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'edit-commission'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'edit-commission'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'upload-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'upload-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-download-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-download-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-documents'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-documents'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-reports'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-reports'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-edit-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-edit-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-service-provider'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-service-provider'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'add-review'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'add-review'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-dashboard'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-dashboard'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-offline-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-offline-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-sold-listings'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-sold-listings'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-links'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-links'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-db-offline-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-db-offline-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-customer'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-customer'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-vendor'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-vendor'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'view-company-listing'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'view-company-listing'
END
IF NOT EXISTS(SELECT 1 FROM RolePermissions WHERE IdRole = (SELECT IDROLE FROM ROLES WHERE ROLENAME = 'Lead Manager') 
AND IdPermission = (SELECT IDPERMISSION FROM PERMISSIONS WHERE [KEY] = 'delete-contact'))
BEGIN
        INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] = 'delete-contact'
END


---AppUser_Contexts Table insert 

	INSERT INTO AppUser_Contexts(IdAppUser,IdAccountGroup,IdAccount,IdAgent,Name)
	SELECT IdAppUser,IdAccountGroup,IdAccount,NULL,'Master Admin'
	FROM AppUser WHERE IdPermissionGroup>=1000 AND RecordType=3 AND Active='Y'
	UNION
	SELECT IdAppUser,IdAccountGroup,IdAccount,IdRecord,'Default Agent'
	FROM AppUser WHERE IdPermissionGroup=1000 AND RecordType=2 AND Active='Y'
	AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount)<>948
	UNION
	SELECT IdAppUser,IdAccountGroup,IdAccount,NULL,'PMP – Designer'
	FROM AppUser WHERE IdPermissionGroup=600 AND RecordType=3 AND Active='Y'
	UNION
	SELECT IdAppUser,IdAccountGroup,IdAccount,IdRecord,'PMP – Agent'
	FROM AppUser WHERE IdPermissionGroup=1000 AND RecordType=2 AND Active='Y'
	AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount)=948
	UNION
	SELECT IdAppUser,IdAccountGroup,IdAccount,IdRecord,'AOD - Assistant'
	FROM AppUser WHERE IdPermissionGroup=500 AND RecordType=3 AND Active='Y'
	AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup,IdAccount)=948
	UNION
	SELECT IdAppUser,IdAccountGroup,IdAccount,NULL,'Admin - General Manager'
	FROM AppUser WHERE IdPermissionGroup=750 AND RecordType=3 AND Active='Y'
	UNION
	SELECT IdAppUser,IdAccountGroup,IdAccount,NULL,'Assistant Administrator'
	FROM AppUser WHERE IdPermissionGroup=700 AND RecordType=3 AND Active='Y'
	UNION
	SELECT IdAppUser,IdAccountGroup,IdAccount,NULL,'Marketing Manager'
	FROM AppUser WHERE IdPermissionGroup=800 AND RecordType=3 AND Active='Y'
	UNION
	SELECT IdAppUser,IdAccountGroup,IdAccount,NULL,'Lead Manager'
	FROM AppUser WHERE IdPermissionGroup=900 AND RecordType=3 AND Active='Y'


----AppUser_Context_Roles Insert

	INSERT INTO  AppUser_Context_Roles(IdAppUserContext,IdRole)
	SELECT IdAppUserContext, b.IdRole
	FROM AppUser_Contexts a
	INNER JOIN Roles b
	ON a.name=b.RoleName




