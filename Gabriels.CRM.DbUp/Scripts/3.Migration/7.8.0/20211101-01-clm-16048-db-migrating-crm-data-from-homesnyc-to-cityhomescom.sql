IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_AccountGroupCRMUrlAssociation
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Configuration_AccountGroupCRMUrlAssociation
	SET IdAccountGroup = 680
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_AgentNewListings
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Configuration_AgentNewListings
	SET IdAccountGroup = 680
		,IdWebsite = 680
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_CustomSMTP
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Configuration_CustomSMTP
	SET IdAccountGroup = 680
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Feature
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Configuration_Feature
	SET IdAccountGroup = 680
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM CustomWidget_Configuration
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE CustomWidget_Configuration
	SET IdAccountGroup = 680
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_AgentData
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_AgentData
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ContactManagerColumns
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_ContactManagerColumns
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ContactStatus
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_ContactStatus
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DashboardWidgets
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_DashboardWidgets
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ElasticSearch
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_ElasticSearch
	SET IdWebsite = 680
		,Alias_Listings='listings-website-680-*'
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_EmailSendingCountLimit
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_EmailSendingCountLimit
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_FollowUpLead
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_FollowUpLead
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_GoogleSync
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_GoogleSync
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_LeadActivity
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_LeadActivity
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_LeadMapping
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_LeadMapping
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_ModelValidators
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_ModelValidators
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationEmail_CarbonCopy_Recipients
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_NotificationEmail_CarbonCopy_Recipients
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_NotificationTemplateButtons
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_NotificationTemplateButtons
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Office365Sync
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_Office365Sync
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_PropertyWebsites_Themes
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_PropertyWebsites_Themes
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_TemplateFooter
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_TemplateFooter
	SET IdWebsite = 680
		,AccountHierarchy = '680/680/1'
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_ContactTypes
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_Website_ContactTypes
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_LeadTypes
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_Website_LeadTypes
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM ContactCompanies
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE ContactCompanies
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Roles
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Auxiliary_Agent
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Auxiliary_Agent
	SET IdAccountGroup = 680
		,IdWebsite = 680
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM EventTemplateAssociation
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE EventTemplateAssociation
	SET IdAccountGroup = 680
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM DripMarketingWorkflow
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE DripMarketingWorkflow
	SET IdAccountGroup = 680
		,AccountHierarchy = '680/680/1'
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Report_Configuration
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Report_Configuration
	SET IdAccountGroup = 680
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM TemplateTheme
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE TemplateTheme
	SET IdAccountGroup = 680
		,AccountHierarchy = '680/680/1'
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM CalendarRecurringEvent
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE CalendarRecurringEvent
	SET IdAccountGroup = 680
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Cache_VirtualAccount
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Cache_VirtualAccount
	SET IdAccountGroup = 680
		,BrokerName='City Homes'
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Queue_SMS
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Queue_SMS
	SET IdAccountGroup = 680
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Cache_Websites_AccountHierarchy
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Cache_Websites_AccountHierarchy
	SET IdWebsite = 680
		,AccountHierarchy='680/680/1'
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_UnsubscribedEmails
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_UnsubscribedEmails
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM AppUser_Contexts
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE AppUser_Contexts
	SET IdAccountGroup = 680
		,AccountHierarchy=REPLACE(AccountHierarchy,'618','680')
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Campaign
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Campaign
	SET IdAccountGroup = 680
		,AccountHierarchy=REPLACE(AccountHierarchy,'618','680')
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Tags
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Configuration_Tags
	SET IdAccountGroup = 680
		,AccountHierarchy=REPLACE(AccountHierarchy,'618','680')
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Contact
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Contact
	SET IdAccountGroup = 680
		,AccountHierarchy=REPLACE(AccountHierarchy,'618','680')
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Deal
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE Deal
	SET IdAccountGroup = 680
		,AccountHierarchy=REPLACE(AccountHierarchy,'618','680')
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM EmailTemplate
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE EmailTemplate
	SET IdAccountGroup = 680
		,AccountHierarchy=REPLACE(AccountHierarchy,'618','680')
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM File_Public
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE File_Public
	SET IdAccountGroup = 680
		,AccountHierarchy=REPLACE(AccountHierarchy,'618','680')
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM SpamEmails
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE SpamEmails
	SET IdAccountGroup = 680
		,AccountHierarchy=REPLACE(AccountHierarchy,'618','680')
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_UnsubscribedEmails
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_UnsubscribedEmails
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM RegistrationCities
		WHERE IdAccountGroup = 618
		)
BEGIN
	UPDATE RegistrationCities
	SET IdAccountGroup = 680
	WHERE IdAccountGroup = 618
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_Settings
		WHERE IdAccountGroup = 680
		)
BEGIN
	INSERT INTO Configuration_Website_Settings (
		IdWebsite
		,Name
		,IdAccountGroup
		,IdAccount
		,Title
		,ThemeName
		,LogoUrl
		,LoginBackgroundImageUrl
		,LoginPageLayout
		,FavIconURL
		,InstagramUrl
		,FacebookUrl
		,TwitterUrl
		,LinkedInUrl
		,DefaultNotificationPreference
		,PropertyWebsiteServiceURL
		,UserDefaultRole
		,UserSignupNotification
		,PropertyWebsiteComingSoonServiceURL
		,RemovePortFolioUsers
		,ListingMarketingAutomation
		,AccountHierarchy
		,AgentHelpIconInfo
		,ListingsQueryAccountFilterType
		,LeadNotificationForNonRegisteredAgents
		,PrivateListingsQueryAccountFilterType
		,IsActive
		,BrandingHeight
		,StripeURL
		,EnableGoogleEmailSync
		)
	SELECT 680
		,'City Homes'
		,680
		,IdAccount
		,Title
		,ThemeName
		,LogoUrl
		,LoginBackgroundImageUrl
		,LoginPageLayout
		,FavIconURL
		,InstagramUrl
		,FacebookUrl
		,TwitterUrl
		,LinkedInUrl
		,DefaultNotificationPreference
		,PropertyWebsiteServiceURL
		,UserDefaultRole
		,UserSignupNotification
		,PropertyWebsiteComingSoonServiceURL
		,RemovePortFolioUsers
		,ListingMarketingAutomation
		,AccountHierarchy
		,AgentHelpIconInfo
		,ListingsQueryAccountFilterType
		,LeadNotificationForNonRegisteredAgents
		,PrivateListingsQueryAccountFilterType
		,IsActive
		,BrandingHeight
		,StripeURL
		,EnableGoogleEmailSync
	FROM Configuration_Website_Settings
	WHERE IdAccountGroup = 618
END
GO

IF EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_Domains
		WHERE IdWebsite = 618
		)
BEGIN
	UPDATE Configuration_Website_Domains
	SET IdWebsite = 680
	WHERE IdWebsite = 618
END
GO











