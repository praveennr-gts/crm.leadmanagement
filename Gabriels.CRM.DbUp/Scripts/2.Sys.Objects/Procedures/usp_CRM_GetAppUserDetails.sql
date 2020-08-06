SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAppUserDetails') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAppUserDetails
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAppUserDetails] @IdAppUser INT
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @TeamName VARCHAR(500)
		,@RoleFeatures VARCHAR(MAX) = NULL
		,@ReferenceAgentId  NVARCHAR(50) = NULL
		,@RegionalClientsForListings BIT = 0
		,@IdAccountGroup INT
		,@IdAccount INT
		,@ClientIdWebsite INT
		,@IdWebsite INT
		,@NonPrimaryClientCheck BIT = 0

	SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount  = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
	FROM Appuser
	WHERE IdAppuser = @IdAppUser

	SELECT @ClientIdWebsite = ClientIdWebsite
			,@IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
	AND IdAccount = @IdAccount

	IF NOT EXISTS(SELECT 1 FROM Configuration_WebsitePrimaryAccount WHERE IdWebsite = @IdWebsite)
	BEGIN
		SET @NonPrimaryClientCheck = 1
	END


	IF(select dbo.udf_CRM_GetConfigurationInfoKeyValue([configuration], 'enableRegionalClientsForListings')
		from Configuration_Feature WHERE IdAccountGroup = @IdAccountGroup AND (IdAccount = @IdAccount OR (IdAccount = 0 AND @NonPrimaryClientCheck = 1))) = 'true' 
	BEGIN
		SET @RegionalClientsForListings = 1
	END

	SELECT @RoleFeatures = RF.Features
	FROM AppUser_Contexts AC WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Role_Features RF WITH (NOLOCK) ON RF.IdRole = ACR.IdRole
	WHERE AC.IdAppUser = @IdAppUser AND Ac.IsDefault = 1

	SELECT @TeamName = CA.TeamName,
	@ReferenceAgentId = CA.IdAgentForeignKey
	FROM Cache_Agent CA WITH (NOLOCK)
	INNER JOIN AppUser A WITH (NOLOCK) ON CA.IdAgent = A.IdRecord
		AND CA.IdAccountGroup = A.IdAccountGroup
	WHERE A.IdAppUser = @IdAppUser;;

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
		FROM dbo.AppUser WITH (NOLOCK)
		WHERE IdAppUser = @IdAppUser
		)
	SELECT IdAppUser = a.IdAppUser
		,Email = a.Email
		,FirstName = a.FirstName
		,LastName = a.LastName
		,IdAccountGroup = UserIdentification.IdAccountGroup
		,IdAccount = UserIdentification.PrimaryAccount
		,IdRecord = a.IdRecord
		,RecordType = a.RecordType
		,FacebookUrl = a.FacebookUrl
		,TwitterUrl = a.TwitterUrl
		,LinkedInUrl = a.LinkedInUrl
		,GoogleSyncEnabled = ISNULL(ag.GoogleSyncEnabled, 0)
		,ExchangeSyncEnabled = ISNULL(ae.ExchangeSyncEnabled, 0)
		,FeatureConfiguration = ISNULL(b.Configuration, '')
		,UserFeatures = COALESCE(af.Features, @RoleFeatures, '')
		,TemplateHeaderLogo = COALESCE(CR.TemplateHeaderLogo, b.TemplateHeaderLogo, '')
		,TemplateHeaderLogoDark = REPLACE(COALESCE(CR.TemplateHeaderLogo, b.TemplateHeaderLogo, ''), '/bright/', '/dark/')
		,AuthenticationToken = a.AuthenticationToken
		,IdWebsite = c.ClientIdWebSite
		,WebsiteURL = c.WebsiteURL
		,LeadRoutingEnabled = a.LeadRoutingEnabled
		,UTCOffsetMinutes = b.UTCOffsetMinutes
		,DATEFORMAT = ISNULL(b.DATEFORMAT, 'MM/dd/yyyy')
		,TimeFormat = ISNULL(b.TimeFormat, 'HH:mm')
		,IdNotificationPreference = a.IdNotificationPreference
		,InstagramUrl = ISNULL(a.InstagramUrl, '')
		,ContactEmail = ISNULL(a.ContactEmail, '')
		,ContactMobile = ISNULL(a.ContactMobile, '')
		,ContactWebsite = ISNULL(a.ContactWebsite, '')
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
		,LowResolutionLimit = b.LowResolutionLimit
		,ProfileImageUrl = ap.ProfileImageUrl
		,AccountHierarchy = a.AccountHierarchy
		,WebsiteAccountHierarchy = CWAH.AccountHierarchy
		,ListingsQueryAccountFilterType = ISNULL(cws.ListingsQueryAccountFilterType, 1)
		,PrivateListingsQueryAccountFilterType = ISNULL(cws.PrivateListingsQueryAccountFilterType, 1)
		,AgentOfficeAccountWebsiteUrl = c.LocalSiteURL
		,TeamName = ISNULL(@TeamName, '')
		,AuthorizeLoginAs = a.AuthorizeLoginAs
		,ReferenceAgentId = @ReferenceAgentId
	FROM UserIdentification
	INNER JOIN dbo.AppUser a WITH (NOLOCK) ON UserIdentification.IdAppUser = a.IdAppUser
	LEFT JOIN dbo.AppUser_GoogleSync ag WITH (NOLOCK) ON a.IdAppUser = ag.IdAppUser
	LEFT JOIN dbo.AppUser_ExchangeSync ae WITH (NOLOCK) ON a.IdAppUser = ae.IdAppUser
	LEFT JOIN dbo.Configuration_Feature b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND (
			b.IdAccount = UserIdentification.PrimaryAccount
			OR b.IdAccount = 0
			)
	LEFT JOIN dbo.AppUser_Features af WITH (NOLOCK) ON a.IdAppUser = af.IdAppUser
	LEFT JOIN dbo.AppUser_ProfileInfo ap WITH (NOLOCK) ON a.IdAppUser = ap.IdAppUser
	INNER JOIN dbo.Cache_ParentAccounts c WITH (NOLOCK) ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	LEFT JOIN dbo.Configuration_Region_Feature CR WITH (NOLOCK) ON C.AccountHierarchy LIKE CR.AccountHierarchy + '%'
		AND ISNULL(CR.TemplateHeaderLogo, '') <> ''
	LEFT JOIN Cache_Websites_AccountHierarchy CWAH WITH (NOLOCK) ON c.ClientIdWebSite = CWAH.IdWebsite
	LEFT JOIN dbo.Configuration_WebsitePrimaryAccount cwp WITH (NOLOCK) ON cwp.IdWebsite = c.ClientIdWebSite
	LEFT JOIN dbo.Configuration_Website_Settings cws WITH (NOLOCK) ON cws.IdWebsite = c.ClientIdWebSite
	WHERE (
			(
				cwp.IdWebsite IS NOT NULL
				AND b.IdAccount <> 0
				)
			OR cwp.IdWebsite IS NULL
			)

	IF(@RegionalClientsForListings = 1)
	BEGIN
		
		SELECT CorpIdWebsite, RegionIdWebsite
		INTO #RegionIdWebsite
		FROM Configuration_CorpRegionWebsiteMapping
		WHERE CorpIdWebsite = @ClientIdWebsite

		IF EXISTS(SELECT 1 FROM #RegionIdWebsite)
		BEGIN
			
		 SELECT DISTINCT
         CAST(@IdWebsite AS VARCHAR)+','+STUFF((SELECT ',' + CAST(RegionIdWebsite AS VARCHAR(100)) [text()]
         FROM #RegionIdWebsite 
         WHERE CorpIdWebsite = t.CorpIdWebsite
         FOR XML PATH(''), TYPE)
        .value('.','NVARCHAR(MAX)'),1,1,'') RegionalIdClientsForListings
		 FROM #RegionIdWebsite t
		 
		END

	END

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUserDetails
	TO [crm]