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
BEGIN TRY
	INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Admin - General Manager'),IdPermission FROM 
	Permissions WHERE [key] IN('view-calendar','add-edit-event','view-lead','add-edit-lead','delete-lead','reassign-lead','route-lead','view-all-leads','view-mylisting','view-mls-listing','view-expired-listing','view-pocket-listing','add-edit-pocket-listing','add-listing-enhancement','schedule-showings','view-workflows','add-edit-workflow','delete-workflow','view-listing-alert','add-edit-listing-alert','archive-campaign','view-mass-email-details','view-template','add-edit-templates','delete-template','view-xcelerate-library-template','edit-xcelerate-library-template','send-email','view-download-agent-listing-images','view-download-agent-headshot','add-change-agent-headshot','view-agent-marketing-images','view-charts-images','view-contact','add-edit-contact','download-contact','upload-contact','create-tags','create-groups-teams','convert-to-lead','view-deal','add-edit-deal','delete-deal','edit-commission','upload-documents','view-download-documents','delete-documents','view-reports','add-edit-service-provider','view-service-provider','delete-service-provider','add-review','add-edit-teams','delete-team','manage-users','login-as-user','view-rsvp-events','add-edit-rsvp-event','view-aod-task','view-aq-task','view-pmp-task','view-ae-task','pmp-mk-approval','pmp-postcard-designer','aq-task-admin','aq-approval','aod-task-admin','pmp-task-admin','ae-task-admin','view-dashboard','view-offline-listing','view-agent-branding','view-company-template','view-listing-marketing','view-branding','view-teams','view-incoming-spreadsheet','view-outgoing-spreadsheet','view-sold-listings','view-links','view-db-offline-listing','view-company-images','view-print-order','view-customer','view-vendor','view-company-listing','delete-contact')
END TRY	
BEGIN CATCH
END CATCH

---To add Permission for  'Assistant Administrator' role
BEGIN TRY
	INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Assistant Administrator'),IdPermission FROM 
	Permissions WHERE [key] IN('view-calendar','add-edit-event','view-mylisting','view-mls-listing','view-expired-listing','view-pocket-listing','add-edit-pocket-listing','add-listing-enhancement','schedule-showings','view-workflows','add-edit-workflow','delete-workflow','view-listing-alert','add-edit-listing-alert','archive-campaign','view-mass-email-details','view-template','add-edit-templates','delete-template','view-xcelerate-library-template','edit-xcelerate-library-template','send-email','view-download-agent-listing-images','view-download-agent-headshot','add-change-agent-headshot','view-agent-marketing-images','view-charts-images','view-deal','add-edit-deal','delete-deal','edit-commission','upload-documents','view-download-documents','delete-documents','view-reports','add-edit-service-provider','view-service-provider','delete-service-provider','add-review','add-edit-teams','delete-team','manage-users','login-as-user','view-rsvp-events','add-edit-rsvp-event','view-aod-task','view-aq-task','view-pmp-task','view-ae-task','pmp-mk-approval','pmp-postcard-designer','aq-task-admin','aq-approval','aod-task-admin','pmp-task-admin','ae-task-admin','view-dashboard','view-offline-listing','view-agent-branding','view-company-template','view-listing-marketing','view-branding','view-teams','view-incoming-spreadsheet','view-outgoing-spreadsheet','view-sold-listings','view-links','view-db-offline-listing','view-company-images','view-print-order','view-customer','view-vendor','view-company-listing','delete-contact')
END TRY	
BEGIN CATCH
END CATCH

---To add Permission for  'Marketing Manager' role
BEGIN TRY
	INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Marketing Manager'),IdPermission FROM 
	Permissions WHERE [key] IN('view-calendar','add-edit-event','view-mylisting','view-mls-listing','view-expired-listing','view-pocket-listing','add-edit-pocket-listing','add-listing-enhancement','schedule-showings','view-workflows','add-edit-workflow','delete-workflow','view-listing-alert','add-edit-listing-alert','archive-campaign','view-mass-email-details','view-deal','add-edit-deal','delete-deal','edit-commission','upload-documents','view-download-documents','delete-documents','view-reports','add-edit-service-provider','view-service-provider','delete-service-provider','add-review','view-aod-task','view-aq-task','view-pmp-task','view-ae-task','pmp-mk-approval','pmp-postcard-designer','aq-task-admin','aq-approval','aod-task-admin','pmp-task-admin','ae-task-admin','view-dashboard','view-offline-listing','view-incoming-spreadsheet','view-outgoing-spreadsheet','view-sold-listings','view-links','view-db-offline-listing','view-company-images','view-print-order','view-customer','view-vendor','view-company-listing','delete-contact')
END TRY	
BEGIN CATCH
END CATCH

---To add Permission for  'Lead Manager' role
BEGIN TRY
	INSERT INTO  RolePermissions
	SELECT (SELECT IdRole FROM Roles WHERE RoleName='Lead Manager'),IdPermission FROM 
	Permissions WHERE [key] IN('view-calendar','add-edit-event','view-lead','add-edit-lead','delete-lead','reassign-lead','route-lead','view-myportfolio-users','view-all-leads','view-mylisting','view-mls-listing','view-expired-listing','view-pocket-listing','add-edit-pocket-listing','add-listing-enhancement','schedule-showings','view-workflows','add-edit-workflow','delete-workflow','view-listing-alert','add-edit-listing-alert','archive-campaign','view-mass-email-details','view-contact','add-edit-contact','download-contact','upload-contact','create-tags','create-groups-teams','convert-to-lead','view-deal','add-edit-deal','delete-deal','edit-commission','upload-documents','view-download-documents','delete-documents','view-reports','add-edit-service-provider','view-service-provider','delete-service-provider','add-review','view-dashboard','view-offline-listing','view-sold-listings','view-links','view-db-offline-listing','view-customer','view-vendor','view-company-listing','delete-contact')
END TRY	
BEGIN CATCH
END CATCH

---AppUser_Contexts Table insert 
BEGIN TRY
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
END TRY	
BEGIN CATCH
END CATCH

----AppUser_Context_Roles Insert
BEGIN TRY
	INSERT INTO  AppUser_Context_Roles(IdAppUserContext,IdRole)
	SELECT IdAppUserContext, b.IdRole
	FROM AppUser_Contexts a
	INNER JOIN Roles b
	ON a.name=b.RoleName
END TRY	
BEGIN CATCH
END CATCH



