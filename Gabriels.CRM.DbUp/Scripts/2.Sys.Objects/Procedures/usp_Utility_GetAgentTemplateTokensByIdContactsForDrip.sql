SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetAgentTemplateTokensByIdContactsForDrip] @IdDripEmail INT
	,@IdContacts IntTVP READONLY
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @AccountName VARCHAR(500)
		,@AccountLogo VARCHAR(2000)
		,@AccountPrimaryContactEmail VARCHAR(500)
		,@AccountPrimaryContactPhone VARCHAR(100)
		,@IdWebsite INT
		,@WebsiteUrl VARCHAR(500)
		,@OfficeName VARCHAR(500)
		,@IdAccountGroup INT
		,@IdAccount INT
		,@PrimaryIdAccount INT
		,@IdAgent VARCHAR(30)
		,@RecordType INT
		,@IncludeChildrenContactsOnly CHAR(1) = 'Y'
		,@AppuserName VARCHAR(500)
		,@AppuserContactEmail VARCHAR(200)
		,@TemplateHeaderLogo VARCHAR(500)
		,@AgentAddressHTML VARCHAR(MAX) = ''
		,@AgentIdAccount INT
		,@AgentPhoto VARCHAR(500)
		,@AgentOfficeAccountWebsiteUrlDomain NVARCHAR(500)
		,@ClientIdWebsite INT
		,@AccountHierarchy NVARCHAR(200)
		,@ProfileRoundelImageUrl VARCHAR(MAX)
		,@Disclaimer NVARCHAR(MAX)
		,@Address1 NVARCHAR(200)
		,@Address2 NVARCHAR(200)
		,@Country NVARCHAR(200)
		,@State NVARCHAR(200)
		,@City NVARCHAR(200)
		,@Zip NVARCHAR(200)
		,@IdAppUser INT
		,@ActivityComments VARCHAR(MAX)
		,@BrokerPhoto VARCHAR(500)

	SELECT @IdAccountGroup = b.IdAccountGroup
		,@IdAccount = ISNULL(dbo.udf_CRM_GetPrimaryAccount(ac.IdAccountGroup, ac.IdAccount), dbo.udf_CRM_GetPrimaryAccount(b.IdAccountGroup, b.IdAccount))
		,@PrimaryIdAccount = ISNULL(dbo.udf_CRM_GetPrimaryAccount(ac.IdAccountGroup, ac.IdAccount), dbo.udf_CRM_GetPrimaryAccount(b.IdAccountGroup, b.IdAccount))
		,@IdAgent = ISNULL(ac.IdAgent, b.IdAgent)
		,@RecordType = ISNULL(ac.RecordType, b.RecordType)
		,@IncludeChildrenContactsOnly = IncludeChildrenContactsOnly
		,@AppuserName = ISNULL(FirstName, '') + ' ' + ISNULL(LastName, '')
		,@AppuserContactEmail = ISNULL(ContactEmail, '')
		,@AgentIdAccount = ISNULL(ac.IdAccount, b.IdAccount)
		,@AgentPhoto = c.ProfileImageUrl
		,@AccountHierarchy = ISNULL(ac.AccountHierarchy, b.AccountHierarchy)
		,@ProfileRoundelImageUrl = c.ProfileRoundelImageUrl
		,@IdAppUser = b.IdAppUser
		,@ActivityComments = a.ActivityComments
	FROM dbo.Queue_DripEmail a WITH (NOLOCK)
	INNER JOIN Campaign ca WITH (NOLOCK) ON a.IdCampaign = ca.IdCampaign
	INNER JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.AuthenticationToken = B.AuthenticationToken
		AND DefaultContext = 1
	---AND ca.IdAppUserContext = b.IdAppUserContext      
	LEFT JOIN AppUser_ProfileInfo c WITH (NOLOCK) ON b.IdAppUser = c.IdAppUser
	LEFT JOIN AppUser_Contexts ac WITH (NOLOCK) ON ac.IdAppUserContext = ca.IdAppUserContext
	WHERE a.IdDripEmail = @IdDripEmail

	SET @IdAgent = CASE 
			WHEN @RecordType > 2
				THEN NULL
			ELSE @IdAgent
			END

	SELECT @TemplateHeaderLogo = TemplateHeaderLogo
		,@Disclaimer = Disclaimer
	FROM Configuration_Region_Feature
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT @Address1 = Address1
		,@Address2 = Address2
		,@Country = Country
		,@State = [State]
		,@City = City
		,@Zip = Zip
	FROM AppUser_Addresses
	WHERE IdAppUser = @IdAppUser

	IF @TemplateHeaderLogo IS NULL
		SELECT @TemplateHeaderLogo = TemplateHeaderLogo
		FROM Configuration_Region_Feature
		WHERE @AccountHierarchy LIKE AccountHierarchy + '/%'
		
	SELECT @ClientIdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @TemplateHeaderLogo IS NULL
		SELECT @TemplateHeaderLogo = TemplateHeaderLogo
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
				
		SELECT @BrokerPhoto = a.BrokerPhoto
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

	SELECT @AccountName = a.AccountName
		,@AccountLogo = ISNULL(@BrokerPhoto, ISNULL(a.AccountLogo, ''))
		,@AccountPrimaryContactEmail = ISNULL(a.PrimaryContactEmail, 'crm@gabriels.net')
		,@AccountPrimaryContactPhone = COALESCE(a.PrimaryContactPhone1, a.PrimaryContactPhone2, '')
		,@IdWebsite = a.IdWebsite
		,@ClientIdWebsite = a.ClientIdWebSite
		,@WebsiteUrl = ISNULL(a.WebsiteUrl, '')
		,@AgentOfficeAccountWebsiteUrlDomain = REPLACE(REPLACE(REPLACE(a.localsiteurl, 'http://', ''), 'https://', ''), 'www.', '')
	FROM dbo.Cache_ParentAccounts a WITH (NOLOCK)
	WHERE a.IdAccount = @IdAccount
		AND a.IdAccountGroup = @IdAccountGroup

	DECLARE @Cache_Agent_Drip TABLE (
		IdAccount INT
		,IdAccountGroup INT
		,IdWebsite INT
		,IdAgent VARCHAR(50)
		,AgentNameFirst VARCHAR(50)
		,AgentNameLast VARCHAR(50)
		,AgentEmail VARCHAR(150)
		,AgentPhoto VARCHAR(300)
		,AgentPhonePrimary VARCHAR(100)
		,AgentPhoneOffice VARCHAR(100)
		,AgentPhoneMobile VARCHAR(100)
		,AgentUrl VARCHAR(500)
		,AgentTitle VARCHAR(200)
		,AgentDesignation VARCHAR(MAX)
		,AgentPhoneBroker VARCHAR(100)
		,TeamName VARCHAR(500)
		)

	INSERT INTO @Cache_Agent_Drip (
		IdAccount
		,IdAccountGroup
		,IdWebsite
		,IdAgent
		,AgentNameFirst
		,AgentNameLast
		,AgentEmail
		,AgentPhoto
		,AgentPhonePrimary
		,AgentPhoneOffice
		,AgentPhoneMobile
		,AgentUrl
		,AgentTitle
		,AgentDesignation
		,AgentPhoneBroker
		,TeamName
		)
	SELECT a.IdAccount
		,a.IdAccountGroup
		,a.IdWebsite
		,IdAgent
		,AgentNameFirst
		,AgentNameLast
		,AgentEmail
		,AgentPhoto
		,AgentPhonePrimary
		,AgentPhoneOffice
		,AgentPhoneMobile
		,AgentUrl
		,AgentTitle
		,AgentDesignation
		,AgentPhoneBroker
		,TeamName
	FROM Cache_Agent a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
		AND a.IdWebsite = b.ClientIdWebSite
	WHERE b.IdWebsite = @IdWebsite

	DECLARE @Cache_Agent_ContactInfo_Drip TABLE (
		[IdWebsite] [int] NOT NULL
		,[IdAgent] [varchar](50) NOT NULL
		,[AgentPhoneMobile] [varchar](100)
		,[PrimaryContactPhone1] [nvarchar](50)
		,[PrimaryContactEmail] [nvarchar](300)
		,[FacebookUrl] [varchar](500)
		,[TwitterUrl] [varchar](500)
		,[InstagramUrl] [varchar](500)
		,[LinkedInUrl] [varchar](500)
		,[YoutubeUrl] [varchar](500) PRIMARY KEY (
			IdWebsite
			,IdAgent
			)
		)

	INSERT INTO @Cache_Agent_ContactInfo_Drip (
		IdWebsite
		,IdAgent
		,AgentPhoneMobile
		,PrimaryContactPhone1
		,PrimaryContactEmail
		,FacebookUrl
		,TwitterUrl
		,InstagramUrl
		,LinkedInUrl
		,YoutubeUrl
		)
	SELECT a.IdWebsite
		,IdAgent
		,AgentPhoneMobile
		,a.PrimaryContactPhone1
		,a.PrimaryContactEmail
		,FacebookUrl
		,TwitterUrl
		,InstagramUrl
		,LinkedInUrl
		,YoutubeUrl
	FROM Cache_Agent_ContactInfo a WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
		AND a.IdWebsite = b.ClientIdWebSite
	WHERE b.IdWebsite = @IdWebsite

	SELECT @AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(Address1 + ',<br/>', '') + ISNULL(' ' + Address2 + '<br/>', '') + dbo.udf_InitCap(ISNULL(City + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.[State] + ' ', '')) + ISNULL(Zip, ''), ', ,', ','), ',.', '.'), ' <br/>', '')
	FROM [dbo].AppUser_Addresses c WITH (NOLOCK)
	LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.[State] = Us.[state]
	WHERE IdAppUser = @IdAppUser

	SELECT @AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(Address1 + ',<br/>', '') + ISNULL(' ' + Address2 + '<br/>', '') + dbo.udf_InitCap(ISNULL(City + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.[State] + ' ', '')) + ISNULL(Zip, ''), ', ,', ','), ',.', '.'), ' <br/>', '')
		,@Address1 = Address1
		,@Address2 = Address2
	FROM [dbo].AppUser_Addresses c WITH (NOLOCK)
	LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.[State] = Us.[state]
	WHERE IdAppUser = @IdAppUser

	IF ISNULL(@AgentAddressHTML, '') = ''
	BEGIN
		SELECT @AgentAddressHTML = CASE 
				WHEN @PrimaryIdAccount = 82278
					THEN REPLACE(REPLACE(REPLACE(ISNULL(AccountAddress1 + ',<br/>', '') + ISNULL(' ' + AccountAddress2 + '<br/>', '') + dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')) + dbo.udf_InitCap(ISNULL(c.AccountAddressState, '')) + ISNULL(AccountAddressZip + ',', ',') + '<br/>' + dbo.udf_InitCap(ISNULL(AccountAddressCountry, '')), ', ,', ','), ',.', '.'), ' <br/>', '')
				ELSE REPLACE(REPLACE(REPLACE(ISNULL(AccountAddress1 + ',<br/>', '') + ISNULL(' ' + AccountAddress2 + '<br/>', '') + dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.AccountAddressState + ' ', '')) + ISNULL(AccountAddressZip, ''), ', ,', ','), ',.', '.'), ' <br/>', '')
				END
			,@Address1 = AccountAddress1
			,@Address2 = AccountAddress2
		FROM [dbo].[Cache_Accounts_LocationInfo] c WITH (NOLOCK)
		LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.AccountAddressState = Us.[state]
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
	END
	ELSE IF ISNULL(@AgentAddressHTML, '') = ''
	BEGIN
		SELECT @AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(BrokerAddress1 + ',<br/>', '') + ISNULL(' ' + BrokerAddress2 + '<br/>', '') + dbo.udf_InitCap(ISNULL(BrokerAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.BrokerAddressState + ' ', '')) + ISNULL(BrokerAddressZip, ''), ', ,', ','), ',.', '.'), ' <br/>', '')
			,@Address1 = BrokerAddress1
			,@Address2 = BrokerAddress2
		FROM [ext].[vw_Brokers_ManuallyEntered] c WITH (NOLOCK)
		LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.BrokerAddressState = Us.[state]
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
	END

	IF @IdAccount = 601
		AND @IdAccountGroup = 10
	BEGIN
		SET @AccountPrimaryContactEmail = 'news@listsothebysrealty.com'
	END

	SELECT DISTINCT IdContact = a.IdContact
		,IdAgent = ISNULL(@IdAgent, a.IdAgent)
		----,ContactEmail = ce.Email      
		,ExtraInfo = a.ExtraInfo
		,
		-- For token purpose        
		ContactName = ISNULL(a.Firstname, '') + ' ' + ISNULL(a.LastName, '')
		,ContactFirstName = ISNULL(a.Firstname, '')
		,AgentEmail = CASE 
			WHEN @IdWebsite = 680
				AND @ActivityComments LIKE 'Autoresponder%'
				THEN 'noreply@cityhomes.com'
			ELSE CASE 
					WHEN @IdWebsite = 680
						AND ISNULL(ap.ExistingSESVerifiedEmail, '') LIKE '%_@_%._%'
						AND ISNULL(ap.IsEmailSESVerfied, 0) = 0
						THEN ap.ExistingSESVerifiedEmail
					WHEN ISNULL(ap.ContactEmail, '') LIKE '%_@_%._%'
						THEN ap.ContactEmail
					WHEN b.IdAgent IS NULL
						THEN @AccountPrimaryContactEmail
					ELSE b.AgentEmail
					END
			END
		,AgentName = CASE 
			WHEN b.IdAgent IS NULL
				THEN @AccountName
			ELSE (b.AgentNameFirst + ' ' + b.AgentNameLast)
			END
		,AgentFirstName = CASE 
			WHEN b.IdAgent IS NULL
				THEN @AccountName
			ELSE b.AgentNameFirst
			END
		,AgentNameFirst = CASE 
			WHEN b.IdAgent IS NULL
				THEN @AccountName
			ELSE b.AgentNameFirst
			END
		,AgentNameLast = CASE 
			WHEN b.IdAgent IS NULL
				THEN @AccountName
			ELSE b.AgentNameLast
			END
		,AgentPhonePrimary = CASE 
			WHEN b.IdAgent IS NULL
				THEN CASE 
						WHEN (
								@IdWebsite IN (
									170
									,600
									,607
									,617
									)
								)
							THEN ''
						ELSE @AccountPrimaryContactPhone
						END
			WHEN @IdWebsite = 680
				THEN ISNULL(ap.PrimaryPhone, b.AgentPhonePrimary)
			ELSE b.AgentPhonePrimary
			END
		,AgentPhoneOffice = CASE 
			WHEN b.IdAgent IS NULL
				THEN @AccountPrimaryContactPhone
			WHEN @IdWebsite = 680
				AND PT.[Name] = 'Work'
				THEN ISNULL(ap.PrimaryPhone, b.AgentPhoneOffice)
			WHEN @IdWebsite = 680
				AND SPT.[Name] = 'Work'
				THEN ISNULL(ap.SecondaryPhone, b.AgentPhoneOffice)
			ELSE b.AgentPhoneOffice
			END
		,AgentPhoneMobile = CASE 
			WHEN PT.[Name] = 'Mobile'
				AND @IdWebsite = 680
				THEN ap.PrimaryPhone
			WHEN SPT.[Name] = 'Mobile'
				AND @IdWebsite = 680
				THEN ap.SecondaryPhone
			WHEN ISNULL(ap.PrimaryPhone, '') <> ''
				AND @IdWebsite <> 680
				THEN ap.PrimaryPhone
			ELSE b.AgentPhoneMobile
			END
		,AgentPhoto = CASE 
			WHEN b.IdAgent IS NULL
				THEN CASE 
						WHEN (
								@IdWebsite IN (
									170
									,600
									,607
									,617
									)
								)
							THEN @AccountLogo
						ELSE ISNULL(@AgentPhoto, @AccountLogo)
						END
			ELSE CASE 
					WHEN ISNULL(aup.ProfileImageUrl, '') <> ''
						THEN aup.ProfileImageUrl
					ELSE b.AgentPhoto
					END
			END
		,AgentUrl = CASE 
			WHEN @PrimaryIdAccount IN (
					887
					,517
					,689
					,3001
					,83246
					,4033
					)
				AND (
					ap.ContactWebsite LIKE 'http://%'
					OR ap.ContactWebsite LIKE 'www.%'
					OR ap.ContactWebsite LIKE 'https://%'
					)
				THEN ap.ContactWebsite
			WHEN b.IdAgent IS NULL
				THEN 'http://' + @WebsiteUrl
			ELSE (
					CASE 
						WHEN b.AgentUrl LIKE '%http://%'
							THEN b.AgentUrl
						ELSE 'http://' + @WebsiteUrl + '/associate/' + CONVERT(VARCHAR, b.IdWebsite) + '-a-' + ISNULL(@IdAgent, a.IdAgent)
						END
					)
			END
		,AgentTitle = b.AgentTitle
		,AgentDesignation = CASE 
			WHEN a.IdAccount = 724
				AND a.IdAccountGroup = 10
				-- Special Logic for Soleil SIR (https://workflow.gabriels.net/browse/SIRSOLEIL-122)        
				THEN (
						CASE 
							WHEN a.IdAgent = '724-4007652'
								THEN 'Managing Broker/Owner'
							ELSE 'REALTOR Associate'
							END
						)
			ELSE b.AgentDesignation
			END
		,OfficeName = ISNULL(cp.AccountName, @AccountName)
		,AccountName = ISNULL(cp.AccountName, @AccountName)
		--,ContactFlag = ISNULL(a.ContactFlag, '')      
		,BrokerPhone = ISNULL(CAT.PrimaryContactPhone1, @AccountPrimaryContactPhone)
		,BrokerEmail = ISNULL(CAT.PrimaryContactEmail, @AccountPrimaryContactEmail)
		,BrokerOfficeName = CASE 
			WHEN CP.IdAccountGroup = 10
				AND dbo.udf_CRM_GetPrimaryAccount(CP.IdAccountGroup, CP.IdAccount) = 601
				THEN ''
			ELSE ISNULL(CP.AccountName, @AccountName)
			END
		,MobileAppCode = ISNULL(AD.MobileAppCode, '')
		,TemplateHeaderLogo = @TemplateHeaderLogo
		,TemplateHeaderLogoDark = REPLACE(@TemplateHeaderLogo, 'bright', 'dark')
		,MarketReport = CASE 
			WHEN @IdAccountGroup = 10
				AND @IdAccount = 83246
				THEN CASE 
						WHEN ISNULL(@IdAgent, '') <> ''
							AND ISNULL(b.AgentUrl, '') <> ''
							THEN CASE 
									WHEN b.AgentUrl LIKE 'http%'
										THEN REPLACE(b.AgentUrl, 'http://', 'https://') + '/eng/market-report'
									ELSE 'https://' + b.AgentUrl + '.goldengatesir.com/eng/market-report'
									END
						ELSE 'https://www.goldengatesir.com/eng/market-report'
						END
			ELSE ''
			END
		,BrokerName = @AccountName
		,AgentAddress = REPLACE(@AgentAddressHTML, '<br/>', '')
		,AgentAddressHTML = REPLACE(@AgentAddressHTML, '<br/>', '')
		,CacheAgentMail = b.AgentEmail
		,AgentOfficeAccountWebsiteUrlDomain = @AgentOfficeAccountWebsiteUrlDomain
		,TeamName = ISNULL(b.TeamName, '')
		,FacebookUrl = ISNULL(COALESCE(ap.FacebookUrl, CAT.FacebookUrl, CWSS.FacebookUrl), '')
		,TwitterUrl = ISNULL(COALESCE(ap.TwitterUrl, CAT.TwitterUrl, CWSS.TwitterUrl), '')
		,LinkedInUrl = ISNULL(COALESCE(ap.LinkedInUrl, CAT.LinkedInUrl, CWSS.LinkedInUrl), '')
		,InstagramUrl = ISNULL(COALESCE(ap.InstagramUrl, CAT.InstagramUrl, CWSS.InstagramUrl), '')
		,YoutubeUrl = ISNULL(CAT.youtubeurl, '')
		,AgentPhoneBroker = b.AgentPhoneBroker
		,ProfileRoundelImageUrl = CASE 
			WHEN ISNULL(@ProfileRoundelImageUrl, '') <> ''
				THEN @ProfileRoundelImageUrl
			ELSE CASE 
					WHEN ISNULL(@AgentPhoto, '') = ''
						THEN b.AgentPhoto
					ELSE @AgentPhoto
					END
			END
		,[Year] = DATEPART(YYYY, GETDATE())
		,Disclaimer = @Disclaimer
		,IsEmailSESVerfied = CASE 
			WHEN @IdWebsite = 680
				AND ISNULL(ap.ExistingSESVerifiedEmail, '') LIKE '%_@_%._%'
				AND ISNULL(ap.IsEmailSESVerfied, 0) = 0
				THEN 1
			ELSE ap.IsEmailSESVerfied
			END
		,Address1 = ISNULL(@Address1, '')
		,Address2 = ISNULL(@Address2, '')
		,City = ISNULL(@City, '')
		,[State] = ISNULL(@State, '')
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN @IdContacts X ON a.IdContact = x.value
	LEFT JOIN @Cache_Agent_Drip b ON ISNULL(@IdAgent, a.IdAgent) = b.IdAgent --Use @IdAgent's info for sender when not NULL        
		--AND b.IdWebsite = @ClientIdWebsite --Agent is distinct by IdWebsite level        
	LEFT JOIN dbo.Cache_ParentAccounts cp WITH (NOLOCK) ON b.IdAccountGroup = cp.IdAccountGroup
		AND b.IdAccount = cp.IdAccount
		AND cp.IdWebsite = @IdWebsite
	LEFT JOIN dbo.vw_AppUser_AppUserContexts ap WITH (NOLOCK) ON b.IdAccountGroup = ap.IdAccountGroup
		AND b.IdAccount = ap.IdAccount
		AND b.IdAgent = ap.IdAgent
		AND ap.active = 'Y'
		AND ap.DefaultContext = 1
	LEFT JOIN dbo.AppUser_ProfileInfo aup WITH (NOLOCK) ON ap.IdAppUser = aup.IdAppUser
	LEFT JOIN @Cache_Agent_ContactInfo_Drip CAT ON ISNULL(@IdAgent, a.IdAgent) = CAT.IdAgent
	---AND CAT.IdWebsite = @ClientIdWebsite      
	LEFT JOIN [dbo].AgentDesignation AD WITH (NOLOCK) ON b.IdAgent = AD.IdAgent
		AND AD.IdWebsite = @IdWebsite
	--LEFT JOIN dbo.ContactEmails ce WITH (NOLOCK) ON a.IdContact = ce.IdContact      
	---AND ce.[Primary] = 1      
	LEFT JOIN dbo.Configuration_Website_Settings CWSS WITH (NOLOCK) ON CWSS.IdWebsite = @IdWebsite
		AND ISNULL(ISNULL(@IdAgent, a.IdAgent), '') = ''
	LEFT JOIN Configuration_PhoneTypes PT WITH (NOLOCK) ON ap.PrimaryPhoneType = PT.IdPhoneType
	LEFT JOIN Configuration_PhoneTypes SPT WITH (NOLOCK) ON ap.SecondaryPhoneType = SPT.IdPhoneType
	ORDER BY ContactName ASC
END
GO
GRANT EXEC
	ON [dbo].usp_Utility_GetAgentTemplateTokensByIdContactsForDrip
	TO [crm]
	
