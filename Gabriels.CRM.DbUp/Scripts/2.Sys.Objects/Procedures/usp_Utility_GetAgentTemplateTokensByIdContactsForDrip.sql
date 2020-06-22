SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetAgentTemplateTokensByIdContactsForDrip') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetAgentTemplateTokensByIdContactsForDrip
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetAgentTemplateTokensByIdContactsForDrip]
@IdContacts IntTVP READONLY,
@IdDripEmail INT

As
Begin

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
		,@AgentAddress1 VARCHAR(500)
		,@AgentAddress2 VARCHAR(500)
		,@AgentAddressCity VARCHAR(100)
		,@AgentAddressCountry VARCHAR(100)
		,@AgentAddressState VARCHAR(100)
		,@AgentAddressZip VARCHAR(100)



		SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE WHEN RecordType>2 THEN NULL ELSE IdRecord END
		,@RecordType = RecordType
		,@IncludeChildrenContactsOnly = IncludeChildrenContactsOnly
		,@AppuserName = ISNULL(FirstName, '') + ' ' + ISNULL(LastName, '')
		,@AppuserContactEmail = ISNULL(ContactEmail, '')
		,@AgentIdAccount = b.IdAccount
		,@AgentPhoto = c.ProfileImageUrl
	FROM dbo.Queue_DripEmail a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.AuthenticationToken = B.AuthenticationToken
	LEFT JOIN AppUser_ProfileInfo c WITH (NOLOCK) ON b.IdAppUser = c.IdAppUser
	WHERE a.IdDripEmail = @IdDripEmail


	SELECT @TemplateHeaderLogo = TemplateHeaderLogo
	FROM dbo.Configuration_Feature WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR IdAccount = 0
			)

	SELECT @AccountName = a.AccountName
		,@AccountLogo = ISNULL(b.BrokerPhoto, ISNULL(a.AccountLogo, ''))
		,@AccountPrimaryContactEmail = ISNULL(a.PrimaryContactEmail, 'crm@gabriels.net')
		,@AccountPrimaryContactPhone = COALESCE(a.PrimaryContactPhone1, a.PrimaryContactPhone2, '')
		,@IdWebsite = a.ClientIdWebsite
		,@WebsiteUrl = ISNULL(a.WebsiteUrl, '')
		,@AgentOfficeAccountWebsiteUrlDomain = REPLACE(REPLACE(REPLACE(a.localsiteurl,'http://',''),'https://',''),'www.','')
	FROM dbo.Cache_ParentAccounts a WITH (NOLOCK)
	LEFT JOIN dbo.Configuration_Feature b WITH (NOLOCK) ON (
			a.IdAccount = b.IdAccount
			OR b.IdAccount = 0
			)
		AND a.IdAccountGroup = b.IdAccountGroup
	WHERE a.IdAccount = @IdAccount
		AND a.IdAccountGroup = @IdAccountGroup

	SELECT *
	INTO #Cache_Agent_ContactInfo_Temp
	FROM Cache_Agent_ContactInfo WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite


	SELECT @AgentAddressHTML = CASE 
			WHEN @PrimaryIdAccount = 82278
				THEN REPLACE(REPLACE(REPLACE(ISNULL(AccountAddress1 + ',<br/>', '') + ISNULL(' ' + AccountAddress2 + '<br/>', '') + dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')) + dbo.udf_InitCap(ISNULL(c.AccountAddressState, '')) + ISNULL(AccountAddressZip + ',', ',') + '<br/>' + dbo.udf_InitCap(ISNULL(AccountAddressCountry, '')), ', ,', ','), ',.', '.'), ' <br/>', '')
			ELSE REPLACE(REPLACE(REPLACE(ISNULL(AccountAddress1 + ',<br/>', '') + ISNULL(' ' + AccountAddress2 + '<br/>', '') + dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.AccountAddressState + ' ', '')) + ISNULL(AccountAddressZip, ''), ', ,', ','), ',.', '.'), ' <br/>', '')
			END,
			@AgentAddress1 = ISNULL(AccountAddress1,''),
			@AgentAddress2 = ISNULL(AccountAddress2,''),
			@AgentAddressCity = dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')),
			@AgentAddressState = dbo.udf_InitCap(COALESCE(Us.Abbreviation,c.AccountAddressState,'')),
			@AgentAddressZip = ISNULL(AccountAddressZip,''),
			@AgentAddressCountry = dbo.udf_InitCap(ISNULL(AccountAddressCountry, ''))
	FROM [dbo].[Cache_Accounts_LocationInfo] c WITH (NOLOCK)
	LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.AccountAddressState = Us.[state]
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = CASE 
			WHEN @IdAccountGroup = 279
				AND @RecordType = 2
				THEN @AgentIdAccount
			ELSE @IdAccount
			END

	IF @AgentAddressHTML = ''
	BEGIN
		SELECT @AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(BrokerAddress1 + ',<br/>', '') + ISNULL(' ' + BrokerAddress2 + '<br/>', '') + dbo.udf_InitCap(ISNULL(BrokerAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.BrokerAddressState + ' ', '')) + ISNULL(BrokerAddressZip, ''), ', ,', ','), ',.', '.'), ' <br/>', ''),
		@AgentAddress1 = ISNULL(c.BrokerAddress1,''),
			@AgentAddress2 = ISNULL(c.BrokerAddress2,''),
			@AgentAddressCity = dbo.udf_InitCap(ISNULL(c.BrokerAddressCity,'')),
			@AgentAddressState = COALESCE(Us.Abbreviation,c.BrokerAddressState,''),
			@AgentAddressZip = ISNULL(BrokerAddressZip,''),
			@AgentAddressCountry = ISNULL(BrokerAddressCounty,'')
		FROM [ext].[vw_Brokers_ManuallyEntered] c WITH (NOLOCK)
		LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.BrokerAddressState = Us.[state]
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = CASE 
				WHEN @IdAccountGroup = 279
					AND @RecordType = 2
					THEN @AgentIdAccount
				ELSE @IdAccount
				END
	END

	IF @IdAccount = 601
		AND @IdAccountGroup = 10
	BEGIN
		SET @AccountPrimaryContactEmail = 'news@listsothebysrealty.com'
	END

	-- Customization for Kuper SIR  
	IF @IdAccount = 874
		AND @IdAccountGroup = 10
	BEGIN
		SET @AccountPrimaryContactEmail = 'lynn.hernandez@kupersir.com'
		SET @AccountLogo = 'https://s3.amazonaws.com/gtsmedia/[55ac910e-84d2-493e-b965-06b23bed9a50]Morgan_Leach.jpg'
	END

	SELECT IdContact = a.IdContact
		,IdAgent = a.IdAgent
		,ExtraInfo = a.ExtraInfo
		-- For token purpose  
		,AgentEmail = CASE 
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount IN (
					948
					,83246
					)
				AND @RecordType > 2
				AND ISNULL(@AppuserContactEmail, '') LIKE '%_@_%._%'
				THEN @AppuserContactEmail
			WHEN ISNULL(ap.ContactEmail, '') LIKE '%_@_%._%'
				THEN ap.ContactEmail
			WHEN b.IdAgent IS NULL
				THEN @AccountPrimaryContactEmail
			ELSE b.AgentEmail
			END
		,AgentName = CASE 
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount = 948
				AND @RecordType > 2
				AND ISNULL(@AppuserName, '') <> ''
				THEN @AppuserName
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
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount = 948
				AND @RecordType > 2
				THEN ISNULL(ap.ContactMobile, @AccountPrimaryContactPhone)
			WHEN b.IdAgent IS NULL
				THEN @AccountPrimaryContactPhone
			ELSE ISNULL(b.AgentPhonePrimary, b.AgentPhoneMobile)
			END
		,AgentPhoneOffice = CASE 
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount = 948
				AND @RecordType > 2
				THEN ISNULL(ap.ContactMobile, @AccountPrimaryContactPhone)
			WHEN b.IdAgent IS NULL
				THEN @AccountPrimaryContactPhone
			ELSE b.AgentPhoneOffice
			END
		,AgentPhoneMobile = CASE 
					WHEN ISNULL(ap.ContactMobile, '') = ''
						THEN CAT.AgentPhoneMobile
					ELSE ap.ContactMobile
					END
		,AgentPhoto = CASE 
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount = 948
				AND @RecordType > 2
				THEN ISNULL(@AgentPhoto, @AccountLogo)
			WHEN b.IdAgent IS NULL
				THEN @AccountLogo
			ELSE b.AgentPhoto
			END
		,AgentUrl = CASE 
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount = 948
				AND @RecordType > 2
				THEN ap.ContactWebsite
			WHEN b.Agenturl NOT LIKE 'http%'
				AND ISNULL(b.Agenturl, '') <> ''
				AND @PrimaryIdAccount IN (1145)
				THEN 'http://' + ISNULL(CW.WebsiteURL, '') + '/associate/' + '198' + '-a-' + a.IdAgent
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
						ELSE 'http://' + @WebsiteUrl + '/associate/' + CONVERT(VARCHAR, @IdWebsite) + '-a-' + ISNULL(@IdAgent, a.IdAgent)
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
				AND b.AgentUrl LIKE 'http://%'
				THEN b.AgentUrl + '/eng/market-report'
			WHEN @IdAccountGroup = 10
				AND @IdAccount = 83246
				AND b.AgentUrl NOT LIKE 'http://%'
				AND ISNULL(b.AgentUrl, '') <> ''
				THEN 'http://' + b.AgentUrl + '.goldengatesir.com/eng/market-report'
			ELSE ''
			END
		,BrokerName = @AccountName
		,AgentAddress = REPLACE(@AgentAddressHTML, '<br/>', '')
		,AgentAddressHTML = REPLACE(@AgentAddressHTML, '<br/>', '')
		,CacheAgentMail = b.AgentEmail
		,AgentOfficeAccountWebsiteUrlDomain = @AgentOfficeAccountWebsiteUrlDomain
		,TeamName = ISNULL(b.TeamName,'')
		,FacebookUrl = COALESCE(ap.FacebookUrl,CAT.FacebookUrl,'')
		,TwitterUrl = COALESCE(ap.TwitterUrl,CAT.TwitterUrl,'')
		,LinkedInUrl = COALESCE(ap.LinkedInUrl,CAT.LinkedInUrl,'')
		,InstagramUrl = COALESCE(ap.InstagramUrl,CAT.InstagramUrl,'')
		,AgentPhoneBroker = b.AgentPhoneBroker
		,AgentAddress1 = @AgentAddress1
		,AgentAddress2 = @AgentAddress2
		,AgentAddressCity = @AgentAddressCity
		,AgentAddressCountry = @AgentAddressCountry
		,AgentAddressState = @AgentAddressState
		,AgentAddressZip = @AgentAddressZip
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN @IdContacts X ON a.IdContact = X.Value
	LEFT JOIN dbo.Cache_Agent b WITH (NOLOCK) ON ISNULL(@IdAgent, a.IdAgent) = b.IdAgent --Use @IdAgent's info for sender when not NULL  
		AND b.IdWebsite = @IdWebsite --Agent is distinct by IdWebsite level  
	LEFT JOIN dbo.Cache_ParentAccounts cp WITH (NOLOCK) ON b.IdAccountGroup = cp.IdAccountGroup
		AND b.IdAccount = cp.IdAccount
		AND cp.IdWebsite = @IdWebsite
	LEFT JOIN dbo.AppUser ap WITH (NOLOCK) ON b.IdAccountGroup = ap.IdAccountGroup
		AND b.IdAccount = ap.IdAccount
		AND b.IdAgent = ap.IdRecord
		AND ap.active = 'Y'
	LEFT JOIN dbo.#Cache_Agent_ContactInfo_Temp CAT WITH (NOLOCK) ON ISNULL(@IdAgent, a.IdAgent) = CAT.IdAgent
		AND CAT.IdWebsite = @IdWebsite
	LEFT JOIN [dbo].AgentDesignation AD WITH (NOLOCK) ON b.IdAgent = AD.IdAgent
		AND AD.IdWebsite = @IdWebsite
	LEFT JOIN dbo.vw_CMS_WebsiteURLsPerId CW WITH (NOLOCK) ON b.IdWebsite = CW.IdWebsite
		AND CW.IsDefault = 1
	ORDER BY a.IdContact ASC
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAgentTemplateTokensByIdContactsForDrip
	TO [crm]SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetAgentTemplateTokensByIdContactsForDrip') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetAgentTemplateTokensByIdContactsForDrip
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetAgentTemplateTokensByIdContactsForDrip]
@IdContacts IntTVP READONLY,
@IdDripEmail INT

As
Begin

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
		,@AgentAddress1 VARCHAR(500)
		,@AgentAddress2 VARCHAR(500)
		,@AgentAddressCity VARCHAR(100)
		,@AgentAddressCountry VARCHAR(100)
		,@AgentAddressState VARCHAR(100)
		,@AgentAddressZip VARCHAR(100)



		SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE WHEN RecordType>2 THEN NULL ELSE IdRecord END
		,@RecordType = RecordType
		,@IncludeChildrenContactsOnly = IncludeChildrenContactsOnly
		,@AppuserName = ISNULL(FirstName, '') + ' ' + ISNULL(LastName, '')
		,@AppuserContactEmail = ISNULL(ContactEmail, '')
		,@AgentIdAccount = b.IdAccount
		,@AgentPhoto = c.ProfileImageUrl
	FROM dbo.Queue_DripEmail a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.AuthenticationToken = B.AuthenticationToken
	LEFT JOIN AppUser_ProfileInfo c WITH (NOLOCK) ON b.IdAppUser = c.IdAppUser
	WHERE a.IdDripEmail = @IdDripEmail


	SELECT @TemplateHeaderLogo = TemplateHeaderLogo
	FROM dbo.Configuration_Feature WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR IdAccount = 0
			)

	SELECT @AccountName = a.AccountName
		,@AccountLogo = ISNULL(b.BrokerPhoto, ISNULL(a.AccountLogo, ''))
		,@AccountPrimaryContactEmail = ISNULL(a.PrimaryContactEmail, 'crm@gabriels.net')
		,@AccountPrimaryContactPhone = COALESCE(a.PrimaryContactPhone1, a.PrimaryContactPhone2, '')
		,@IdWebsite = a.ClientIdWebsite
		,@WebsiteUrl = ISNULL(a.WebsiteUrl, '')
		,@AgentOfficeAccountWebsiteUrlDomain = REPLACE(REPLACE(REPLACE(a.localsiteurl,'http://',''),'https://',''),'www.','')
	FROM dbo.Cache_ParentAccounts a WITH (NOLOCK)
	LEFT JOIN dbo.Configuration_Feature b WITH (NOLOCK) ON (
			a.IdAccount = b.IdAccount
			OR b.IdAccount = 0
			)
		AND a.IdAccountGroup = b.IdAccountGroup
	WHERE a.IdAccount = @IdAccount
		AND a.IdAccountGroup = @IdAccountGroup

	SELECT *
	INTO #Cache_Agent_ContactInfo_Temp
	FROM Cache_Agent_ContactInfo WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite


	SELECT @AgentAddressHTML = CASE 
			WHEN @PrimaryIdAccount = 82278
				THEN REPLACE(REPLACE(REPLACE(ISNULL(AccountAddress1 + ',<br/>', '') + ISNULL(' ' + AccountAddress2 + '<br/>', '') + dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')) + dbo.udf_InitCap(ISNULL(c.AccountAddressState, '')) + ISNULL(AccountAddressZip + ',', ',') + '<br/>' + dbo.udf_InitCap(ISNULL(AccountAddressCountry, '')), ', ,', ','), ',.', '.'), ' <br/>', '')
			ELSE REPLACE(REPLACE(REPLACE(ISNULL(AccountAddress1 + ',<br/>', '') + ISNULL(' ' + AccountAddress2 + '<br/>', '') + dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.AccountAddressState + ' ', '')) + ISNULL(AccountAddressZip, ''), ', ,', ','), ',.', '.'), ' <br/>', '')
			END,
			@AgentAddress1 = ISNULL(AccountAddress1,''),
			@AgentAddress2 = ISNULL(AccountAddress2,''),
			@AgentAddressCity = dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')),
			@AgentAddressState = dbo.udf_InitCap(COALESCE(Us.Abbreviation,c.AccountAddressState,'')),
			@AgentAddressZip = ISNULL(AccountAddressZip,''),
			@AgentAddressCountry = dbo.udf_InitCap(ISNULL(AccountAddressCountry, ''))
	FROM [dbo].[Cache_Accounts_LocationInfo] c WITH (NOLOCK)
	LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.AccountAddressState = Us.[state]
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = CASE 
			WHEN @IdAccountGroup = 279
				AND @RecordType = 2
				THEN @AgentIdAccount
			ELSE @IdAccount
			END

	IF @AgentAddressHTML = ''
	BEGIN
		SELECT @AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(BrokerAddress1 + ',<br/>', '') + ISNULL(' ' + BrokerAddress2 + '<br/>', '') + dbo.udf_InitCap(ISNULL(BrokerAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.BrokerAddressState + ' ', '')) + ISNULL(BrokerAddressZip, ''), ', ,', ','), ',.', '.'), ' <br/>', ''),
		@AgentAddress1 = ISNULL(c.BrokerAddress1,''),
			@AgentAddress2 = ISNULL(c.BrokerAddress2,''),
			@AgentAddressCity = dbo.udf_InitCap(ISNULL(c.BrokerAddressCity,'')),
			@AgentAddressState = COALESCE(Us.Abbreviation,c.BrokerAddressState,''),
			@AgentAddressZip = ISNULL(BrokerAddressZip,''),
			@AgentAddressCountry = ISNULL(BrokerAddressCounty,'')
		FROM [ext].[vw_Brokers_ManuallyEntered] c WITH (NOLOCK)
		LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.BrokerAddressState = Us.[state]
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = CASE 
				WHEN @IdAccountGroup = 279
					AND @RecordType = 2
					THEN @AgentIdAccount
				ELSE @IdAccount
				END
	END

	IF @IdAccount = 601
		AND @IdAccountGroup = 10
	BEGIN
		SET @AccountPrimaryContactEmail = 'news@listsothebysrealty.com'
	END

	-- Customization for Kuper SIR  
	IF @IdAccount = 874
		AND @IdAccountGroup = 10
	BEGIN
		SET @AccountPrimaryContactEmail = 'lynn.hernandez@kupersir.com'
		SET @AccountLogo = 'https://s3.amazonaws.com/gtsmedia/[55ac910e-84d2-493e-b965-06b23bed9a50]Morgan_Leach.jpg'
	END

	SELECT IdContact = a.IdContact
		,IdAgent = a.IdAgent
		,ContactEmail = ce.Email
		,ExtraInfo = a.ExtraInfo
		,
		-- For token purpose  
		ContactName = ISNULL(a.Firstname,'')+' '+ISNULL(a.LastName,'')
		,ContactFirstName = ISNULL(a.Firstname,'')
		,AgentEmail = CASE 
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount IN (
					948
					,83246
					)
				AND @RecordType > 2
				AND ISNULL(@AppuserContactEmail, '') LIKE '%_@_%._%'
				THEN @AppuserContactEmail
			WHEN ISNULL(ap.ContactEmail, '') LIKE '%_@_%._%'
				THEN ap.ContactEmail
			WHEN b.IdAgent IS NULL
				THEN @AccountPrimaryContactEmail
			ELSE b.AgentEmail
			END
		,AgentName = CASE 
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount = 948
				AND @RecordType > 2
				AND ISNULL(@AppuserName, '') <> ''
				THEN @AppuserName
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
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount = 948
				AND @RecordType > 2
				THEN ISNULL(ap.ContactMobile, @AccountPrimaryContactPhone)
			WHEN b.IdAgent IS NULL
				THEN @AccountPrimaryContactPhone
			ELSE ISNULL(b.AgentPhonePrimary, b.AgentPhoneMobile)
			END
		,AgentPhoneOffice = CASE 
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount = 948
				AND @RecordType > 2
				THEN ISNULL(ap.ContactMobile, @AccountPrimaryContactPhone)
			WHEN b.IdAgent IS NULL
				THEN @AccountPrimaryContactPhone
			ELSE b.AgentPhoneOffice
			END
		,AgentPhoneMobile = CASE 
					WHEN ISNULL(ap.ContactMobile, '') = ''
						THEN CAT.AgentPhoneMobile
					ELSE ap.ContactMobile
					END
		,AgentPhoto = CASE 
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount = 948
				AND @RecordType > 2
				THEN ISNULL(@AgentPhoto, @AccountLogo)
			WHEN b.IdAgent IS NULL
				THEN @AccountLogo
			ELSE b.AgentPhoto
			END
		,AgentUrl = CASE 
			WHEN a.IdAccountGroup = 10
				AND a.IdAccount = 948
				AND @RecordType > 2
				THEN ap.ContactWebsite
			WHEN b.Agenturl NOT LIKE 'http%'
				AND ISNULL(b.Agenturl, '') <> ''
				AND @PrimaryIdAccount IN (1145)
				THEN 'http://' + ISNULL(CW.WebsiteURL, '') + '/associate/' + '198' + '-a-' + a.IdAgent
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
						ELSE 'http://' + @WebsiteUrl + '/associate/' + CONVERT(VARCHAR, @IdWebsite) + '-a-' + ISNULL(@IdAgent, a.IdAgent)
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
				AND b.AgentUrl LIKE 'http://%'
				THEN b.AgentUrl + '/eng/market-report'
			WHEN @IdAccountGroup = 10
				AND @IdAccount = 83246
				AND b.AgentUrl NOT LIKE 'http://%'
				AND ISNULL(b.AgentUrl, '') <> ''
				THEN 'http://' + b.AgentUrl + '.goldengatesir.com/eng/market-report'
			ELSE ''
			END
		,BrokerName = @AccountName
		,AgentAddress = REPLACE(@AgentAddressHTML, '<br/>', '')
		,AgentAddressHTML = REPLACE(@AgentAddressHTML, '<br/>', '')
		,CacheAgentMail = b.AgentEmail
		,AgentOfficeAccountWebsiteUrlDomain = @AgentOfficeAccountWebsiteUrlDomain
		,TeamName = ISNULL(b.TeamName,'')
		,FacebookUrl = COALESCE(ap.FacebookUrl,CAT.FacebookUrl,'')
		,TwitterUrl = COALESCE(ap.TwitterUrl,CAT.TwitterUrl,'')
		,LinkedInUrl = COALESCE(ap.LinkedInUrl,CAT.LinkedInUrl,'')
		,InstagramUrl = COALESCE(ap.InstagramUrl,CAT.InstagramUrl,'')
		,AgentPhoneBroker = b.AgentPhoneBroker
		,AgentAddress1 = @AgentAddress1
		,AgentAddress2 = @AgentAddress2
		,AgentAddressCity = @AgentAddressCity
		,AgentAddressCountry = @AgentAddressCountry
		,AgentAddressState = @AgentAddressState
		,AgentAddressZip = @AgentAddressZip
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN @IdContacts X ON a.IdContact = X.Value
	LEFT JOIN dbo.Cache_Agent b WITH (NOLOCK) ON ISNULL(@IdAgent, a.IdAgent) = b.IdAgent --Use @IdAgent's info for sender when not NULL  
		AND b.IdWebsite = @IdWebsite --Agent is distinct by IdWebsite level  
	LEFT JOIN dbo.Cache_ParentAccounts cp WITH (NOLOCK) ON b.IdAccountGroup = cp.IdAccountGroup
		AND b.IdAccount = cp.IdAccount
		AND cp.IdWebsite = @IdWebsite
	LEFT JOIN dbo.AppUser ap WITH (NOLOCK) ON b.IdAccountGroup = ap.IdAccountGroup
		AND b.IdAccount = ap.IdAccount
		AND b.IdAgent = ap.IdRecord
		AND ap.active = 'Y'
	LEFT JOIN dbo.#Cache_Agent_ContactInfo_Temp CAT WITH (NOLOCK) ON ISNULL(@IdAgent, a.IdAgent) = CAT.IdAgent
		AND CAT.IdWebsite = @IdWebsite
	LEFT JOIN [dbo].AgentDesignation AD WITH (NOLOCK) ON b.IdAgent = AD.IdAgent
		AND AD.IdWebsite = @IdWebsite
	LEFT JOIN dbo.vw_CMS_WebsiteURLsPerId CW WITH (NOLOCK) ON b.IdWebsite = CW.IdWebsite
		AND CW.IsDefault = 1
	LEFT JOIN dbo.ContactEmails ce WITH (NOLOCK) ON a.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	ORDER BY a.IdContact ASC
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAgentTemplateTokensByIdContactsForDrip
	TO [crm]