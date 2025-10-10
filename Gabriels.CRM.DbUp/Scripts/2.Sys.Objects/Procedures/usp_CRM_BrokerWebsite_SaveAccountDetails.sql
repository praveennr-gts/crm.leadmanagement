SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_SaveAccountDetails] @IdWebsite INT
	,@Name VARCHAR(200)
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT

	INSERT INTO BW_SaveAccounts (IdWebsite)
	SELECT @IdWebsite

	SET @IdAccountGroup = @IdWebsite
	SET @IdAccount = 1

	--(
	--		SELECT IdAccount
	--		FROM vw_Admin_Accounts WITH (NOLOCK)
	--		WHERE IdAccountGroup = @IdAccountGroup
	--		AND IdAccount = 1
	--		)
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Feature WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
			)
	BEGIN
		INSERT INTO Configuration_Feature (
			IdAccountGroup
			,IdAccount
			,[Configuration]
			,TemplateHeaderLogo
			,BrokerPhoto
			,IdNotificationPreference
			,NotificationEmail
			,PredefinedTags
			,IdSpamFilterType
			,UTCOffSetMinutes
			,[DateFormat]
			,TimeFormat
			,LowResolutionLimit
			)
		SELECT @IdAccountGroup
			,@IdAccount
			,
			'{"enableAgentWebsiteManagement": true,"enablePropertyWebsiteDomain": true,"enableTopBannerSearch": false,"enableListingAlertsEnhancement": true,"enableDisplayDefaultWorkflows": false,"hasViewInBrowserResourceOverride": false,"spamEmailsLimit": 500,"enablePocketListing": true,"enablePropertyWebsiteAddEdit": true,"enableBrokerWebsite": true,"enableNewWebsiteInquiries": true,"enablePropertyWebsitePayment": true,"enableNewLeadSummary": true,"enableFileSharing": true,"enableVelocityHorizontalNavigation": true,"enableScheduleEmailByTimeZone": true,"enableSesVerification": true,"enableAgentSyncOnAffinity": true,"enableIsBrokerListingsCheck": false,"enableFilterUsersByOffice": true,"enableFilterUsersByCompany": true,"enableSignUp": true,"enableEmailSendingCountLimit": true,"enableCompanyRelatedTags": false,"enablePropertyWebsiteThemeGallery": true,"enableUseRoundelImage": true,"enableDashboardWidgetsBasedOnConfig": true,"enableUnSavedWork": true,"enableEmailSocialShare": true,"enableNewDesign": true,"enableLeadFunctionality": false,"dataTablePagingType": "simple__arrows","enableNativeSMSMessage": true,"enableTwilioSMSMessage": true,"enablePropertyMarketingMultipleListings": true,"enablePropertyMarketingImageUpload": true,"enableShowings": false,"enablePropertyWebsite": true,"enableDripMarketing": true,"enableHorizontalNavigation": true}'
			,NULL
			,NULL
			,3
			,''
			,NULL
			,0
			,NULL
			,'MM/dd/yyyy'
			,'HH:mm'
			,NULL
	END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_AccountGroupCRMUrlAssociation WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
			)
	BEGIN
		INSERT INTO Configuration_AccountGroupCRMUrlAssociation (
			IdAccountGroup
			,WebsiteUrl
			,IdAccount
			)
		SELECT @IdAccountGroup
			,LOWER(REPLACE(LTRIM(RTRIM(@Name)), ' ', '')) + '.velocity.site'
			,@IdAccount
	END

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
		,UserDefaultRole
		,PropertyWebsiteServiceURL
		,UserSignupNotification
		,PropertyWebsiteComingSoonServiceURL
		,RemovePortFolioUsers
		,ListingMarketingAutomation
		,AgentHelpIconInfo
		,LeadNotificationForNonRegisteredAgents
		,ListingsQueryAccountFilterType
		,PrivateListingsQueryAccountFilterType
		,IsActive
		,SendSMSToLead
		,BrandingHeight
		,EnableGoogleEmailSync
		,PortNo
		,HotjarID
		)
	SELECT @IdWebsite
		,@Name
		,@IdAccountGroup
		,@IdAccount
		,@Name
		,'gts'
		,'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/gabriels_logowhite.png'
		,'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/Homes.NYC/login-background.png'
		,NULL
		,'https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/Velocity/favicon.png'
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,'http://172.22.11.162:13001/GeneratePropertyWebsite'
		,1
		,NULL
		,NULL
		,NULL
		,NULL
		,0
		,1
		,1
		,1
		,NULL
		,40
		,NULL
		,0
		,NULL

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_PropertyWebsite_Subdomains
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		INSERT INTO Configuration_PropertyWebsite_Subdomains (
			IdWebsite
			,DomainName
			)
		SELECT @IdWebsite
			,'.properties.cityhomes.com'
	END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Website_Domains
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		INSERT INTO Configuration_Website_Domains (
			IdWebsite
			,WebsiteUrl
			)
		SELECT @IdWebsite
			,LOWER(REPLACE(LTRIM(RTRIM(@Name)), ' ', '')) + '.velocity.site'
	END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Cache_AccountGroup WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
			)
	BEGIN
		INSERT INTO dbo.Cache_AccountGroup (
			AdminGroupID
			,IdAccountGroup
			,[Description]
			)
		SELECT AdminGroupID
			,IdAccountGroup
			,[Description]
		FROM dbo.vw_Admin_AccountGroup WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
	END

	--IF NOT EXISTS (
	--		SELECT TOP 1 1
	--		FROM Cache_Accounts_LocationInfo WITH (NOLOCK)
	--		WHERE IdAccountGroup = @IdAccountGroup
	--		)
	--BEGIN
	--	INSERT INTO [dbo].[Cache_Accounts_LocationInfo] (
	--		IdAccount
	--		,IdAccountGroup
	--		,AccountAddress1
	--		,AccountAddress2
	--		,AccountAddressCity
	--		,AccountAddressState
	--		,AccountAddressZip
	--		,AccountAddressCountry
	--		,AccountAddressNeighborhood
	--		,CreatedBy
	--		,CreatedDate
	--		,LastUpdatedBy
	--		,LastUpdated
	--		)
	--	SELECT IdAccount
	--		,IdAccountGroup
	--		,AccountAddress1
	--		,AccountAddress2
	--		,AccountAddressCity
	--		,AccountAddressState
	--		,AccountAddressZip
	--		,AccountAddressCountry
	--		,AccountAddressNeighborhood
	--		,CreatedBy
	--		,CreatedDate
	--		,LastUpdatedBy
	--		,LastUpdated
	--	FROM [dbo].[vw_Admin_Accounts_LocationInfo] WITH (NOLOCK)
	--	WHERE IdAccountGroup = @IdAccountGroup
	--END
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Cache_ParentAccounts WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		INSERT INTO Cache_ParentAccounts (
			IdAccountGroup
			,IdAccount
			,AccountName
			,IdParentAccount
			,IdParentAccountTop
			,IdAccountPrimary
			,IdWebsite
			,WebsiteName
			,AccountLogo
			,ClientIdWebSite
			)
		SELECT @IdAccountGroup
			,@IdAccount
			,@Name
			,@IdAccountGroup
			,@IdAccount
			,@IdAccount
			,@IdWebsite
			,@Name
			,''
			,@IdWebsite
			--FROM vw_Admin_Accounts a WITH (NOLOCK)
			--INNER JOIN vw_Admin_AccountWebsiteLink b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
			--	AND a.IdAccount = b.IdAccount
			--INNER JOIN vw_Admin_Website d WITH (NOLOCK) ON b.IdWebsite = d.IdWebSite
			--WHERE a.IdAccountGroup = @IdAccountGroup
			--	AND EXISTS (
			--		SELECT 1
			--		FROM Cache_AccountGroup WITH (NOLOCK)
			--		WHERE IdAccountGroup = a.IdAccountGroup
			--		)
	END

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Enterlistings_SyncActivateClient
			WHERE Idwebsite = @IdWebsite
			)
	BEGIN
		INSERT INTO Configuration_Enterlistings_SyncActivateClient (Idwebsite)
		SELECT @IdWebsite
	END

	--UPDATE a
	--SET WebsiteURL = b.WebsiteUrl
	--FROM Cache_ParentAccounts a WITH (ROWLOCK)
	--INNER JOIN vw_CMS_WebsiteURLsPerId b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
	--	AND b.IsDefault = 1
	--WHERE a.IdWebsite = @IdWebsite
	--UPDATE a
	--SET PrimaryContactEmail = NULLIF(c.PrimaryContactEmail, '')
	--	,PrimaryContactPhone1 = ISNULL(c.PrimaryContactPhone1, '')
	--	,PrimaryContactPhone2 = NULLIF(c.PrimaryContactPhone2, '')
	--FROM Cache_ParentAccounts a WITH (ROWLOCK)
	--LEFT JOIN dbo.vw_Admin_Accounts_ContactInfo c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
	--	AND a.IdAccount = c.IdAccount
	--WHERE a.IdWebsite = @IdWebsite
	INSERT INTO CustomWidget_Configuration (
		IdCustomWidgetTemplate
		,IdAccount
		,IdAccountGroup
		,[Name]
		,DefaultConfiguration
		,WidgetConfiguration
		)
	SELECT 4000
		,@IdAccount
		,@IdAccountGroup
		,@Name + ' Widget'
		,'{"sections":[{"type":"banner","section":"Full Banner","position":"left","links":[{"imageUrl":"","url":""}]}]}'
		,'{ "sections": [ { "type": "banner", "section": "Full Banner", "position": "left", "links": [  { "imageUrl": "https://s3.amazonaws.com/gabriels-velocity.xcelerate-us/assets/Velocity/dashboard-banner.png", "url": "" }] } ] }'

	INSERT INTO [Configuration_ElasticSearch] (
		[IdWebsite]
		,[Uri_Contacts]
		,[Uri_Listings]
		,[Uri_Agents]
		,[Uri_OfflineListings]
		,[Alias_Contacts]
		,[Alias_Listings]
		,[Alias_Agents]
		,[Alias_OfflineListings]
		)
	SELECT @IdWebsite
		,'http://aws-smes-affinity-prod.gabriels.net'
		,'http://aws-smes-affinity-prod.gabriels.net'
		,'http://aws-smes-affinity-prod.gabriels.net'
		,'http://aws-smes-affinity-prod.gabriels.net'
		,'production-crm-contacts-20200424'
		,'bws-listings-*'
		,'agents-global-mls-v1'
		,'offline-listings'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_SaveAccountDetails
	TO [crm]