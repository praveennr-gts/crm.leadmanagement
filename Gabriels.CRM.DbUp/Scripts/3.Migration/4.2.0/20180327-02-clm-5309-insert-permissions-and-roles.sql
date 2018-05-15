--BEGIN TRANSACTION PERMISSIONS_INSERT
	IF(DB_NAME()='CRM_Dev')
	BEGIN
		DELETE FROM dbo.AppUser_Context_Roles
		DELETE FROM dbo.AppUser_Contexts
	END

	DELETE FROM RolePermissions
	DELETE FROM Roles
	DELETE FROM  Permissions
	
--INSERT PERMISSIONS
	DBCC CHECKIDENT ('Permissions', RESEED, 0);
	
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-calendar', 'View Calendar', 'Calendar')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-edit-event', 'Add Edit Event', 'Calendar')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-lead', 'View Lead', 'Leads')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-edit-lead', 'Add Edit Lead', 'Leads')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('delete-lead', 'Delete Lead', 'Leads')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('reassign-lead', 'Reassign Lead', 'Leads')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('route-lead', 'Route Lead', 'Leads')  
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-myportfolio-users', 'View My Portfolio Users', 'Leads')  
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-all-leads', 'View All Leads', 'Leads')   
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-mylisting', 'View Mylisting', 'Listings')
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-mls-listing', 'View MLS Listing', 'Listings')
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-expired-listing', 'View Expired Listing', 'Listings')      
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-pocket-listing', 'View pocket Listing', 'Listings')
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-edit-pocket-listing', 'Add Edit Pocket Listing', 'Listings')        
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-listing-enhancement', 'Add Listing Enhancement', 'Listings')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('schedule-showings', 'Schedule Showings', 'Listings')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-workflows', 'View Workflows', 'Campaigns')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-edit-workflow', 'Add Edit Workflow', 'Campaigns')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('delete-workflow', 'Delete Workflow', 'Campaigns')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-listing-alert', 'View Listing Alert', 'Campaigns')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-edit-listing-alert', 'Add Edit Listing Alert', 'Campaigns')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('archive-campaign', 'Archive Campaign', 'Campaigns') 
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-mass-email-details', 'View Mass Email Details', 'Campaigns')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-template', 'View Template', 'Templates')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-edit-templates', 'Add Edit Templates', 'Templates')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('delete-template', 'Delete Template', 'Templates')      
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-xcelerate-library-template', 'View Xcelerate Library Template', 'Templates')
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('edit-xcelerate-library-template', 'Edit Xcelerate Library Template', 'Templates')
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('send-email', 'Send Email', 'Templates')    
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-download-agent-listing-images', 'View Download Agent Listing Images', 'Templates')   
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-download-agent-headshot', 'View Download Agent Headshot', 'Templates')   
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-change-agent-headshot', 'Add Change Agent Headshot', 'Templates')   
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-agent-marketing-images', 'View Agent Marketing Images', 'Templates')   
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-charts-images', 'View Charts Images', 'Templates')     
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-contact', 'View Contact', 'Contacts')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-edit-contact', 'Add Edit Contact', 'Contacts')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('download-contact', 'Download Contact', 'Contacts')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('upload-contact', 'Upload Contact', 'Contacts')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('create-tags', 'Create Tags', 'Contacts')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('create-groups-teams', 'Create Groups Teams', 'Contacts')      
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('convert-to-lead', 'Convert To Lead', 'Contacts')
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-deal', 'View Deal', 'Business Deals')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-edit-deal', 'Add Edit Deal', 'Business Deals')   
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('delete-deal', 'Delete Deal', 'Business Deals')
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('edit-commission', 'Edit Commission', 'Business Deals')   
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('upload-documents', 'Upload Documents', 'Business Documents')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-download-documents', 'View Download Documents', 'Business Documents')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('delete-documents', 'Delete Documents', 'Business Documents')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-reports', 'View Reports', 'Business Reports')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-edit-service-provider', 'Add Edit Service Provider', 'Business Service Providers')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-service-provider', 'View Service Provider', 'Business Service Providers')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('delete-service-provider', 'Delete Service Provider', 'Business Service Providers')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-review', 'Add Review', 'Business Service Providers')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-edit-teams', 'Add Edit Teams', 'Settings Users')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('delete-team', 'Delete Team', 'Settings Users')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('manage-users', 'Manage Users', 'Settings Users')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('login-as-user', 'Login As User', 'Settings Users')      
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-widgets', 'View Widgets', 'Settings Users') 
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('edit-widgets', 'Edit Widgets', 'Settings Users') 
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-rsvp-events', 'View RSVP Events', 'Settings Users') 
		INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('add-edit-rsvp-event', 'Add Edit RSVP Event', 'Settings Users') 
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-aod-task', 'View Aod Task', 'Projects')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-aq-task', 'View Aq Task', 'Projects')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-pmp-task', 'View Pmp Task', 'Projects')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('view-ae-task', 'View Ae Task', 'Projects')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('pmp-mk-approval', 'Pmp Mk Approval', 'Projects')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('pmp-postcard-designer', 'Pmp Postcard Designer', 'Projects')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('aq-task-admin', 'Aq Task Admin', 'Projects')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('aq-approval', 'Aq Approval', 'Projects')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('aod-task-admin', 'Aod Task Admin', 'Projects')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('pmp-task-admin', 'Pmp Task Admin', 'Projects')      
	INSERT INTO Permissions([Key], PermissionName, Category) VALUES ('ae-task-admin', 'Ae Task Admin', 'Projects')      

--INSERT ROLES
	DBCC CHECKIDENT ('Roles', RESEED, 0);
		
	INSERT INTO Roles(RoleName)
	VALUES ('Master Admin')
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT (SELECT IdRole FROM Roles WHERE RoleName = 'Master Admin') AS IdRole, IdPermission
	FROM Permissions
---------------------------------------------------------	
	INSERT INTO Roles(RoleName)
	VALUES ('Default Agent')

	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT (SELECT IdRole FROM Roles WHERE RoleName = 'Default Agent') AS IdRole, IdPermission
	FROM Permissions WHERE [Key] IN 
	('view-calendar'
	, 'add-edit-event'
	, 'view-lead'
	, 'add-edit-lead'
	, 'delete-lead'
	, 'view-mylisting'
	, 'view-mls-listing'
	, 'view-expired-listing'
	, 'view-pocket-listing'
	, 'add-edit-pocket-listing'
	, 'add-listing-enhancement'
	, 'schedule-showings'
	, 'view-workflows'
	, 'add-edit-workflow'
	, 'delete-workflow'
	, 'view-listing-alert'
	, 'add-edit-listing-alert'
	, 'view-mass-email-details'
	, 'view-template'
	, 'add-edit-templates'
	, 'delete-template'
	, 'view-xcelerate-library-template'
	, 'edit-xcelerate-library-template'
	, 'send-email'
	, 'view-download-agent-listing-images'
	, 'view-agent-marketing-images'
	, 'view-charts-images'
	, 'view-contact'
	, 'add-edit-contact'
	, 'download-contact'
	, 'upload-contact'
	, 'create-tags'
	, 'convert-to-lead'
	, 'view-deal'
	, 'add-edit-deal'
	, 'add-edit-service-provider'
	, 'view-service-provider'
	, 'add-review')
	
	INSERT INTO Roles(RoleName)
	VALUES ('PMP – Designer')
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT (SELECT IdRole FROM Roles WHERE RoleName = 'PMP – Designer') AS IdRole, IdPermission
	FROM Permissions WHERE [Key] IN 
	('view-calendar'
	, 'add-edit-event'
	, 'view-mylisting'
	, 'view-mls-listing'
	, 'view-expired-listing'
	, 'view-pocket-listing'
	, 'add-listing-enhancement'
	, 'view-template'
	, 'add-edit-templates'
	, 'delete-template'
	, 'view-xcelerate-library-template'
	, 'edit-xcelerate-library-template'
	, 'send-email'
	, 'view-download-agent-listing-images'
	, 'view-download-agent-headshot'
	, 'add-change-agent-headshot'
	, 'view-agent-marketing-images'
	, 'view-charts-images'
	, 'view-contact'
	, 'upload-contact'
	, 'view-pmp-task'
	, 'pmp-task-admin')
---------------------------------------------------------
	INSERT INTO Roles(RoleName)
	VALUES ('PMP – Agent')
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT (SELECT IdRole FROM Roles WHERE RoleName = 'PMP – Agent') AS IdRole, IdPermission
	FROM Permissions WHERE [Key] IN ('view-pmp-task', 'pmp-task-admin')
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT (SELECT IdRole FROM Roles WHERE RoleName = 'PMP – Agent') AS IdRole, IdPermission
	FROM RolePermissions WHERE IdRole = (SELECT IdRole FROM Roles WHERE RoleName = 'Default Agent')
---------------------------------------------------------
	INSERT INTO Roles(RoleName)
	VALUES ('AOD - Assistant')
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT (SELECT IdRole FROM Roles WHERE RoleName = 'AOD - Assistant') AS IdRole, IdPermission
	FROM Permissions WHERE [Key] IN 
	('view-calendar'
	, 'add-edit-event'
	, 'view-mylisting'
	, 'view-mls-listing'
	, 'view-expired-listing'
	, 'view-pocket-listing'
	, 'add-listing-enhancement'
	, 'view-lead'
	, 'view-contact'
	, 'upload-contact'
	, 'view-aod-task'
	, 'aod-task-admin')
---------------------------------------------------------
	INSERT INTO Roles(RoleName)
	VALUES ('AQ – Approval person')
	
	INSERT INTO RolePermissions(IdRole, IdPermission)
	SELECT (SELECT IdRole FROM Roles WHERE RoleName = 'AQ – Approval person') AS IdRole, IdPermission
	FROM Permissions WHERE [Key] IN 
	('view-aq-task'
	, 'aq-task-admin'
	, 'aq-approval')
---------------------------------------------------------

	IF(DB_NAME()='CRM_Dev')
	BEGIN
		INSERT INTO AppUser_Contexts(IdAppUserContext, IdAppUser, IdAccountGroup, IdAccount, IdAgent, Name)
		VALUES(1, 30, 10, 83246, NULL, 'Admin Context')

		INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
		VALUES(1, 1)
		INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
		VALUES(1, 2)
		INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
		VALUES(1, 3)
		INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
		VALUES(1, 4)
		INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
		VALUES(1, 5)
		INSERT INTO AppUser_Context_Roles(IdAppUserContext, IdRole)
		VALUES(1, 6)
	END
--ROLLBACK TRANSACTION PERMISSIONS_INSERT