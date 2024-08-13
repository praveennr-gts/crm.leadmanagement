SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_SaveAccountDetails] @IdWebsite INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@Name NVARCHAR(300)

	SET @IdAccountGroup = @IdWebsite
	SET @IdAccount = (
			SELECT IdAccount
			FROM vw_Admin_Accounts WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
			)
	SET @Name = (
			SELECT FirstName
			FROM vw_AppUser_AppUserContexts
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
			)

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
			,'{"enableSingleAccount" : true}'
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
			,@Name + '.crm.gabriels.net'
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
		--,FavlconURL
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
		--,SendSMSToLead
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
		,NULL
		,NULL
		,NULL
		,NULL
		--,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,NULL
		,0
		,NULL
		,NULL
		,NULL
		,NULL
		,0
		,1
		,1
		,1
		--,NULL
		,NULL
		,NULL
		,0
		,NULL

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

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Cache_Accounts_LocationInfo WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
			)
	BEGIN
		INSERT INTO [dbo].[Cache_Accounts_LocationInfo] (
			IdAccount
			,IdAccountGroup
			,AccountAddress1
			,AccountAddress2
			,AccountAddressCity
			,AccountAddressState
			,AccountAddressZip
			,AccountAddressCountry
			,AccountAddressNeighborhood
			,CreatedBy
			,CreatedDate
			,LastUpdatedBy
			,LastUpdated
			)
		SELECT IdAccount
			,IdAccountGroup
			,AccountAddress1
			,AccountAddress2
			,AccountAddressCity
			,AccountAddressState
			,AccountAddressZip
			,AccountAddressCountry
			,AccountAddressNeighborhood
			,CreatedBy
			,CreatedDate
			,LastUpdatedBy
			,LastUpdated
		FROM [dbo].[vw_Admin_Accounts_LocationInfo] WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
	END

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
			)
		SELECT a.IdAccountGroup
			,a.IdAccount
			,a.AccountName
			,a.IdParentAccount
			,a.IdAccount
			,a.IdAccount
			,b.IdWebsite
			,d.WebsiteName
			,NULLIF(a.AccountLogo, '')
		FROM vw_Admin_Accounts a WITH (NOLOCK)
		INNER JOIN vw_Admin_AccountWebsiteLink b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
			AND a.IdAccount = b.IdAccount
		INNER JOIN vw_Admin_Website d WITH (NOLOCK) ON b.IdWebsite = d.IdWebSite
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND EXISTS (
				SELECT 1
				FROM Cache_AccountGroup WITH (NOLOCK)
				WHERE IdAccountGroup = a.IdAccountGroup
				)
	END

	UPDATE a
	SET WebsiteURL = b.WebsiteUrl
	FROM Cache_ParentAccounts a WITH (ROWLOCK)
	INNER JOIN vw_CMS_WebsiteURLsPerId b WITH (NOLOCK) ON a.IdWebsite = b.IdWebsite
		AND b.IsDefault = 1
	WHERE a.IdWebsite = @IdWebsite

	UPDATE a
	SET PrimaryContactEmail = NULLIF(c.PrimaryContactEmail, '')
		,PrimaryContactPhone1 = ISNULL(c.PrimaryContactPhone1, '')
		,PrimaryContactPhone2 = NULLIF(c.PrimaryContactPhone2, '')
	FROM Cache_ParentAccounts a WITH (ROWLOCK)
	LEFT JOIN dbo.vw_Admin_Accounts_ContactInfo c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	WHERE a.IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_SaveAccountDetails
	TO [crm]