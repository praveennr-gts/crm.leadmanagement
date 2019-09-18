IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE IdWebsite = 170
			AND RoleName = 'Designer'
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	VALUES (
		'Designer'
		,170
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE IdWebsite = 170
			AND RoleName = 'Office Manager'
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	VALUES (
		'Office Manager'
		,170
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE IdWebsite = 170
			AND RoleName = 'Region Lead Manager'
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	VALUES (
		'Region Lead Manager'
		,170
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE IdWebsite = 170
			AND RoleName = 'Region Agent'
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	VALUES (
		'Region Agent'
		,170
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE IdWebsite = 170
			AND RoleName = 'Assistant'
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		)
	VALUES (
		'Assistant'
		,170
		)
END
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.PermissionName IN (
		'View Deal'
		,'Add Edit Deal'
		,'Delete Deal'
		,'Edit Commission'
		,'Upload Documents'
		,'View Download Documents'
		,'Delete Documents'
		,'View Reports'
		,'Add Edit Service Provider'
		,'View Service Provider'
		,'Delete Service Provider'
		,'Add Review'
		,'View Calendar'
		,'Add Edit Event'
		,'Add Edit Availability'
		,'Exchange Sync'
		,'Google Sync'
		,'View Calendar Public Events'
		,'Post Calendar Public Events'
		,'Update Campaign Scheduled Datetime'
		,'View Workflows'
		,'Add Edit Workflow'
		,'Delete Workflow'
		,'View Listing Alert'
		,'Add Edit Listing Alert'
		,'Archive Campaign'
		,'View Mass Email Details'
		,'Manage Predefined Tags'
		,'Send Eblast Behalf Multiple Agents'
		,'Send Eblast Behalf Single Agent'
		,'Manage Company Tags'
		,'View user name that created tag'
		,'Add Edit Contact Group'
		,'Remove Tags'
		,'View Customer'
		,'View Vendor'
		,'Delete Contact'
		,'View All Notes'
		,'View Contact'
		,'Add Edit Contact'
		,'Download Contact'
		,'Upload Contact'
		,'Add Edit Tags'
		,'Create Groups Teams'
		,'View Lead'
		,'Add Edit Lead'
		,'Delete Lead'
		,'Reassign Lead'
		,'Route Lead'
		,'View My Portfolio Users'
		,'View All Leads'
		,'Download Lead'
		,'Print Listing'
		,'View Listing Report'
		,'View Listing Notes'
		,'View Listing Impressions'
		,'View Listing Expenses'
		,'View Showing Instructions'
		,'Edit Showing Instructions'
		,'View Property Website'
		,'View Showings'
		,'Add Listing Notes'
		,'View Company Listing'
		,'View Sold Listings'
		,'View Links'
		,'Delete Email Listing Template'
		,'Property Website'
		,'View Listings'
		,'View Listing Inquiries'
		,'Enable Listing Cross Marketing'
		,'Manage Account Level Pocket Listing'
		,'View Market Pulse Data'
		,'View Mylisting'
		,'View MLS Listing'
		,'View Expired Listing'
		,'View pocket Listing'
		,'Add Edit Pocket Listing'
		,'Add Listing Enhancement'
		,'Schedule Showings'
		,'View Dashboard'
		,'View Offline Listing'
		,'View Teams'
		,'View Team Users'
		,'View Non Team Users'
		,'View Duplicated Contacts Notification Widget'
		,'View Sales Pipeline Widget'
		,'View Market Pulse Widget'
		,'Add Edit Teams'
		,'Delete Team'
		,'Manage Users'
		,'Login As User'
		,'View Widgets'
		,'Edit Widgets'
		,'Send Email Company Send Only Tag'
		,'Manage Company Send Only Tag'
		,'Associate Company Send Only Tag'
		,'Add Templates'
		,'Edit Templates'
		,'Clone Templates'
		,'Share Templates With Everyone'
		,'Share Templates With Specific Users'
		,'Edit Template Email Settings Custom Sender'
		,'View MyTemplates Option'
		,'View Company Images'
		,'View Print Order'
		,'View Agent Branding'
		,'View Company Template'
		,'View Listing Marketing'
		,'View Branding'
		,'View Template'
		,'Add Edit Templates'
		,'Delete Template'
		,'View Xcelerate Library Template'
		,'Edit Xcelerate Library Template'
		,'Send Email'
		,'View Download Agent Listing Images'
		,'View Download Agent Headshot'
		,'Add Change Agent Headshot'
		,'View Agent Marketing Images'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 170
	AND R.RoleName = 'Master Admin'
	AND RP.IdRole IS NULL
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.PermissionName IN (
		'View Reports'
		,'Add Review'
		,'View Calendar Public Events'
		,'Send Eblast Behalf Multiple Agents'
		,'Send Eblast Behalf Single Agent'
		,'Print Listing'
		,'View Listing Report'
		,'View Listing Notes'
		,'View Listing Impressions'
		,'View Showing Instructions'
		,'Edit Showing Instructions'
		,'View Property Website'
		,'View Showings'
		,'Add Listing Notes'
		,'View Company Listing'
		,'View Sold Listings'
		,'View Links'
		,'Delete Email Listing Template'
		,'Property Website'
		,'View Listings'
		,'View Listing Inquiries'
		,'Enable Listing Cross Marketing'
		,'View Market Pulse Data'
		,'View Mylisting'
		,'View MLS Listing'
		,'View Expired Listing'
		,'View pocket Listing'
		,'Add Edit Pocket Listing'
		,'Add Listing Enhancement'
		,'Schedule Showings'
		,'View Dashboard'
		,'View Offline Listing'
		,'View Teams'
		,'View Team Users'
		,'View Non Team Users'
		,'View Duplicated Contacts Notification Widget'
		,'View Sales Pipeline Widget'
		,'View Market Pulse Widget'
		,'Add Edit Teams'
		,'Delete Team'
		,'Manage Users'
		,'Login As User'
		,'View Widgets'
		,'Edit Widgets'
		,'Send Email Company Send Only Tag'
		,'Manage Company Send Only Tag'
		,'Associate Company Send Only Tag'
		,'Add Templates'
		,'Edit Templates'
		,'Clone Templates'
		,'Share Templates With Everyone'
		,'Share Templates With Specific Users'
		,'Edit Template Email Settings Custom Sender'
		,'View MyTemplates Option'
		,'View Company Images'
		,'View Print Order'
		,'View Agent Branding'
		,'View Company Template'
		,'View Listing Marketing'
		,'View Branding'
		,'View Template'
		,'Add Edit Templates'
		,'Delete Template'
		,'View Xcelerate Library Template'
		,'Edit Xcelerate Library Template'
		,'Send Email'
		,'View Download Agent Listing Images'
		,'View Download Agent Headshot'
		,'Add Change Agent Headshot'
		,'View Agent Marketing Images'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 170
	AND R.RoleName = 'Designer'
	AND RP.IdRole IS NULL
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.PermissionName IN (
		'View Deal'
		,'Add Edit Deal'
		,'Delete Deal'
		,'Edit Commission'
		,'Upload Documents'
		,'View Download Documents'
		,'Delete Documents'
		,'View Reports'
		,'Add Edit Service Provider'
		,'View Service Provider'
		,'Delete Service Provider'
		,'Add Review'
		,'View Calendar'
		,'Add Edit Event'
		,'Add Edit Availability'
		,'Exchange Sync'
		,'View Calendar Public Events'
		,'Update Campaign Scheduled Datetime'
		,'View Workflows'
		,'Add Edit Workflow'
		,'View Listing Alert'
		,'Add Edit Listing Alert'
		,'View Mass Email Details'
		,'Send Eblast Behalf Multiple Agents'
		,'Send Eblast Behalf Single Agent'
		,'Add Edit Contact Group'
		,'Remove Tags'
		,'View Customer'
		,'View Vendor'
		,'Delete Contact'
		,'View All Notes'
		,'View Contact'
		,'Add Edit Contact'
		,'Download Contact'
		,'Upload Contact'
		,'Add Edit Tags'
		,'Create Groups Teams'
		,'View Lead'
		,'Add Edit Lead'
		,'Delete Lead'
		,'Reassign Lead'
		,'Route Lead'
		,'View My Portfolio Users'
		,'View All Leads'
		,'Download Lead'
		,'Print Listing'
		,'View Listing Report'
		,'View Listing Notes'
		,'View Listing Impressions'
		,'View Listing Expenses'
		,'View Showing Instructions'
		,'Edit Showing Instructions'
		,'View Property Website'
		,'View Showings'
		,'Add Listing Notes'
		,'View Company Listing'
		,'View Sold Listings'
		,'View Links'
		,'Delete Email Listing Template'
		,'Property Website'
		,'View Listings'
		,'View Listing Inquiries'
		,'Enable Listing Cross Marketing'
		,'Manage Account Level Pocket Listing'
		,'View Market Pulse Data'
		,'View Mylisting'
		,'View MLS Listing'
		,'View Expired Listing'
		,'View pocket Listing'
		,'Add Edit Pocket Listing'
		,'Add Listing Enhancement'
		,'Schedule Showings'
		,'View Dashboard'
		,'View Offline Listing'
		,'View Teams'
		,'View Team Users'
		,'View Non Team Users'
		,'View Duplicated Contacts Notification Widget'
		,'View Sales Pipeline Widget'
		,'View Market Pulse Widget'
		,'Add Edit Teams'
		,'Delete Team'
		,'Manage Users'
		,'Login As User'
		,'View Widgets'
		,'Edit Widgets'
		,'View MyTemplates Option'
		,'View Company Images'
		,'View Print Order'
		,'View Agent Branding'
		,'View Company Template'
		,'View Listing Marketing'
		,'View Branding'
		,'View Template'
		,'View Xcelerate Library Template'
		,'Send Email'
		,'View Download Agent Listing Images'
		,'View Download Agent Headshot'
		,'Add Change Agent Headshot'
		,'View Agent Marketing Images'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 170
	AND R.RoleName = 'Office Manager'
	AND RP.IdRole IS NULL
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.PermissionName IN (
		'View Reports'
		,'Add Review'
		,'View Calendar'
		,'View Calendar Public Events'
		,'View Workflows'
		,'View Mass Email Details'
		,'View Customer'
		,'View Vendor'
		,'View All Notes'
		,'View Contact'
		,'Add Edit Contact'
		,'Download Contact'
		,'Upload Contact'
		,'Add Edit Tags'
		,'View Lead'
		,'Add Edit Lead'
		,'Delete Lead'
		,'Reassign Lead'
		,'Route Lead'
		,'View My Portfolio Users'
		,'View All Leads'
		,'Download Lead'
		,'View Listing Report'
		,'View Listing Notes'
		,'View Listing Impressions'
		,'View Property Website'
		,'View Showings'
		,'Add Listing Notes'
		,'View Company Listing'
		,'View Sold Listings'
		,'View Links'
		,'Delete Email Listing Template'
		,'Property Website'
		,'View Listings'
		,'View Listing Inquiries'
		,'View Market Pulse Data'
		,'View Mylisting'
		,'View MLS Listing'
		,'View Expired Listing'
		,'View pocket Listing'
		,'View Dashboard'
		,'View Offline Listing'
		,'View Teams'
		,'View Team Users'
		,'View Non Team Users'
		,'View Sales Pipeline Widget'
		,'View Market Pulse Widget'
		,'View Widgets'
		,'View MyTemplates Option'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 170
	AND R.RoleName = 'Region Lead Manager'
	AND RP.IdRole IS NULL
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.PermissionName IN (
		'View Deal'
		,'Add Edit Deal'
		,'Delete Deal'
		,'Edit Commission'
		,'Upload Documents'
		,'View Download Documents'
		,'Delete Documents'
		,'View Reports'
		,'Add Edit Service Provider'
		,'View Service Provider'
		,'Delete Service Provider'
		,'Add Review'
		,'View Calendar'
		,'Add Edit Event'
		,'Add Edit Availability'
		,'Exchange Sync'
		,'View Calendar Public Events (Corporate Events'
		,'Update Campaign Scheduled Datetime'
		,'Add Edit Workflow'
		,'View Listing Alert'
		,'Add Edit Listing Alert'
		,'Archive Campaign'
		,'View Mass Email Details'
		,'Add Edit Contact Group'
		,'Remove Tags'
		,'View Customer'
		,'View Vendor'
		,'Delete Contact'
		,'View All Notes'
		,'View Contact'
		,'Add Edit Contact'
		,'Download Contact'
		,'Upload Contact'
		,'Add Edit Tags'
		,'View Lead'
		,'Add Edit Lead'
		,'Delete Lead'
		,'Download Lead'
		,'Print Listing'
		,'View Listing Report'
		,'View Listing Notes'
		,'View Listing Impressions'
		,'View Listing Expenses'
		,'View Showing Instructions'
		,'Edit Showing Instructions'
		,'View Property Website'
		,'View Showings'
		,'Add Listing Notes'
		,'View Company Listing'
		,'View Sold Listings'
		,'View Links'
		,'View Listings'
		,'View Listing Inquiries'
		,'Enable Listing Cross Marketing'
		,'Manage Account Level Pocket Listing'
		,'View Market Pulse Data'
		,'View Mylisting'
		,'View MLS Listing'
		,'View Expired Listing'
		,'View pocket Listing'
		,'Add Edit Pocket Listing'
		,'Add Listing Enhancement'
		,'Schedule Showings'
		,'View Dashboard'
		,'View Offline Listing'
		,'View Teams'
		,'View Team Users'
		,'View Non Team Users'
		,'View Duplicated Contacts Notification Widget'
		,'View Sales Pipeline Widget'
		,'View Market Pulse Widget'
		,'View Widgets'
		,'View MyTemplates Option'
		,'View Company Images'
		,'View Print Order'
		,'View Agent Branding'
		,'View Company Template'
		,'View Listing Marketing'
		,'View Branding'
		,'View Template'
		,'View Xcelerate Library Template'
		,'Send Email'
		,'View Download Agent Listing Images'
		,'View Download Agent Headshot'
		,'Add Change Agent Headshot'
		,'View Agent Marketing Images'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 170
	AND R.RoleName = 'Region Agent'
	AND RP.IdRole IS NULL
GO

INSERT INTO dbo.[RolePermissions] (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM dbo.Roles R
INNER JOIN dbo.[Permissions] P ON P.PermissionName IN (
		'View Deal'
		,'Add Edit Deal'
		,'Delete Deal'
		,'Edit Commission'
		,'Upload Documents'
		,'View Download Documents'
		,'Delete Documents'
		,'View Reports'
		,'Add Edit Service Provider'
		,'View Service Provider'
		,'Delete Service Provider'
		,'Add Review'
		,'View Calendar'
		,'Add Edit Event'
		,'Add Edit Availability'
		,'Exchange Sync'
		,'View Calendar Public Events'
		,'Update Campaign Scheduled Datetime'
		,'View Listing Alert'
		,'Add Edit Listing Alert'
		,'Archive Campaign'
		,'View Mass Email Details'
		,'Send Eblast Behalf Multiple Agents'
		,'Send Eblast Behalf Single Agent'
		,'Add Edit Contact Group'
		,'Remove Tags'
		,'View Customer'
		,'View Vendor'
		,'Delete Contact'
		,'View All Notes'
		,'View Contact'
		,'Add Edit Contact'
		,'Download Contact'
		,'Upload Contact'
		,'Add Edit Tags'
		,'View Lead'
		,'Add Edit Lead'
		,'Delete Lead'
		,'Download Lead'
		,'Print Listing'
		,'View Listing Report'
		,'View Listing Notes'
		,'View Listing Impressions'
		,'View Showing Instructions'
		,'Edit Showing Instructions'
		,'View Property Website'
		,'View Showings'
		,'Add Listing Notes'
		,'View Company Listing'
		,'View Sold Listings'
		,'View Links'
		,'View Listings'
		,'View Listing Inquiries'
		,'Enable Listing Cross Marketing'
		,'Manage Account Level Pocket Listing'
		,'View Market Pulse Data'
		,'View Mylisting'
		,'View MLS Listing'
		,'View Expired Listing'
		,'View pocket Listing'
		,'Add Edit Pocket Listing'
		,'Add Listing Enhancement'
		,'Schedule Showings'
		,'View Dashboard'
		,'View Offline Listing'
		,'View Teams'
		,'View Team Users'
		,'View Non Team Users'
		,'View Duplicated Contacts Notification Widget'
		,'View Sales Pipeline Widget'
		,'View Market Pulse Widget'
		,'View Widgets'
		,'View MyTemplates Option'
		,'View Company Images'
		,'View Print Order'
		,'View Agent Branding'
		,'View Company Template'
		,'View Listing Marketing'
		,'View Branding'
		,'View Template'
		,'View Xcelerate Library Template'
		,'Send Email'
		,'View Download Agent Listing Images'
		,'View Download Agent Headshot'
		,'Add Change Agent Headshot'
		,'View Agent Marketing Images'
		)
LEFT JOIN dbo.[RolePermissions] RP ON R.IdRole = RP.IdRole
	AND P.IdPermission = RP.IdPermission
WHERE R.IdWebsite = 170
	AND R.RoleName = 'Assistant'
	AND RP.IdRole IS NULL
GO

