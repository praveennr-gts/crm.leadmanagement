IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Master Admin'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Master Admin'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Admin - General Manager'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Admin - General Manager'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Assistant Administrator'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Assistant Administrator'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Lead Manager'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Lead Manager'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Marketing Manager'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Marketing Manager'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName = 'Default Agent'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'Default Agent'
		,526
END
GO

IF NOT EXISTS (
		SELECT *
		FROM Roles
		WHERE RoleName LIKE '%Designer%'
			AND IdWebsite = 526
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT 'DE Designer'
		,526
END
GO

DECLARE @MasterAdminIdRole INT
	,@AdminGeneralManagerIdRole INT
	,@AssistantAdminIdRole INT
	,@LeadManagerIdRole INT
	,@MarketingManagerIdRole INT
	,@DefaultAgentIdRole INT
	,@DesignerIdRole INT
	,@MinId INT
	,@MaxId INT
	,@IdRole INT
	,@RoleName VARCHAR(100)
	,@Agentfirstname VARCHAR(100)
	,@AgentLastName VARCHAR(100)
	,@AgentEmail VARCHAR(100)
	,@IdAppuser INT
	,@MindId1 INT
	,@MaxId1 INT
	,@IdRecord VARCHAR(50)

SET @MasterAdminIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Master Admin'
		)
SET @AdminGeneralManagerIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Admin - General Manager'
		)
SET @AssistantAdminIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Assistant Administrator'
		)
SET @LeadManagerIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Lead Manager'
		)
SET @MarketingManagerIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Marketing Manager'
		)
SET @DefaultAgentIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName = 'Default Agent'
		)
SET @DesignerIdRole = (
		SELECT IdRole
		FROM Roles
		WHERE IdWebsite = 526
			AND RoleName LIKE '%DE Designer%'
		)

CREATE TABLE #TEMP (
	Id INT Identity
	,AgentFirstName VARCHAR(100)
	,AgentLastName VARCHAR(100)
	,AgentEmail VARCHAR(100)
	,AssociatedPermissionLevel VARCHAR(100)
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Sharon'
	,'Cook'
	,'Sharon.cook@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Emery'
	,'Holton'
	,'emery.holton@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Lauren'
	,'Garrity'
	,'lauren.garrity@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Stephen'
	,'Kotler'
	,'SKotler@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Jay'
	,'Parker'
	,'jay.parker@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Natasha'
	,'Mahan'
	,'Natasha.mahan@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Gus'
	,'Rubio'
	,'Gus.Rubio@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Bill'
	,'Begert'
	,'Bill.Begert@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Jeffrey'
	,'Hummel'
	,'jeffrey.hummel@elliman.com'
	,'Default Agent'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Jeffrey'
	,'Meldgin'
	,'Jeffrey.Meldgin@elliman.com'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Scott'
	,'Enstine'
	,'Scott.Enstine@elliman.com'
	,'DE Designer'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Teddy'
	,'Baxter'
	,'teddy.baxter@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Michael'
	,'Miranda'
	,'michael.miranda@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Paul'
	,'Booth'
	,'paul.booth@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Farnam'
	,'Shadmani'
	,'Farnam.Shadmani@elliman.com'
	,'Master Admin'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Lorie'
	,'D''Alessio'
	,'lorie.dalessio@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Robin'
	,'schmid'
	,'Robin.schmid@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Dawnelle'
	,'Gibson'
	,'Dawnelle.Gibson@elliman.com'
	,'Trainer'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Jeffrey Scott'
	,'Stanton'
	,'jeffrey.stanton@elliman.com'
	,'Trainer'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Juliana'
	,'Cooper'
	,'Juliana.Cooper@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Emily'
	,'Gallaher'
	,'Emily.Gallaher@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Harjit'
	,'Pahuja'
	,'Hpahuja@elliman.com'
	,'Master Admin'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Brittany'
	,'Walden'
	,'Brittany.Walden@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Blake'
	,'Greiner'
	,'blake.greiner@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Alexa'
	,'Dandrea'
	,'alexa.dandrea@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Calvin'
	,'Landby'
	,'Calvin.Landby@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Karlee'
	,'Smoot'
	,'Karlee.Smoot@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Brooke'
	,'Stegeman'
	,'Brooke.Stegeman@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Enda'
	,'Cusack'
	,'Enda.Cusack@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Eric'
	,'Gonzalez'
	,'eric.gonzalez@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Keirsten'
	,'Kafka'
	,'Keirsten.Kafka@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Kaitlyn'
	,'Kelly'
	,'Kaitlyn.kelly@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Wendy'
	,'Varnit'
	,'Wendy.Varnit@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Henry'
	,'Faaland'
	,'henry.faaland@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Elle'
	,'Peterson'
	,'elle.peterson@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Nicholas'
	,'Crocco'
	,'NCrocco@elliman.com'
	,'Master Admin'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Melody'
	,'Newberry'
	,'Melody.Newberry@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Suzanne'
	,'Bijou'
	,'Suzanne.Bijou@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Meg'
	,'Kollar'
	,'Meg.Kollar@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Alex'
	,'Amerri'
	,'Alex.Amerri@elliman.com'
	,'DE Designer'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Lauren'
	,'Margolis'
	,'lauren.margolis@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Danielle'
	,'Ahmed'
	,'Danielle.Ahmed@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Dylan'
	,'Perez'
	,'Dylan.Perez@elliman.com'
	,'Marketing Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Douglas Elliman'
	,'Admin'
	,'NCROCCO@elliman.com'
	,'Master Admin'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Lauryn'
	,'Muraida'
	,'lauryn.muraida@elliman.com'
	,'Trainer'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Kelly'
	,'Alvarado'
	,'Kelly.Alvarado@elliman.com'
	,'Trainer'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Michael'
	,'Constatine'
	,'michael.constantine@elliman.com'
	,'Master Admin'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Allen'
	,'Vance'
	,'Allen.Vance@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Michael'
	,'Lawrence'
	,'michael.lawrence@elliman.com'
	,'Master Admin'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Jonathan'
	,'Butler'
	,'Jon.Butler@elliman.com'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP (
	AgentFirstName
	,AgentLastName
	,AgentEmail
	,AssociatedPermissionLevel
	)
VALUES (
	'Getiana '
	,'Bitici'
	,'Getiana.Bitici@elliman.com'
	,'Marketing Manager'
	)

CREATE TABLE #TEMP1 (
	Id INT Identity
	,PermissionName VARCHAR(100)
	,[Key] VARCHAR(100)
	,RoleName VARCHAR(100)
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Clear Cache'
	,'clear-cache'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Deal'
	,'view-deal'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Deal'
	,'add-edit-deal'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Deal'
	,'delete-deal'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Commission'
	,'edit-commission'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Documents'
	,'upload-documents'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Documents'
	,'view-download-documents'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Documents'
	,'delete-documents'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Reports'
	,'view-reports'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Reports All Agents'
	,'view-reports-all-agents-admin'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Reports All Agents'
	,'view-reports-all-agents'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Service Provider'
	,'add-edit-service-provider'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Service Provider'
	,'view-service-provider'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Service Provider'
	,'delete-service-provider'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Review'
	,'add-review'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Calendar'
	,'view-calendar'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Event'
	,'add-edit-event'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Calendar Public Events'
	,'view-calendar-public-events'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Workflows'
	,'view-workflows'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Workflow'
	,'add-edit-workflow'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Workflow'
	,'delete-workflow'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Alert'
	,'view-listing-alert'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Listing Alert'
	,'add-edit-listing-alert'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Archive Campaign'
	,'archive-campaign'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mass Email Details'
	,'view-mass-email-details'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Manage Predefined Tags'
	,'manage-predefined-tag'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Eblast Behalf Multiple Agents'
	,'send-eblast-behalf-multiple-agents'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Eblast Behalf Single Agent'
	,'send-eblast-behalf-single-agent'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Contact Group'
	,'add-edit-contact-group'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Remove Tags'
	,'remove-tags'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Customer'
	,'view-customer'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Vendor'
	,'view-vendor'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Contact'
	,'delete-contact'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View All Notes'
	,'view-all-notes'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Private Contact Groups'
	,'view-private-contact-groups'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Contact'
	,'view-contact'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Contact'
	,'add-edit-contact'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Download Contact'
	,'download-contact'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Contact'
	,'upload-contact'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Tags'
	,'add-edit-tags'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Create Groups Teams'
	,'create-groups-teams'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Convert To Lead'
	,'convert-to-lead'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Lead'
	,'view-lead'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Lead'
	,'add-edit-lead'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Lead'
	,'delete-lead'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Reassign Lead'
	,'reassign-lead'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Route Lead'
	,'route-lead'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View My Portfolio Users'
	,'view-myportfolio-users'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View All Leads'
	,'view-all-leads'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Download Lead'
	,'download-lead'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Property Domain'
	,'property-domain'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Print Listing'
	,'print-listing'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Report'
	,'view-listing-report'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Notes'
	,'view-listing-notes'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Impressions'
	,'view-listing-impressions'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Expenses'
	,'view-listing-expenses'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Property Website Credentials'
	,'view-property-website-credentials'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Showing Instructions'
	,'view-showing-instructions'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Showing Instructions'
	,'edit-showing-instructions'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Property Website'
	,'view-property-website'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Showings'
	,'view-showings'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Listing Notes'
	,'add-listing-notes'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Listing'
	,'view-company-listing'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Sold Listings'
	,'view-sold-listings'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Links'
	,'view-links'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Db Offline Listing'
	,'view-db-offline-listing'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Email Listing Template'
	,'delete-email-listing-template'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Property Website'
	,'property-website'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listings'
	,'view-listings'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Floor Duty'
	,'floor-duty'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Print Listing Template'
	,'delete-print-listing-template'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Market Pulse Data'
	,'view-marketpulse'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mylisting'
	,'view-mylisting'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View MLS Listing'
	,'view-mls-listing'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Expired Listing'
	,'view-expired-listing'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View pocket Listing'
	,'view-pocket-listing'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Pocket Listing'
	,'add-edit-pocket-listing'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Listing Enhancement'
	,'add-listing-enhancement'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Schedule Showings'
	,'schedule-showings'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Dashboard'
	,'view-dashboard'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Offline Listing'
	,'view-offline-listing'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Teams'
	,'view-teams'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Teams'
	,'add-edit-teams'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Team'
	,'delete-team'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Manage Users'
	,'manage-users'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Login As User'
	,'login-as-user'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Widgets'
	,'view-widgets'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Widgets'
	,'edit-widgets'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View RSVP Events'
	,'view-rsvp-events'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit RSVP Event'
	,'add-edit-rsvp-event'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Agent Branding'
	,'view-agent-branding'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Template'
	,'view-company-template'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Marketing'
	,'view-listing-marketing'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Branding'
	,'view-branding'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Template'
	,'view-template'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Templates'
	,'add-edit-templates'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Template'
	,'delete-template'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Xcelerate Library Template'
	,'view-xcelerate-library-template'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Xcelerate Library Template'
	,'edit-xcelerate-library-template'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Email'
	,'send-email'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Agent Listing Images'
	,'view-download-agent-listing-images'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Agent Headshot'
	,'view-download-agent-headshot'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Change Agent Headshot'
	,'add-change-agent-headshot'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Agent Marketing Images'
	,'view-agent-marketing-images'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Charts Images'
	,'view-charts-images'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Images'
	,'view-company-images'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Print Order'
	,'view-print-order'
	,'Master Admin'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Deal'
	,'view-deal'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Deal'
	,'add-edit-deal'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Deal'
	,'delete-deal'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Commission'
	,'edit-commission'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Documents'
	,'upload-documents'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Documents'
	,'view-download-documents'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Documents'
	,'delete-documents'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Reports'
	,'view-reports'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Reports All Agents'
	,'view-reports-all-agents'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Service Provider'
	,'add-edit-service-provider'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Service Provider'
	,'view-service-provider'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Service Provider'
	,'delete-service-provider'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Review'
	,'add-review'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Calendar'
	,'view-calendar'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Event'
	,'add-edit-event'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Workflows'
	,'view-workflows'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Workflow'
	,'add-edit-workflow'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Workflow'
	,'delete-workflow'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Alert'
	,'view-listing-alert'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Listing Alert'
	,'add-edit-listing-alert'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Archive Campaign'
	,'archive-campaign'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mass Email Details'
	,'view-mass-email-details'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Manage Predefined Tags'
	,'manage-predefined-tag'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Contact Group'
	,'add-edit-contact-group'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Remove Tags'
	,'remove-tags'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Customer'
	,'view-customer'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Vendor'
	,'view-vendor'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Contact'
	,'delete-contact'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Contact'
	,'view-contact'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Contact'
	,'add-edit-contact'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Download Contact'
	,'download-contact'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Contact'
	,'upload-contact'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Tags'
	,'add-edit-tags'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Create Groups Teams'
	,'create-groups-teams'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Convert To Lead'
	,'convert-to-lead'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Lead'
	,'view-lead'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Lead'
	,'add-edit-lead'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Lead'
	,'delete-lead'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Reassign Lead'
	,'reassign-lead'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Route Lead'
	,'route-lead'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View My Portfolio Users'
	,'view-myportfolio-users'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View All Leads'
	,'view-all-leads'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Print Listing'
	,'print-listing'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Notes'
	,'view-listing-notes'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Impressions'
	,'view-listing-impressions'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Expenses'
	,'view-listing-expenses'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Showing Instructions'
	,'view-showing-instructions'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Showings'
	,'view-showings'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Listing'
	,'view-company-listing'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Sold Listings'
	,'view-sold-listings'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Links'
	,'view-links'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Db Offline Listing'
	,'view-db-offline-listing'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listings'
	,'view-listings'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Floor Duty'
	,'floor-duty'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Market Pulse Data'
	,'view-marketpulse'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mylisting'
	,'view-mylisting'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View MLS Listing'
	,'view-mls-listing'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Expired Listing'
	,'view-expired-listing'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View pocket Listing'
	,'view-pocket-listing'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Pocket Listing'
	,'add-edit-pocket-listing'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Listing Enhancement'
	,'add-listing-enhancement'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Schedule Showings'
	,'schedule-showings'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Dashboard'
	,'view-dashboard'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Offline Listing'
	,'view-offline-listing'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Teams'
	,'view-teams'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Teams'
	,'add-edit-teams'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Team'
	,'delete-team'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Manage Users'
	,'manage-users'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Login As User'
	,'login-as-user'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Widgets'
	,'view-widgets'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View RSVP Events'
	,'view-rsvp-events'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit RSVP Event'
	,'add-edit-rsvp-event'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Template'
	,'view-company-template'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Marketing'
	,'view-listing-marketing'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Template'
	,'view-template'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Templates'
	,'add-edit-templates'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Template'
	,'delete-template'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Xcelerate Library Template'
	,'view-xcelerate-library-template'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Xcelerate Library Template'
	,'edit-xcelerate-library-template'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Email'
	,'send-email'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Agent Listing Images'
	,'view-download-agent-listing-images'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Agent Headshot'
	,'view-download-agent-headshot'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Change Agent Headshot'
	,'add-change-agent-headshot'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Agent Marketing Images'
	,'view-agent-marketing-images'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Charts Images'
	,'view-charts-images'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Images'
	,'view-company-images'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Print Order'
	,'view-print-order'
	,'Admin - General Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Deal'
	,'view-deal'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Deal'
	,'add-edit-deal'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Deal'
	,'delete-deal'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Commission'
	,'edit-commission'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Documents'
	,'upload-documents'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Documents'
	,'view-download-documents'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Documents'
	,'delete-documents'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Reports'
	,'view-reports'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Service Provider'
	,'add-edit-service-provider'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Service Provider'
	,'view-service-provider'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Service Provider'
	,'delete-service-provider'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Review'
	,'add-review'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Calendar'
	,'view-calendar'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Event'
	,'add-edit-event'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Workflows'
	,'view-workflows'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Workflow'
	,'add-edit-workflow'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Workflow'
	,'delete-workflow'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Alert'
	,'view-listing-alert'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Listing Alert'
	,'add-edit-listing-alert'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Archive Campaign'
	,'archive-campaign'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mass Email Details'
	,'view-mass-email-details'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Customer'
	,'view-customer'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Vendor'
	,'view-vendor'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Contact'
	,'delete-contact'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Contact'
	,'view-contact'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Contact'
	,'add-edit-contact'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Contact'
	,'upload-contact'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Create Groups Teams'
	,'create-groups-teams'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Reassign Lead'
	,'reassign-lead'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Route Lead'
	,'route-lead'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View All Leads'
	,'view-all-leads'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Report'
	,'view-listing-report'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Notes'
	,'view-listing-notes'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Property Website Credentials'
	,'view-property-website-credentials'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Property Website'
	,'view-property-website'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Showings'
	,'view-showings'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Listing'
	,'view-company-listing'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Sold Listings'
	,'view-sold-listings'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Links'
	,'view-links'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Db Offline Listing'
	,'view-db-offline-listing'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Property Website'
	,'property-website'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listings'
	,'view-listings'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Market Pulse Data'
	,'view-marketpulse'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mylisting'
	,'view-mylisting'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View MLS Listing'
	,'view-mls-listing'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Expired Listing'
	,'view-expired-listing'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View pocket Listing'
	,'view-pocket-listing'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Pocket Listing'
	,'add-edit-pocket-listing'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Listing Enhancement'
	,'add-listing-enhancement'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Schedule Showings'
	,'schedule-showings'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Dashboard'
	,'view-dashboard'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Offline Listing'
	,'view-offline-listing'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Teams'
	,'view-teams'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Teams'
	,'add-edit-teams'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Team'
	,'delete-team'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Manage Users'
	,'manage-users'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Login As User'
	,'login-as-user'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Widgets'
	,'view-widgets'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View RSVP Events'
	,'view-rsvp-events'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit RSVP Event'
	,'add-edit-rsvp-event'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Template'
	,'view-company-template'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Marketing'
	,'view-listing-marketing'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Branding'
	,'view-branding'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Template'
	,'view-template'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Templates'
	,'add-edit-templates'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Template'
	,'delete-template'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Xcelerate Library Template'
	,'view-xcelerate-library-template'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Xcelerate Library Template'
	,'edit-xcelerate-library-template'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Email'
	,'send-email'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Agent Marketing Images'
	,'view-agent-marketing-images'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Charts Images'
	,'view-charts-images'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Images'
	,'view-company-images'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Print Order'
	,'view-print-order'
	,'Assistant Administrator'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Deal'
	,'view-deal'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Deal'
	,'add-edit-deal'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Deal'
	,'delete-deal'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Commission'
	,'edit-commission'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Documents'
	,'upload-documents'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Documents'
	,'view-download-documents'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Documents'
	,'delete-documents'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Reports'
	,'view-reports'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Service Provider'
	,'view-service-provider'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Calendar'
	,'view-calendar'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Event'
	,'add-edit-event'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Workflows'
	,'view-workflows'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Workflow'
	,'add-edit-workflow'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Workflow'
	,'delete-workflow'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Alert'
	,'view-listing-alert'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Listing Alert'
	,'add-edit-listing-alert'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Archive Campaign'
	,'archive-campaign'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mass Email Details'
	,'view-mass-email-details'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Customer'
	,'view-customer'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Vendor'
	,'view-vendor'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Contact'
	,'delete-contact'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Contact'
	,'view-contact'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Contact'
	,'add-edit-contact'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Contact'
	,'upload-contact'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Tags'
	,'add-edit-tags'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Convert To Lead'
	,'convert-to-lead'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Lead'
	,'view-lead'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Lead'
	,'add-edit-lead'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Lead'
	,'delete-lead'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Reassign Lead'
	,'reassign-lead'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Route Lead'
	,'route-lead'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View My Portfolio Users'
	,'view-myportfolio-users'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View All Leads'
	,'view-all-leads'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Showings'
	,'view-showings'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Listing'
	,'view-company-listing'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Sold Listings'
	,'view-sold-listings'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Links'
	,'view-links'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Db Offline Listing'
	,'view-db-offline-listing'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listings'
	,'view-listings'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Floor Duty'
	,'floor-duty'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Market Pulse Data'
	,'view-marketpulse'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mylisting'
	,'view-mylisting'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View MLS Listing'
	,'view-mls-listing'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Expired Listing'
	,'view-expired-listing'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View pocket Listing'
	,'view-pocket-listing'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Dashboard'
	,'view-dashboard'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Teams'
	,'view-teams'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View RSVP Events'
	,'view-rsvp-events'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Template'
	,'view-template'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Xcelerate Library Template'
	,'view-xcelerate-library-template'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Email'
	,'send-email'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Charts Images'
	,'view-charts-images'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Print Order'
	,'view-print-order'
	,'Lead Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Deal'
	,'view-deal'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Deal'
	,'add-edit-deal'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Deal'
	,'delete-deal'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Commission'
	,'edit-commission'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Documents'
	,'upload-documents'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Documents'
	,'view-download-documents'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Documents'
	,'delete-documents'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Reports'
	,'view-reports'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Service Provider'
	,'view-service-provider'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Review'
	,'add-review'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Calendar'
	,'view-calendar'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Event'
	,'add-edit-event'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Calendar Public Events'
	,'view-calendar-public-events'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Workflows'
	,'view-workflows'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Workflow'
	,'add-edit-workflow'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Workflow'
	,'delete-workflow'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Alert'
	,'view-listing-alert'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Listing Alert'
	,'add-edit-listing-alert'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Archive Campaign'
	,'archive-campaign'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mass Email Details'
	,'view-mass-email-details'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Eblast Behalf Multiple Agents'
	,'send-eblast-behalf-multiple-agents'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Eblast Behalf Single Agent'
	,'send-eblast-behalf-single-agent'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Customer'
	,'view-customer'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Vendor'
	,'view-vendor'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Tags'
	,'add-edit-tags'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View All Leads'
	,'view-all-leads'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Report'
	,'view-listing-report'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Impressions'
	,'view-listing-impressions'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Expenses'
	,'view-listing-expenses'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Property Website Credentials'
	,'view-property-website-credentials'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Showing Instructions'
	,'view-showing-instructions'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Property Website'
	,'view-property-website'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Showings'
	,'view-showings'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Listing'
	,'view-company-listing'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Sold Listings'
	,'view-sold-listings'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Links'
	,'view-links'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Db Offline Listing'
	,'view-db-offline-listing'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Property Website'
	,'property-website'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listings'
	,'view-listings'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Market Pulse Data'
	,'view-marketpulse'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View MLS Listing'
	,'view-mls-listing'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Expired Listing'
	,'view-expired-listing'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View pocket Listing'
	,'view-pocket-listing'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Listing Enhancement'
	,'add-listing-enhancement'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Schedule Showings'
	,'schedule-showings'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Dashboard'
	,'view-dashboard'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Offline Listing'
	,'view-offline-listing'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View RSVP Events'
	,'view-rsvp-events'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Template'
	,'view-company-template'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Marketing'
	,'view-listing-marketing'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Branding'
	,'view-branding'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Template'
	,'view-template'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Templates'
	,'add-edit-templates'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Template'
	,'delete-template'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Xcelerate Library Template'
	,'view-xcelerate-library-template'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Xcelerate Library Template'
	,'edit-xcelerate-library-template'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Agent Listing Images'
	,'view-download-agent-listing-images'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Agent Headshot'
	,'view-download-agent-headshot'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Change Agent Headshot'
	,'add-change-agent-headshot'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Agent Marketing Images'
	,'view-agent-marketing-images'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Charts Images'
	,'view-charts-images'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Images'
	,'view-company-images'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Print Order'
	,'view-print-order'
	,'Marketing Manager'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Deal'
	,'view-deal'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Deal'
	,'add-edit-deal'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Documents'
	,'upload-documents'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Documents'
	,'view-download-documents'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Documents'
	,'delete-documents'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Reports'
	,'view-reports'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Service Provider'
	,'add-edit-service-provider'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Service Provider'
	,'view-service-provider'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Review'
	,'add-review'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Calendar'
	,'view-calendar'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Event'
	,'add-edit-event'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Workflows'
	,'view-workflows'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Workflow'
	,'add-edit-workflow'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Workflow'
	,'delete-workflow'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Alert'
	,'view-listing-alert'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Listing Alert'
	,'add-edit-listing-alert'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Archive Campaign'
	,'archive-campaign'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mass Email Details'
	,'view-mass-email-details'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Lead Record/Listings Association'
	,'add-lead-record-association'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Remove Tags'
	,'remove-tags'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Customer'
	,'view-customer'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Vendor'
	,'view-vendor'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Contact'
	,'delete-contact'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Private Contact Groups'
	,'view-private-contact-groups'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Contact'
	,'view-contact'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Download Contact'
	,'download-contact'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Contact'
	,'upload-contact'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Tags'
	,'add-edit-tags'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Lead'
	,'view-lead'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Lead'
	,'add-edit-lead'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View All Leads'
	,'view-all-leads'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Download Lead'
	,'download-lead'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Property Domain'
	,'property-domain'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Print Listing'
	,'print-listing'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Report'
	,'view-listing-report'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Notes'
	,'view-listing-notes'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Impressions'
	,'view-listing-impressions'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Expenses'
	,'view-listing-expenses'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Property Website Credentials'
	,'view-property-website-credentials'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Showing Instructions'
	,'view-showing-instructions'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Showing Instructions'
	,'edit-showing-instructions'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Property Website'
	,'view-property-website'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Showings'
	,'view-showings'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Listing Notes'
	,'add-listing-notes'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Listing'
	,'view-company-listing'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Sold Listings'
	,'view-sold-listings'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Links'
	,'view-links'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Db Offline Listing'
	,'view-db-offline-listing'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Property Website'
	,'property-website'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listings'
	,'view-listings'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Floor Duty'
	,'floor-duty'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Print Listing Template'
	,'delete-print-listing-template'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Market Pulse Data'
	,'view-marketpulse'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mylisting'
	,'view-mylisting'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View MLS Listing'
	,'view-mls-listing'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Expired Listing'
	,'view-expired-listing'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View pocket Listing'
	,'view-pocket-listing'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Pocket Listing'
	,'add-edit-pocket-listing'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Listing Enhancement'
	,'add-listing-enhancement'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Schedule Showings'
	,'schedule-showings'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Dashboard'
	,'view-dashboard'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Offline Listing'
	,'view-offline-listing'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View RSVP Events'
	,'view-rsvp-events'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Template'
	,'view-company-template'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Marketing'
	,'view-listing-marketing'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Branding'
	,'view-branding'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Template'
	,'view-template'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Templates'
	,'add-edit-templates'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Delete Template'
	,'delete-template'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Xcelerate Library Template'
	,'view-xcelerate-library-template'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Edit Xcelerate Library Template'
	,'edit-xcelerate-library-template'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Email'
	,'send-email'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Agent Listing Images'
	,'view-download-agent-listing-images'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Agent Marketing Images'
	,'view-agent-marketing-images'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Charts Images'
	,'view-charts-images'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Images'
	,'view-company-images'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Print Order'
	,'view-print-order'
	,'Default Agent'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Upload Documents'
	,'upload-documents'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Documents'
	,'view-download-documents'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Calendar'
	,'view-calendar'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Event'
	,'add-edit-event'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Archive Campaign'
	,'archive-campaign'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Mass Email Details'
	,'view-mass-email-details'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Eblast Behalf Multiple Agents'
	,'send-eblast-behalf-multiple-agents'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Eblast Behalf Single Agent'
	,'send-eblast-behalf-single-agent'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Customer'
	,'view-customer'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Vendor'
	,'view-vendor'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Contact'
	,'view-contact'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Download Contact'
	,'download-contact'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View All Leads'
	,'view-all-leads'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Report'
	,'view-listing-report'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Listing'
	,'view-company-listing'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Sold Listings'
	,'view-sold-listings'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Links'
	,'view-links'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Db Offline Listing'
	,'view-db-offline-listing'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Property Website'
	,'property-website'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listings'
	,'view-listings'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View MLS Listing'
	,'view-mls-listing'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Expired Listing'
	,'view-expired-listing'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View pocket Listing'
	,'view-pocket-listing'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Dashboard'
	,'view-dashboard'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Offline Listing'
	,'view-offline-listing'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View RSVP Events'
	,'view-rsvp-events'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Template'
	,'view-company-template'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Listing Marketing'
	,'view-listing-marketing'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Branding'
	,'view-branding'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Template'
	,'view-template'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Add Edit Templates'
	,'add-edit-templates'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Xcelerate Library Template'
	,'view-xcelerate-library-template'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'Send Email'
	,'send-email'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Agent Listing Images'
	,'view-download-agent-listing-images'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Download Agent Headshot'
	,'view-download-agent-headshot'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Agent Marketing Images'
	,'view-agent-marketing-images'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Charts Images'
	,'view-charts-images'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Company Images'
	,'view-company-images'
	,'DE Designer'
	)

INSERT INTO #TEMP1 (
	PermissionName
	,[Key]
	,RoleName
	)
VALUES (
	'View Print Order'
	,'view-print-order'
	,'DE Designer'
	)

CREATE TABLE #IdRole (
	Id INT Identity
	,IdRole INT
	,RoleName VARCHAR(100)
	)

INSERT INTO #IdRole (
	IdRole
	,RoleName
	)
SELECT @MasterAdminIdRole
	,'Master Admin'

UNION ALL

SELECT @AdminGeneralManagerIdRole
	,'Admin - General Manager'

UNION ALL

SELECT @AssistantAdminIdRole
	,'Assistant Administrator'

UNION ALL

SELECT @LeadManagerIdRole
	,'Lead Manager'

UNION ALL

SELECT @MarketingManagerIdRole
	,'Marketing Manager'

UNION ALL

SELECT @DefaultAgentIdRole
	,'Default Agent'

UNION ALL

SELECT @DesignerIdRole
	,'DE Designer'

CREATE TABLE #UserDetails (
	Id INT Identity
	,Agentfirstname VARCHAR(100)
	,AgentLastname VARCHAR(100)
	,AgentEmail VARCHAR(100)
	,UserRole VARCHAR(100)
	)

SET @MinId = 1
SET @MaxId = (
		SELECT MAX(Id)
		FROM #IdRole
		)

WHILE (@MinId <= @MaxId)
BEGIN
	SET @IdRole = (
			SELECT IdRole
			FROM #IdRole
			WHERE Id = @MinId
			)
	SET @RoleName = (
			SELECT RoleName
			FROM #IdRole
			WHERE Id = @MinId
			)

	IF NOT EXISTS (
			SELECT 1
			FROM RolePermissions
			WHERE IdRole IN (
					SELECT IdRole
					FROM #IdRole
					WHERE Id = @MinId
					)
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,Idpermission
		FROM [permissions] a
		INNER JOIN #TEMP1 b ON A.PermissionName = B.PermissionName
			AND A.[Key] = B.[Key]
		WHERE b.RoleName = @RoleName
	END
	ELSE
	BEGIN
		DELETE
		FROM RolePermissions
		WHERE IdRole = @IdRole

		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,Idpermission
		FROM [permissions] a
		INNER JOIN #TEMP1 b ON A.PermissionName = B.PermissionName
			AND A.[Key] = B.[Key]
		WHERE b.RoleName = @RoleName
	END

	INSERT INTO #UserDetails (
		Agentfirstname
		,AgentLastname
		,AgentEmail
		,UserRole
		)
	SELECT Agentfirstname
		,AgentLastname
		,AgentEmail
		,[AssociatedPermissionLevel]
	FROM #TEMP
	WHERE [AssociatedPermissionLevel] = @RoleName

	SET @MindId1 = 1
	SET @MaxId1 = (
			SELECT MAX(Id)
			FROM #UserDetails
			)

	WHILE (@MindId1 <= @MaxId1)
	BEGIN
		SET @Agentfirstname = (
				SELECT Agentfirstname
				FROM #UserDetails
				WHERE Id = @MindId1
				)
		SET @AgentLastName = (
				SELECT AgentLastname
				FROM #UserDetails
				WHERE Id = @MindId1
				)
		SET @AgentEmail = (
				SELECT AgentEmail
				FROM #UserDetails
				WHERE Id = @MindId1
				)

		IF (@RoleName <> 'Default Agent')
		BEGIN
			IF NOT EXISTS (
					SELECT *
					FROM AppUser
					WHERE IdAccountGroup = 526
						AND Email = @AgentEmail
					)
			BEGIN
				INSERT INTO Appuser (
					Email
					,FirstName
					,LastName
					,[Password]
					,IdAccountGroup
					,IdAccount
					,IdRecord
					,RecordType
					,DateCreated
					,AuthenticationToken
					,Active
					,LeadRoutingEnabled
					,IdNotificationPreference
					,DateUpdated
					)
				SELECT @AgentEmail
					,@Agentfirstname
					,@AgentLastName
					,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'de@123'), 2))
					,526
					,537
					,'537-admin'
					,3
					,GETDATE()
					,NEWID()
					,'Y'
					,'N'
					,1
					,GETDATE()

				SET @IdAppuser = SCOPE_IDENTITY()

				INSERT INTO AppUser_Contexts (
					IdAppuser
					,IdAccountGroup
					,IdAccount
					,IdAgent
					,Name
					,IsDefault
					)
				SELECT IdAppuser
					,IdAccountGroup
					,IdAccount
					,CASE 
						WHEN Recordtype = 3
							THEN NULL
						ELSE IdRecord
						END
					,@RoleName
					,1
				FROM AppUser
				WHERE IdAppUser = @IdAppuser

				INSERT INTO AppUser_Context_Roles (
					IdAppusercontext
					,IdRole
					)
				SELECT IdAppusercontext
					,@IdRole
				FROM AppUser_Contexts
				WHERE IdAppUser = @IdAppuser
			END
		END
		ELSE
		BEGIN
			IF NOT EXISTS (
					SELECT *
					FROM AppUser
					WHERE IdAccountGroup = 526
						AND Email = @AgentEmail
					)
			BEGIN
				INSERT INTO Auxiliary_Agent (
					AdminGroup
					,IdAccount
					,IdAccountGroup
					,IdWebsite
					,IdAgent
					,AgentNameFirst
					,AgentNameLast
					,AgentEmail
					,Active
					)
				SELECT 'Brokers'
					,537
					,526
					,526
					,(
						SELECT REPLACE(MAX(Idagent), RIGHT(MAX(Idagent), 2), '') + CAST((
									SELECT REPLACE(RIGHT(MAX(Idagent), 2), 0, '') + 1
									) AS VARCHAR)
						FROM Auxiliary_Agent
						WHERE IdWebsite = 526
						)
					,@Agentfirstname
					,@AgentLastName
					,@AgentEmail
					,'Y'

				SET @IdRecord = (
						SELECT MAX(Idagent)
						FROM Auxiliary_Agent
						WHERE IdWebsite = 526
						)

				EXEC usp_Cache_RefreshAgent

				INSERT INTO Appuser (
					Email
					,FirstName
					,LastName
					,[Password]
					,IdAccountGroup
					,IdAccount
					,IdRecord
					,RecordType
					,DateCreated
					,AuthenticationToken
					,Active
					,LeadRoutingEnabled
					,IdNotificationPreference
					,DateUpdated
					)
				SELECT @AgentEmail
					,@Agentfirstname
					,@AgentLastName
					,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'de@123'), 2))
					,526
					,537
					,@IdRecord
					,2
					,GETDATE()
					,NEWID()
					,'Y'
					,'Y'
					,3
					,GETDATE()

				SET @IdAppuser = SCOPE_IDENTITY()

				INSERT INTO AppUser_Contexts (
					IdAppuser
					,IdAccountGroup
					,IdAccount
					,IdAgent
					,Name
					,IsDefault
					)
				SELECT IdAppuser
					,IdAccountGroup
					,IdAccount
					,IdRecord
					,@RoleName
					,1
				FROM AppUser
				WHERE IdAppUser = @IdAppuser

				INSERT INTO AppUser_Context_Roles (
					IdAppusercontext
					,IdRole
					)
				SELECT IdAppusercontext
					,@IdRole
				FROM AppUser_Contexts
				WHERE IdAppUser = @IdAppuser
			END
		END

		SET @MindId1 = @MindId1 + 1
	END

	SET @MinId = @MinId + 1

	TRUNCATE TABLE #UserDetails
END