SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetAppUserDetails] --@IdAppUser=9280  
	@IdAppUser INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @TeamName VARCHAR(500)
		,@RoleFeatures VARCHAR(MAX) = NULL
		,@ReferenceAgentId NVARCHAR(50) = NULL
		,@RegionalClientsForListings BIT = 0
		,@IdAccountGroup INT
		,@IdAccount INT
		,@ClientIdWebsite INT
		,@IdWebsite INT
		,@NonPrimaryClientCheck BIT = 0
		,@IdAppUserContext INT = NULL
		,@TemplateHeaderLogo VARCHAR(500) = NULL
		,@Disclaimer NVARCHAR(MAX)
		,@AccountHierarchy VARCHAR(500)
		,@AgentEmail VARCHAR(100)
		,@IsDataLinkCompleted BIT
		,@DoNotResendVerificationEmail BIT
		,@DoNotShowPrimaryServiceAreaModel BIT
		,@FeatureConfiguration VARCHAR(MAX)
		,@UTCOffsetMinutes INT
		,@DATEFORMAT NVARCHAR(50)
		,@TimeFormat NVARCHAR(50)
		,@LowResolutionLimit INT
		,@PortNo INT
		,@StripeCustomerId VARCHAR(200) = NULL
		,@StripeDefaultPaymentMethodId VARCHAR(200) = NULL
		,@CurrentUserRole INT = NULL
		,@BWAdminRole INT = NULL
		,@BWMasterRole INT = NULL
		,@BWFreeRole INT = NULL
		,@BrokerIdWebsite INT = 0
		,@IsPasswordUpdated BIT = 0
		,@IsFirstTimeLogin BIT = 0
		,@IsBrokerWebsiteVisited BIT = 0

	SELECT @IdAppUserContext = IdAppUserContext
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppUser
		AND IsActive = 1
		
	SELECT @IsBrokerWebsiteVisited = ISNULL(IsBrokerWebsiteVisited,0)
	FROM BrokerWebsite_TrialPeriod
	WHERE IdAppUser = @IdAppUser

	SELECT @IsDataLinkCompleted = ISNULL(IsDataLinkCompleted, 0)
		,@DoNotResendVerificationEmail = ISNULL(DoNotResendVerificationEmail, 0)
		,@DoNotShowPrimaryServiceAreaModel = ISNULL(DoNotShowPrimaryServiceAreaModel, 0)
		,@StripeCustomerId = StripeCustomerId
		,@StripeDefaultPaymentMethodId = StripeDefaultPaymentMethodId
		,@IsPasswordUpdated = ISNULL(IsPasswordUpdated, 1) 
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	IF @IdAppUserContext IS NULL
		SELECT @IdAppUserContext = IdAppUserContext
		FROM AppUser_Contexts
		WHERE IdAppUser = @IdAppUser
			AND IsDefault = 1

	UPDATE AppUser_Contexts
	SET IsActive = 0
	WHERE IdAppUser = @IdAppUser

	UPDATE AppUser_Contexts
	SET IsActive = 1
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@AccountHierarchy = AccountHierarchy
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @ClientIdWebsite = ClientIdWebsite
		,@IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF NOT EXISTS(SELECT TOP 1 1 FROM Log_LoginRequest WHERE IdAppUser = @IdAppUser)
	SET @IsFirstTimeLogin = 1

	IF EXISTS (
			SELECT TOP 1 1
			FROM Roles
			WHERE IdWebsite = @IdWebsite
				AND RoleName IN (
					'BW Master'
					,'BW Admin'
					,'BW Free Subscription'
					)
			)
	BEGIN
		SET @BrokerIdWebsite = @IdWebsite
	END

	SELECT @BWMasterRole = IdRole
	FROM Roles
	WHERE IdWebsite = @BrokerIdWebsite
		AND RoleName = 'BW Master'

	SELECT @BWAdminRole = IdRole
	FROM Roles
	WHERE IdWebsite = @BrokerIdWebsite
		AND RoleName = 'BW Admin'

	SELECT @BWFreeRole = IdRole
	FROM Roles
	WHERE IdWebsite = @BrokerIdWebsite
		AND RoleName = 'BW Free Subscription'

	SELECT @CurrentUserRole = IdRole
	FROM AppUser_Context_Roles
	WHERE IdAppUserContext = @IdAppUserContext

	IF @CurrentUserRole = @BWAdminRole
	BEGIN
		SELECT @StripeCustomerId = A.StripeCustomerId
		FROM AppUser A WITH (NOLOCK)
		INNER JOIN AppUser_Contexts B WITH (NOLOCK) ON A.IdAppUser = b.IdAppUser
		INNER JOIN AppUser_Context_Roles C WITH (NOLOCK) ON B.IdAppUserContext = C.IdAppUserContext
		WHERE (
				C.IdRole = @BWMasterRole
				OR C.IdRole = @BWFreeRole
				)
			AND IdAccountGroup = @IdAccountGroup
	END

	IF EXISTS (
			SELECT TOP 1 1
			FROM [CRM_AffinityData].dbo.[CMS_CustomSiteVariables]
			WHERE name = 'ElasticSearchDxPort'
				AND IdWebsite = @ClientIdWebsite
			)
	BEGIN
		SET @PortNo = (
				SELECT TOP 1 Value
				FROM [CRM_AffinityData].dbo.[CMS_CustomSiteVariables]
				WHERE name = 'ElasticSearchDxPort'
					AND IdWebsite = @ClientIdWebsite
				)
	END
	ELSE
	BEGIN
		SET @PortNo = (
				SELECT TOP 1 Value
				FROM [CRM_AffinityData].dbo.[CMS_CustomSiteVariables]
				WHERE name = 'ElasticSearchDxPort'
					AND IdWebsite = @IdWebsite
				)
	END

	IF ISNULL(@PortNo, '') = ''
		SET @PortNo = 0

	IF NOT EXISTS (
			SELECT 1
			FROM Configuration_WebsitePrimaryAccount
			WHERE (
					IdWebsite = @IdWebsite
					OR IdWebsite = @ClientIdWebsite
					)
			)
	BEGIN
		SET @NonPrimaryClientCheck = 1
	END

	IF (
			SELECT dbo.udf_CRM_GetConfigurationInfoKeyValue([configuration], 'enableRegionalClientsForListings')
			FROM Configuration_Feature
			WHERE IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR (
						IdAccount = 0
						AND @NonPrimaryClientCheck = 1
						)
					)
			) = 'true'
	BEGIN
		SET @RegionalClientsForListings = 1
	END

	SELECT @RoleFeatures = RF.Features
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Role_Features RF WITH (NOLOCK) ON RF.IdRole = ACR.IdRole
	WHERE AC.IdAppUserContext = @IdAppUserContext

	SELECT @TemplateHeaderLogo = TemplateHeaderLogo
		,@Disclaimer = Disclaimer
	FROM Configuration_Region_Feature
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @TemplateHeaderLogo IS NULL
		SELECT @TemplateHeaderLogo = TemplateHeaderLogo
		FROM Configuration_Region_Feature
		WHERE @AccountHierarchy LIKE AccountHierarchy + '/%'

	SELECT @TemplateHeaderLogo = ISNULL(@TemplateHeaderLogo, TemplateHeaderLogo)
		,@FeatureConfiguration = ISNULL(Configuration, '')
		,@UTCOffsetMinutes = a.UTCOffsetMinutes
		,@DATEFORMAT = ISNULL(a.DATEFORMAT, 'MM/dd/yyyy')
		,@TimeFormat = ISNULL(a.TimeFormat, 'HH:mm')
		,@LowResolutionLimit = a.LowResolutionLimit
	FROM dbo.Configuration_Feature a WITH (NOLOCK)
	LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @ClientIdWebsite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND (
			a.IdAccount = @IdAccount
			OR (
				a.IdAccount = 0
				AND b.IdWebsite IS NULL
				)
			)

	SELECT @TeamName = CA.TeamName
		,@ReferenceAgentId = CA.IdAgentForeignKey
		,@AgentEmail = CA.AgentEmail
	FROM Cache_Agent CA WITH (NOLOCK)
	INNER JOIN AppUser_Contexts A WITH (NOLOCK) ON CA.IdAgent = A.IdAgent
		AND CA.IdAccountGroup = A.IdAccountGroup
	WHERE A.IdAppUserContext = @IdAppUserContext;;

	WITH UserIdentification (
		IdAppUser
		,IdAccountGroup
		,IdAccount
		,PrimaryAccount
		)
	AS (
		SELECT IdAppUser
			,IdAccountGroup
			,IdAccount
			,[dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount)
		FROM dbo.AppUser_Contexts WITH (NOLOCK)
		WHERE IdAppUserContext = @IdAppUserContext
		)
	SELECT IdAppUser = a.IdAppUser
		,Email = a.Email
		,FirstName = a.FirstName
		,LastName = a.LastName
		,IdAccountGroup = UserIdentification.IdAccountGroup
		,IdAccount = UserIdentification.PrimaryAccount
		,IdRecord = a.IdAgent
		,RecordType = a.RecordType
		,FacebookUrl = a.FacebookUrl
		,TwitterUrl = a.TwitterUrl
		,LinkedInUrl = a.LinkedInUrl
		,GoogleSyncEnabled = ISNULL(ag.GoogleSyncEnabled, 0)
		,ExchangeSyncEnabled = ISNULL(ae.ExchangeSyncEnabled, 0)
		,FeatureConfiguration = ISNULL(@FeatureConfiguration, '')
		,UserFeatures = COALESCE(af.Features, @RoleFeatures, '')
		,TemplateHeaderLogo = @TemplateHeaderLogo
		,TemplateHeaderLogoDark = REPLACE(@TemplateHeaderLogo, 'bright', 'dark')
		,AuthenticationToken = a.AuthenticationToken
		,IdWebsite = c.ClientIdWebSite
		,WebsiteURL = c.WebsiteURL
		,LeadRoutingEnabled = a.LeadRoutingEnabled
		,UTCOffsetMinutes = COALESCE(af.UTCOffsetMinutes, @UTCOffsetMinutes)
		,DATEFORMAT = @DATEFORMAT
		,TimeFormat = @TimeFormat
		,IdNotificationPreference = a.IdNotificationPreference
		,InstagramUrl = ISNULL(a.InstagramUrl, '')
		,PrimaryEmail = CASE 
			WHEN ISNULL(a.ContactEmail, '') <> ''
				THEN a.ContactEmail
			ELSE @AgentEmail
			END
		,PrimaryPhone = ISNULL(a.PrimaryPhone, '')
		,WebsiteName = ISNULL(a.ContactWebsite, '')
		,RealtorProfileUrl = ISNULL(a.RealtorProfileUrl, '')
		,SalesGoal = a.SalesGoal
		,RentalsGoal = a.RentalsGoal
		,SalesCommissionGoal = a.SalesCommissionGoal
		,RentalsCommissionGoal = a.RentalsCommissionGoal
		,FollowUpSMS = a.FollowUpSMS
		,FollowUpEmail = a.FollowUpEmail
		,FollowUpCalendar = a.FollowUpCalendar
		,ConfluenceHelpEnabled = a.ConfluenceHelpEnabled
		,IncludeMyListingInDailyQuickLook = ISNULL(a.IncludeMyListingInDailyQuickLook, 1)
		,ExchangeServerSyncEnabled = ISNULL(ae.ExchangeServerSyncEnabled, 0)
		,ExchangeServerEmail = ae.ExchangeServerEmail
		,ExchangeServerLogin = ae.ExchangeServerLogin
		,ExchangeServer = ae.ExchangeServer
		,ExchangeServerPassword = ae.ExchangeServerPassword
		,LowResolutionLimit = @LowResolutionLimit
		,ProfileImageUrl = ap.ProfileImageUrl
		,AccountHierarchy = a.AccountHierarchy
		,WebsiteAccountHierarchy = CWAH.AccountHierarchy
		,ListingsQueryAccountFilterType = ISNULL(cws.ListingsQueryAccountFilterType, 1)
		,PrivateListingsQueryAccountFilterType = ISNULL(cws.PrivateListingsQueryAccountFilterType, 1)
		,AgentOfficeAccountWebsiteUrl = c.LocalSiteURL
		,TeamName = ISNULL(@TeamName, '')
		,AuthorizeLoginAs = a.AuthorizeLoginAs
		,ReferenceAgentId = @ReferenceAgentId
		,ProfileRoundelImageUrl = ISNULL(ap.ProfileRoundelImageUrl, ap.ProfileImageUrl)
		,ExchangeAutoSyncEnabled = ae.ExchangeAutoSyncEnabled
		,DATEPART(YYYY, GETDATE()) AS [Year]
		,paw.Id AS PAWIdAgent
		,AgentTitle = ISNULL(a.AgentTitle, '')
		,AgentLogo = ISNULL(a.AgentLogo, '')
		,Bio = ISNULL(a.Bio, '')
		,SecondaryEmail = ISNULL(a.SecondaryEmail, '')
		,YoutubeUrl = ISNULL(a.YoutubeUrl, '')
		,VimeoUrl = ISNULL(a.VimeoUrl, '')
		,PinterestUrl = ISNULL(a.PinterestUrl, '')
		,Address1 = ISNULL(aua.Address1, '')
		,Address2 = ISNULL(aua.Address2, '')
		,Country = ISNULL(aua.Country, '')
		,[State] = ISNULL(aua.[State], '')
		,City = ISNULL(aua.City, '')
		,Neighborhood = ISNULL(aua.Neighborhood, '')
		,Zip = ISNULL(aua.Zip, '')
		,IsEmailSESVerfied = a.IsEmailSESVerfied
		,IsAffinityAgent = CASE 
			WHEN ISNULL(aa.IdAgent, '') = ''
				THEN 1
			ELSE 0
			END
		,IsDataLinkCompleted = @IsDataLinkCompleted
		,DoNotResendVerificationEmail = @DoNotResendVerificationEmail
		,DoNotShowPrimaryServiceAreaModel = @DoNotShowPrimaryServiceAreaModel
		,SecondaryPhone = a.SecondaryPhone
		,PrimaryPhoneType = a.PrimaryPhoneType
		,SecondaryPhoneType = a.SecondaryPhoneType
		,PortNumber = @PortNo
		,StripeCustomerId = @StripeCustomerId
		,StripeDefaultPaymentMethodId = @StripeDefaultPaymentMethodId
		,IsPasswordUpdated = @IsPasswordUpdated
		,IsFirstTimeLogin = @IsFirstTimeLogin
		,IsBrokerWebsiteVisited = @IsBrokerWebsiteVisited
	FROM UserIdentification
	INNER JOIN dbo.vw_AppUser_AppUserContexts a WITH (NOLOCK) ON UserIdentification.IdAppUser = a.IdAppUser
		AND ActiveContext = 1
	LEFT JOIN dbo.AppUser_GoogleSync ag WITH (NOLOCK) ON a.IdAppUser = ag.IdAppUser
	LEFT JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON a.IdAppUser = ae.IdAppUser
	LEFT JOIN dbo.AppUser_Features af WITH (NOLOCK) ON a.IdAppUser = af.IdAppUser
	LEFT JOIN dbo.AppUser_ProfileInfo ap WITH (NOLOCK) ON a.IdAppUser = ap.IdAppUser
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	LEFT JOIN Cache_Websites_AccountHierarchy CWAH WITH (NOLOCK) ON c.ClientIdWebSite = CWAH.IdWebsite
	LEFT JOIN dbo.Configuration_Website_Settings cws WITH (NOLOCK) ON cws.IdWebsite = c.ClientIdWebSite
	LEFT JOIN [CRM_AffinityData].dbo.CMS_PremiumAgentWebsites paw ON a.IdAgent = paw.IdDataAgent
	LEFT JOIN dbo.AppUser_Addresses aua WITH (NOLOCK) ON a.IdAppuser = aua.IdAppuser
	LEFT JOIN dbo.Auxiliary_Agent aa WITH (NOLOCK) ON aa.IdAgent = a.IdAgent

	SELECT @IdWebsite AS Value
	WHERE (
			(@RegionalClientsForListings = 1)
			AND (
				NOT EXISTS (
					SELECT 1
					FROM Configuration_CorpRegionWebsiteMapping
					WHERE RegionIdWebsite = @IdWebsite
					)
				)
			)
	
	UNION ALL
	
	SELECT RegionIdWebsite AS Value
	FROM Configuration_CorpRegionWebsiteMapping
	WHERE CorpIdWebsite = @IdWebsite
		AND @RegionalClientsForListings = 1

	SELECT IdAppUser
		,[IdAppUserProfileVideo]
		,[IdLanguage]
		,[Title]
		,[PreviewImage]
		,[VideoUrl]
	FROM AppUser_ProfileVideo
	WHERE IdAppuser = @IdAppUser

	SELECT IdAppUser
		,[Name]
		,DateCreated
		,[Comment]
		,[Id]
	FROM AppUser_Testimonials
	WHERE IdAppuser = @IdAppUser

	SELECT IdAppuser
		,Title
		,[Image]
		,[Description]
		,[Source]
		,[Url]
		,[DateCreated]
		,[Id]
	FROM AppUser_Press
	WHERE IdAppuser = @IdAppUser

	SELECT IdAppuser
		,[Priority]
		,[IdRegion]
		,[IdRegionsFull]
		,[Location]
	FROM AppUser_ServiceAreas
	WHERE IdAppuser = @IdAppUser
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUserDetails
	TO [crm]