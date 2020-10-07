SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetAgentByIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetAgentByIdAppUser
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetAgentByIdAppUser] @IdAppUser INT
AS
BEGIN
	------------------------------------------------------------------------------------------------
	-- Temporary Variables
	------------------------------------------------------------------------------------------------
	DECLARE @CRMEnvironment VARCHAR(200)
		,@IdRecord VARCHAR(50)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@RecordType INT
		,@IdWebsite INT
		,@ClientIdWebsite INT
		,@WebsiteURL VARCHAR(500)
		,@TemplateHeaderLogo VARCHAR(500)
		,@FacebookUrl VARCHAR(500)
		,@TwitterUrl VARCHAR(500)
		,@InstagramUrl VARCHAR(500)
		,@LinkedInUrl VARCHAR(500)
		,@AccountName VARCHAR(500)
		,@AccountLogo VARCHAR(2000)
		,@AccountPrimaryContactEmail VARCHAR(500)
		,@AccountPrimaryContactPhone VARCHAR(100)
		,@ReplyToEmail VARCHAR(500)
		,@AgentProfile VARCHAR(MAX) = ''
		,@AgentAddressHTML VARCHAR(MAX) = ''
		,@AgentAddressStreet VARCHAR(MAX) = ''
		,@AgentAddressCity VARCHAR(MAX) = ''
		,@AgentAddressState VARCHAR(MAX) = ''
		,@AgentAddressZip VARCHAR(10) = ''
		,@AgentAddressCountry VARCHAR(200) = ''
		,@IdDripProcessPreference INT = 10
		,@OfficeName VARCHAR(500)
		,@DeduplicationPolicy INT = 10
		,-- Deduplication based on Email only
		@RealtorProfileUrl VARCHAR(500)
		,@ProfileImageUrl VARCHAR(MAX)
		,@FeatureConfiguration VARCHAR(MAX)
		,@FirstName VARCHAR(200)
		,@LastName VARCHAR(200)
		,@ListingsQueryAccountFilterType INT
		,@AgentOfficeAccountWebsiteUrl NVARCHAR(300)
		,@AccountHierarchy NVARCHAR(500)
		,@PrivateListingsQueryAccountFilterType INT
		,@ProfileRoundelImageUrl VARCHAR(MAX)
		,@IdAppUserContext  INT

	------------------------------------------------------------------------------------------------
	-- Get User
	------------------------------------------------------------------------------------------------
	SELECT @IdRecord = IdAgent
		,@IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@RecordType = RecordType
		,@FacebookUrl = FacebookUrl
		,@TwitterUrl = TwitterUrl
		,@LinkedInUrl = LinkedInUrl
		,@InstagramUrl = InstagramUrl
		,@ReplyToEmail = ReplyToEmail
		,@RealtorProfileUrl = ISNULL(RealtorProfileUrl, '')
		,@ProfileImageUrl = ISNULL(ProfileImageUrl, '')
		,@FirstName = FirstName
		,@LastName = LastName
		,@AccountHierarchy = AccountHierarchy
		,@ProfileRoundelImageUrl = b.ProfileRoundelImageUrl
		,@IdAppUserContext = a.IdAppUserContext
	FROM dbo.vw_AppUser_AppUserContexts a WITH (NOLOCK)
	LEFT JOIN dbo.AppUser_ProfileInfo b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE a.IdAppUser = @IdAppUser
	AND 1 = CASE WHEN a.ActiveContext = 1 THEN 1
				ELSE a.DefaultContext END

	---To get the Agent or Admin office name. 
	---The below code should be place before assigning Primary account to @IdAccount variable
	SELECT @OfficeName = AccountName
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup
		AND @RecordType <> 4

	------------------------------------------------------------------------------------------------
	-- Agent Address
	------------------------------------------------------------------------------------------------
	SELECT @AgentAddressHTML = CASE 
			WHEN dbo.[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount) = 82278
				THEN REPLACE(REPLACE(ISNULL(AccountAddress1 + ', <br/>', '') + ISNULL(NULLIF(AccountAddress2, '') + ', <br/>', '') + dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')) + dbo.udf_InitCap(ISNULL(c.AccountAddressState, '')) + ISNULL(AccountAddressZip + ',', ',') + '<br/>' + dbo.udf_InitCap(ISNULL(AccountAddressCountry, '')), ', ,', ','), ',.', '.')
			ELSE REPLACE(REPLACE(ISNULL(AccountAddress1 + ', <br/>', '') + ISNULL(NULLIF(AccountAddress2, '') + ', <br/>', '') + dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.AccountAddressState + ' ', '')) + ISNULL(AccountAddressZip, ''), ', ,', ','), ',.', '.')
			END
		,@AgentAddressStreet = REPLACE(ISNULL(AccountAddress1, '') + ISNULL(', ' + AccountAddress2 + ' ', ''), ',  ', '')
		,@AgentAddressCity = ISNULL(AccountAddressCity, '')
		,@AgentAddressState = ISNULL(AccountAddressState, '')
		,@AgentAddressZip = ISNULL(AccountAddressZip, '')
		,@AgentAddressCountry = ISNULL(AccountAddressCountry, '')
	FROM [dbo].[Cache_Accounts_LocationInfo] c WITH (NOLOCK)
	LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.AccountAddressState = Us.[state]
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @AgentAddressHTML = ''
	BEGIN
		SELECT @AgentAddressHTML = REPLACE(REPLACE(ISNULL(BrokerAddress1 + ', <br/>', '') + ISNULL(NULLIF(BrokerAddress2, '') + ', <br/>', '') + dbo.udf_InitCap(ISNULL(BrokerAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.BrokerAddressState + ' ', '')) + ISNULL(BrokerAddressZip, ''), ', ,', ','), ',.', '.')
			,@AgentAddressStreet = REPLACE(ISNULL(BrokerAddress1, '') + ISNULL(', ' + BrokerAddress2 + ' ', ''), ',  ', '')
			,@AgentAddressCity = ISNULL(BrokerAddressCity, '')
			,@AgentAddressState = ISNULL(BrokerAddressState, '')
			,@AgentAddressZip = ISNULL(BrokerAddressZip, '')
			,@AgentAddressCountry = ISNULL(BrokerAddressCountry, '')
		FROM [ext].[vw_Brokers_ManuallyEntered] c WITH (NOLOCK)
		LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.BrokerAddressState = Us.[state]
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
	END

	------------------------------------------------------------------------------------------------
	-- Get Additional Details
	------------------------------------------------------------------------------------------------
	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @TemplateHeaderLogo = TemplateHeaderLogo
		,@FeatureConfiguration = ISNULL(Configuration, '')
	FROM dbo.Configuration_Feature WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR IdAccount = 0
			)

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Region_Feature
			WHERE @AccountHierarchy LIKE AccountHierarchy + '%'
				AND ISNULL(TemplateHeaderLogo, '') <> ''
			)
	BEGIN
		SELECT @TemplateHeaderLogo = TemplateHeaderLogo
		FROM Configuration_Region_Feature
		WHERE @AccountHierarchy LIKE AccountHierarchy + '%'
	END

	SELECT @IdWebsite = a.IdWebsite
		,@ClientIdWebsite = a.ClientIdWebSite
		,@WebsiteURL = ISNULL(a.WebsiteUrl, '')
		,@AccountName = a.AccountName
		,@AccountPrimaryContactEmail = ISNULL(a.PrimaryContactEmail, 'crm@gabriels.net')
		,@AccountPrimaryContactPhone = ISNULL(ISNULL(a.PrimaryContactPhone1, a.PrimaryContactPhone2), '')
		,@AccountLogo = COALESCE(b.BrokerPhoto, a.AccountLogo, '')
		,@ListingsQueryAccountFilterType = ISNULL(cws.ListingsQueryAccountFilterType, 1)
		,@PrivateListingsQueryAccountFilterType = ISNULL(cws.PrivateListingsQueryAccountFilterType, 1)
		,@AgentOfficeAccountWebsiteUrl = a.LocalSiteURL
	FROM dbo.Cache_ParentAccounts a WITH (NOLOCK)
	LEFT JOIN dbo.Configuration_Feature b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN dbo.Configuration_Website_Settings cws WITH (NOLOCK) ON cws.IdWebsite = a.ClientIdWebSite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount

	--------------------------------------------------------------------------------------------------
	---- Agent Address
	--------------------------------------------------------------------------------------------------
	--SELECT @AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(AccountAddress1 + ',<br/>','')
	--											+ ISNULL(' '+AccountAddress2 + '<br/>','')
	--											+ dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ',''))
	--											+ ISNULL(Us.Abbreviation + ' ',ISNULL(c.AccountAddressState + ' ',''))
	--											+ ISNULL(AccountAddressZip,''),												
	--									', ,', ','),
	--									',.', '.'),' <br/>',''),
	--		@AgentAddressStreet = REPLACE(ISNULL(AccountAddress1,'') + ISNULL(', ' + AccountAddress2 + ' ',''),',  ',''),
	--		@AgentAddressCity = ISNULL(AccountAddressCity,''),
	--		@AgentAddressState = ISNULL(AccountAddressState,''),
	--		@AgentAddressZip = ISNULL(AccountAddressZip,''),
	--		@AgentAddressCountry = ISNULL(AccountAddressCountry,'')
	--FROM vw_Admin_Accounts_LocationInfo c
	--LEFT JOIN US_Abbreviations Us
	--	ON c.AccountAddressState = Us.[state]
	--WHERE IdAccountGroup = @IdAccountGroup
	--	AND IdAccount = @IdAccount
	SET @CRMEnvironment = dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment')

	IF @CRMEnvironment = 'Production' -- Production Specific Logic
	BEGIN
		------------------------------------------------------------------------------------------------
		-- Virtual Account Details
		------------------------------------------------------------------------------------------------
		IF @RecordType = 4
			AND @IdWebsite = 180
		BEGIN
			SET @AccountName = 'Sotheby''s International Realty'
			SET @AccountPrimaryContactEmail = 'marketing@sothebysrealty.com'
			SET @AccountPrimaryContactPhone = '+1 866.899.4747'
			SET @AgentProfile = 
				'Founded in 1976 to provide independent brokerages with a powerful marketing and referral program for luxury listings, the Sotheby?s International Realty network was designed to connect the finest independent real estate companies to the most prestigious clientele in the world. Sotheby?s International Realty Affiliates LLC is a subsidiary of Realogy Holdings Corp. (NYSE: RLGY), a global leader in real estate franchising and provider of real estate brokerage, relocation and settlement services. In February 2004, Realogy entered into a long-term strategic alliance with Sotheby?s, the operator of the auction house. The agreement provided for the licensing of the Sotheby?s International Realty name and the development of a full franchise system. Affiliations in the system are granted only to brokerages and individuals meeting strict qualifications. Sotheby?s International Realty Affiliates LLC supports its affiliates with a host of operational, marketing, recruiting, educational and business development resources. Franchise affiliates also benefit from an association with the venerable Sotheby?s auction house, established in 1744.'
			SET @IdDripProcessPreference = 20 -- New Drip Mode, Use App User Context
			SET @AgentAddressHTML = '38 E 61st St, <br/>New York, NY 10065 USA'
			SET @AgentAddressStreet = '38 E 61st St'
			SET @AgentAddressCity = 'New York'
			SET @AgentAddressState = 'NY'
			SET @AgentAddressZip = '10065'
			SET @AgentAddressCountry = 'USA'
			SET @WebsiteURL = 'www.sothebysrealty.com'
			SET @AccountLogo = 'https://s3.amazonaws.com/xcelerate-us/assets/sircorp.jpg'
		END

		IF @IdWebsite = 434
		BEGIN
			SET @AccountName = 'Xcelerate CRM'
			SET @AccountPrimaryContactEmail = 'gts.xcelerate@gmail.com'
			SET @AccountPrimaryContactPhone = '+1 212.741.0700'
			SET @AgentProfile = 'Xcelerate is a complete real estate CRM, lead control and marketing platform that enables real estate brokers to convert real estate leads into sales and build long-term customer relationships with on-the-go, easy to use tools ? lead aggregation, lead routing, listing emails campaigns, marketing tools, contact management.'
			SET @IdDripProcessPreference = 20 -- New Drip Mode, Use App User Context
			SET @AgentAddressHTML = '9 East 40th St, <br/>New York, NY 10037 USA'
			SET @AgentAddressStreet = '9 East 40th St'
			SET @AgentAddressCity = 'New York'
			SET @AgentAddressState = 'NY'
			SET @AgentAddressZip = '10037'
			SET @AgentAddressCountry = 'USA'
			SET @WebsiteURL = 'www.gabriels.net'
		END

		------------------------------------------------------------------------------------------------
		-- Demo Account Detail
		------------------------------------------------------------------------------------------------
		IF @IdWebsite = 493
		BEGIN
			SET @AccountName = 'Xcelerate Realty'
			SET @AccountPrimaryContactEmail = 'info@xceleraterealty.com'
			SET @AccountPrimaryContactPhone = '+1 212.741.0700'
			SET @AgentProfile = 'Founded in 1976 to provide independent brokerages with a powerful marketing and referral program for luxury listings, Xcelerate Realty was designed to connect the finest independent real estate companies to the most prestigious clientele in the world.'
			SET @IdDripProcessPreference = 20 -- New Drip Mode, Use App User Context
			SET @AgentAddressHTML = '9 East 40th St, <br/>New York, NY 10037 USA'
			SET @AgentAddressStreet = '9 East 40th St'
			SET @AgentAddressCity = 'New York'
			SET @AgentAddressState = 'NY'
			SET @AgentAddressZip = '10037'
			SET @AgentAddressCountry = 'USA'
			SET @WebsiteURL = 'www.gabriels.net'
		END

		------------------------------------------------------------------------------------------------
		-- Mauritius Account Detail
		------------------------------------------------------------------------------------------------
		IF @IdWebsite = 487
		BEGIN
			SET @AccountPrimaryContactEmail = 'info@sir.mu'
			SET @IdDripProcessPreference = 20 -- New Drip Mode, Use App User Context
			SET @AgentProfile = 'Mauritius Sotheby''s International Realty focus on the sale and rental of quality and luxury properties in Mauritius for both local and international buyers. Our 15 years of experience on Luxury Golf, Marina and Lifestyle properties have earned us a reputation as skilled property consultants with an effective hands-on and attentive attention to our clients'' requirements.'
		END

		------------------------------------------------------------------------------------------------
		-- Terrace SIR Account Detail
		------------------------------------------------------------------------------------------------
		IF @IdWebsite = 243
		BEGIN
			SET @AccountName = ' Terrace Sothebys International Realty'
			SET @AccountPrimaryContactEmail = 'marketing@terracesothebysrealty.com'
			SET @IdDripProcessPreference = 20 -- New Drip Mode, Use App User Context
		END

		IF @IdWebsite = 288
		BEGIN
			SET @DeduplicationPolicy = 20 -- Deduplication based on Email / IdAgent
		END
				------Kuper SIR Morgan Leach Photo Update
				--IF @IdAppuser=2024
				--SET @AccountLogo=@ProfileImageUrl
	END

	------------------------------------------------------------------------------------------------
	-- Return User
	------------------------------------------------------------------------------------------------
	IF @IdRecord IS NOT NULL
	BEGIN
		--Agent Level User
		IF @RecordType = 2
		BEGIN
			SELECT IdAccount = @IdAccount
				,a.IdAccountGroup
				,a.IdAgent
				,AgentName = LTRIM(RTRIM(ISNULL(a.AgentNameFirst, '') + ' ' + ISNULL(a.AgentNameLast, '')))
				,AgentNameFirst = a.AgentNameFirst
				,AgentNameLast = a.AgentNameLast
				,FirstName = @FirstName
				,LastName = @LastName
				,AgentEmail = CASE 
					WHEN ISNULL(b.ContactEmail, '') = ''
						THEN a.AgentEmail
					ELSE b.ContactEmail
					END
				,AgentPhoto = CASE 
					WHEN @IdWebsite = 470
						AND ISNULL(@ProfileImageUrl, '') <> ''
						THEN @ProfileImageUrl
					ELSE ISNULL(a.AgentPhoto, '')
					END
				,a.AgentPhonePrimary
				,a.AgentPhoneOffice
				,AgentPhoneMobile = CASE 
					WHEN ISNULL(b.ContactMobile, '') = ''
						THEN a.AgentPhoneMobile
					ELSE b.ContactMobile
					END
				,AgentAddress = REPLACE(@AgentAddressHTML, '<br/>', '')
				,AgentAddressStreet = @AgentAddressStreet
				,AgentAddressCity = @AgentAddressCity
				,AgentAddressState = @AgentAddressState
				,AgentAddressZip = @AgentAddressZip
				,AgentAddressCountry = @AgentAddressCountry
				,AgentUrl = CASE 
					WHEN dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount) IN (
							887
							,517
							,689
							,3001
							,83246
							,4033
							)
						AND (
							B.ContactWebsite LIKE 'http://%'
							OR B.ContactWebsite LIKE 'www.%'
							OR B.ContactWebsite LIKE 'https://%'
							)
						THEN B.ContactWebsite
					WHEN a.Agenturl NOT LIKE 'http%'
						AND ISNULL(a.Agenturl, '') <> ''
						THEN 'http://' + a.Agenturl + '.' + SUBSTRING(ISNULL(CW.WebsiteURL, ''), 5, LEN(ISNULL(CW.WebsiteURL, '')))
					WHEN a.Agenturl IS NULL
						THEN 'http://' + ISNULL(CW.WebsiteURL, '') + '/' + 'eng' + '/' + 'associate' + '/' + Convert(VARCHAR(10), (
									CASE 
										WHEN a.IdWebsite IN (
												288
												,395
												,398
												,397
												)
											THEN 561
										ELSE a.IdWebsite
										END
									)) + '-a-' + a.IdAgent + '/'
					ELSE a.Agenturl
					END
				,a.AgentProfile
				,a.AgentTitle
				,AgentDesignation = CASE 
					WHEN a.IdAccount = 724
						AND a.IdAccountGroup = 10 -- Special Logic for Soleil SIR (https://workflow.gabriels.net/browse/SIRSOLEIL-122)
						THEN (
								CASE 
									WHEN a.IdAgent = '724-4007652'
										THEN 'Managing Broker/Owner'
									ELSE 'REALTOR Associate'
									END
								)
					ELSE a.AgentDesignation
					END
				,BrokerName = CASE 
					WHEN a.IdAccountGroup = 514
						THEN 'Berkshire Hathaway HomeServices New Jersey Properties'
					ELSE @AccountName
					END
				,TemplateHeaderLogo = @TemplateHeaderLogo
				,TemplateHeaderLogoDark = REPLACE(@TemplateHeaderLogo, 'bright', 'dark')
				,IdWebsite = @IdWebsite
				,WebsiteURL = CASE 
					WHEN ISNULL(b.ContactWebsite, '') = ''
						OR @IdWebsite = 279
						THEN @WebsiteURL
					ELSE b.ContactWebsite
					END
				,FacebookUrl = @FacebookUrl
				,TwitterUrl = @TwitterUrl
				,LinkedInUrl = @LinkedInUrl
				,InstagramUrl = @InstagramUrl
				,ReplyToEmail = ISNULL(@ReplyToEmail, '')
				,IdDripProcessPreference = @IdDripProcessPreference
				,AgentAddressHTML = CASE 
					WHEN (@IdWebsite = 546)
						THEN ISNULL(a.AgentDesignation + ' <br/>', '') + @AgentAddressHTML
					ELSE @AgentAddressHTML
					END
				,ZillowProfileUrl = ISNULL(c.ProfileUrl, '')
				,ZillowRecentSaleCount = ISNULL(c.RecentSaleCount, 0)
				,ZillowReviewCount = ISNULL(c.ReviewCount, 0)
				,ZillowAvgRating = ISNULL(c.AvgRating, 0)
				,OfficeName = ISNULL(@OfficeName, '')
				,DeduplicationPolicy = @DeduplicationPolicy
				,RealtorProfileUrl = ISNULL(@RealtorProfileUrl, '')
				,AgentTextCode = ISNULL(LS.AgentTextCode, '')
				,AgentDownloadUrl = ISNULL(LS.AgentDownloadUrl, '')
				,ProfileImageUrl = CASE 
					WHEN ISNULL(@ProfileImageUrl, '') = ''
						THEN a.AgentPhoto
					ELSE @ProfileImageUrl
					END
				,AgentDecodeSpokenLanguages = ca.AgentDecodeSpokenLanguages
				,MobileAppCode = ISNULL(AD.MobileAppCode, '')
				,FeatureConfiguration = @FeatureConfiguration
				/*						AgentFromEmail			= CASE WHEN a.IdWebsite=288 THEN
													CASE WHEN b.ContactEmail LIKE '%@deckerbullocksir.com' THEN b.ContactEmail 
													ELSE 'marketing@deckerbullocksir.com' END
												ELSE '' END*/
				,BrokerPhone = CASE 
					WHEN ISNULL(ca.PrimaryContactPhone1, '') <> ''
						THEN ca.PrimaryContactPhone1
					ELSE ca.AgentPhoneOffice
					END
				,BrokerEmail = ca.PrimaryContactEmail
				,BrokerOfficeName = d.WebsiteURL
				,IdAppUser = b.IdAppUser
				,MarketReport = CASE 
					WHEN @IdAccountGroup = 10
						AND @IdAccount = 83246
						AND a.AgentUrl LIKE 'http://%'
						THEN a.AgentUrl + '/eng/market-report'
					WHEN @IdAccountGroup = 10
						AND @IdAccount = 83246
						AND a.AgentUrl NOT LIKE 'http://%'
						AND ISNULL(a.AgentUrl, '') <> ''
						THEN 'http://' + a.AgentUrl + '.goldengatesir.com/eng/market-report'
					ELSE ''
					END
				,ListingsQueryAccountFilterType = @ListingsQueryAccountFilterType
				,PrivateListingsQueryAccountFilterType = @PrivateListingsQueryAccountFilterType
				,AgentOfficeAccountWebsiteUrl = d.LocalSiteURL
				,TeamName = ISNULL(a.TeamName, '')
				,AgentPhoneBroker = a.AgentPhoneBroker
				,ProfileRoundelImageUrl = CASE 
					WHEN ISNULL(@ProfileRoundelImageUrl, '') <> ''
						THEN @ProfileRoundelImageUrl
					ELSE CASE 
							WHEN ISNULL(@ProfileImageUrl, '') = ''
								THEN a.AgentPhoto
							ELSE @ProfileImageUrl
							END
					END
				,IdAppUserContext  = @IdAppUserContext
			FROM dbo.Cache_Agent a WITH (NOLOCK)
			INNER JOIN AppUser b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
				AND a.IdAccountGroup = b.IdAccountGroup
				AND a.IdAgent = b.IdRecord
			LEFT JOIN dbo.Cache_ZillowReview c WITH (NOLOCK) ON b.IdAppUser = c.IdAppUser
			LEFT JOIN dbo.vw_CMS_WebsiteURLsPerId CW WITH (NOLOCK) ON a.IdWebsite = CW.IdWebsite
				AND CW.IsDefault = 1
			LEFT JOIN dbo.AgentDesignation LS WITH (NOLOCK) ---------For List SIR https://workflow.gabriels.net/browse/SIRLIST-406
				ON a.IdAgent = LS.IdAgent
			INNER JOIN dbo.Cache_Agent_ContactInfo ca WITH (NOLOCK) ON a.IdAgent = ca.IdAgent
				AND a.IdWebsite = ca.IdWebsite
			LEFT JOIN [dbo].AgentDesignation AD ON a.IdAgent = AD.IdAgent
			INNER JOIN dbo.Cache_ParentAccounts d WITH (NOLOCK) ON a.IdAccount = d.IdAccount
				AND a.IdAccountGroup = d.IdAccountGroup
			WHERE a.IdAgent = @IdRecord
				AND (
					(a.IdWebsite = @IdWebsite)
					OR (a.IdWebsite = @ClientIdWebSite)
					)
				AND a.IdWebsite <> 180
				AND b.Active = 'Y'
				AND b.IdAppUser = @IdAppUser
		END
				--Broker-Level & Virtual Users
		ELSE
		BEGIN
			SELECT IdAccount = @IdAccount
				,IdAccountGroup = @IdAccountGroup
				,IdAgent = NULL
				,AgentName = @AccountName
				,FirstName = @FirstName
				,LastName = @LastName
				,AgentEmail = @AccountPrimaryContactEmail
				,AgentPhoto = @AccountLogo
				,AgentPhonePrimary = CASE 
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
				,AgentPhoneOffice = @AccountPrimaryContactPhone
				,AgentPhoneMobile = CASE 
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
				,AgentAddress = REPLACE(@AgentAddressHTML, '<br/>', '')
				,AgentAddressStreet = @AgentAddressStreet
				,AgentAddressCity = @AgentAddressCity
				,AgentAddressState = @AgentAddressState
				,AgentAddressZip = @AgentAddressZip
				,AgentAddressCountry = @AgentAddressCountry
				,AgentProfile = @AgentProfile
				,BrokerName = CASE 
					WHEN @IdAccountGroup = 514
						THEN 'Berkshire Hathaway HomeServices New Jersey Properties'
					ELSE @AccountName
					END
				,TemplateHeaderLogo = @TemplateHeaderLogo
				,TemplateHeaderLogoDark = REPLACE(@TemplateHeaderLogo, 'bright', 'dark')
				,AgentUrl = @WebsiteURL
				,IdWebsite = @IdWebsite
				,WebsiteURL = @WebsiteURL
				,FacebookUrl = @FacebookUrl
				,TwitterUrl = @TwitterUrl
				,LinkedInUrl = @LinkedInUrl
				,InstagramUrl = @InstagramUrl
				,ReplyToEmail = ISNULL(@ReplyToEmail, '')
				,IdDripProcessPreference = @IdDripProcessPreference
				,AgentAddressHTML = @AgentAddressHTML
				,OfficeName = ISNULL(@OfficeName, '')
				,DeduplicationPolicy = @DeduplicationPolicy
				,RealtorProfileUrl = ISNULL(@RealtorProfileUrl, '')
				,ProfileImageUrl = CASE 
					WHEN ISNULL(@ProfileImageUrl, '') = ''
						THEN @AccountLogo
					ELSE @ProfileImageUrl
					END
				,FeatureConfiguration = @FeatureConfiguration
				,IdAppUser = @IdAppuser
				,BrokerPhone = @AccountPrimaryContactPhone
				,BrokerEmail = @AccountPrimaryContactEmail
				,BrokerOfficeName = @WebsiteURL
				,ListingsQueryAccountFilterType = @ListingsQueryAccountFilterType
				,PrivateListingsQueryAccountFilterType = @PrivateListingsQueryAccountFilterType
				,AgentOfficeAccountWebsiteUrl = @AgentOfficeAccountWebsiteUrl
				,TeamName = ''
				,ProfileRoundelImageUrl = CASE 
					WHEN ISNULL(@ProfileRoundelImageUrl, '') <> ''
						THEN @ProfileRoundelImageUrl
					ELSE CASE 
							WHEN ISNULL(@ProfileImageUrl, '') = ''
								THEN @AccountLogo
							ELSE @ProfileImageUrl
							END
					END
				,IdAppUserContext  = @IdAppUserContext
		END
	END
ENDUSE [CRM]
GO
/****** Object:  StoredProcedure [dbo].[usp_Utility_GetAgentByIdAppUser]    Script Date: 10/7/2020 5:55:11 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[usp_Utility_GetAgentByIdAppUser] @IdAppUser INT
AS
BEGIN
	------------------------------------------------------------------------------------------------
	-- Temporary Variables
	------------------------------------------------------------------------------------------------
	DECLARE @CRMEnvironment VARCHAR(200)
		,@IdRecord VARCHAR(50)
		,@IdAccount INT
		,@IdAccountGroup INT
		,@RecordType INT
		,@IdWebsite INT
		,@ClientIdWebsite INT
		,@WebsiteURL VARCHAR(500)
		,@TemplateHeaderLogo VARCHAR(500)
		,@FacebookUrl VARCHAR(500)
		,@TwitterUrl VARCHAR(500)
		,@InstagramUrl VARCHAR(500)
		,@LinkedInUrl VARCHAR(500)
		,@AccountName VARCHAR(500)
		,@AccountLogo VARCHAR(2000)
		,@AccountPrimaryContactEmail VARCHAR(500)
		,@AccountPrimaryContactPhone VARCHAR(100)
		,@ReplyToEmail VARCHAR(500)
		,@AgentProfile VARCHAR(MAX) = ''
		,@AgentAddressHTML VARCHAR(MAX) = ''
		,@AgentAddressStreet VARCHAR(MAX) = ''
		,@AgentAddressCity VARCHAR(MAX) = ''
		,@AgentAddressState VARCHAR(MAX) = ''
		,@AgentAddressZip VARCHAR(10) = ''
		,@AgentAddressCountry VARCHAR(200) = ''
		,@IdDripProcessPreference INT = 10
		,@OfficeName VARCHAR(500)
		,@DeduplicationPolicy INT = 10
		,-- Deduplication based on Email only
		@RealtorProfileUrl VARCHAR(500)
		,@ProfileImageUrl VARCHAR(MAX)
		,@FeatureConfiguration VARCHAR(MAX)
		,@FirstName VARCHAR(200)
		,@LastName VARCHAR(200)
		,@ListingsQueryAccountFilterType INT
		,@AgentOfficeAccountWebsiteUrl NVARCHAR(300)
		,@AccountHierarchy NVARCHAR(500)
		,@PrivateListingsQueryAccountFilterType INT
		,@ProfileRoundelImageUrl VARCHAR(MAX)
		,@IdAppUserContext  INT

	------------------------------------------------------------------------------------------------
	-- Get User
	------------------------------------------------------------------------------------------------
	SELECT @IdRecord = IdAgent
		,@IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@RecordType = RecordType
		,@FacebookUrl = FacebookUrl
		,@TwitterUrl = TwitterUrl
		,@LinkedInUrl = LinkedInUrl
		,@InstagramUrl = InstagramUrl
		,@ReplyToEmail = ReplyToEmail
		,@RealtorProfileUrl = ISNULL(RealtorProfileUrl, '')
		,@ProfileImageUrl = ISNULL(ProfileImageUrl, '')
		,@FirstName = FirstName
		,@LastName = LastName
		,@AccountHierarchy = AccountHierarchy
		,@ProfileRoundelImageUrl = b.ProfileRoundelImageUrl
		,@IdAppUserContext = a.IdAppUserContext
	FROM dbo.vw_AppUser_AppUserContexts a WITH (NOLOCK)
	LEFT JOIN dbo.AppUser_ProfileInfo b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE a.IdAppUser = @IdAppUser
	AND 1 = CASE WHEN a.ActiveContext = 1 THEN 1
				ELSE a.DefaultContext END

	---To get the Agent or Admin office name. 
	---The below code should be place before assigning Primary account to @IdAccount variable
	SELECT @OfficeName = AccountName
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup
		AND @RecordType <> 4

	------------------------------------------------------------------------------------------------
	-- Agent Address
	------------------------------------------------------------------------------------------------
	SELECT @AgentAddressHTML = CASE 
			WHEN dbo.[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount) = 82278
				THEN REPLACE(REPLACE(ISNULL(AccountAddress1 + ', <br/>', '') + ISNULL(NULLIF(AccountAddress2, '') + ', <br/>', '') + dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')) + dbo.udf_InitCap(ISNULL(c.AccountAddressState, '')) + ISNULL(AccountAddressZip + ',', ',') + '<br/>' + dbo.udf_InitCap(ISNULL(AccountAddressCountry, '')), ', ,', ','), ',.', '.')
			ELSE REPLACE(REPLACE(ISNULL(AccountAddress1 + ', <br/>', '') + ISNULL(NULLIF(AccountAddress2, '') + ', <br/>', '') + dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.AccountAddressState + ' ', '')) + ISNULL(AccountAddressZip, ''), ', ,', ','), ',.', '.')
			END
		,@AgentAddressStreet = REPLACE(ISNULL(AccountAddress1, '') + ISNULL(', ' + AccountAddress2 + ' ', ''), ',  ', '')
		,@AgentAddressCity = ISNULL(AccountAddressCity, '')
		,@AgentAddressState = ISNULL(AccountAddressState, '')
		,@AgentAddressZip = ISNULL(AccountAddressZip, '')
		,@AgentAddressCountry = ISNULL(AccountAddressCountry, '')
	FROM [dbo].[Cache_Accounts_LocationInfo] c WITH (NOLOCK)
	LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.AccountAddressState = Us.[state]
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF @AgentAddressHTML = ''
	BEGIN
		SELECT @AgentAddressHTML = REPLACE(REPLACE(ISNULL(BrokerAddress1 + ', <br/>', '') + ISNULL(NULLIF(BrokerAddress2, '') + ', <br/>', '') + dbo.udf_InitCap(ISNULL(BrokerAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.BrokerAddressState + ' ', '')) + ISNULL(BrokerAddressZip, ''), ', ,', ','), ',.', '.')
			,@AgentAddressStreet = REPLACE(ISNULL(BrokerAddress1, '') + ISNULL(', ' + BrokerAddress2 + ' ', ''), ',  ', '')
			,@AgentAddressCity = ISNULL(BrokerAddressCity, '')
			,@AgentAddressState = ISNULL(BrokerAddressState, '')
			,@AgentAddressZip = ISNULL(BrokerAddressZip, '')
			,@AgentAddressCountry = ISNULL(BrokerAddressCountry, '')
		FROM [ext].[vw_Brokers_ManuallyEntered] c WITH (NOLOCK)
		LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.BrokerAddressState = Us.[state]
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
	END

	------------------------------------------------------------------------------------------------
	-- Get Additional Details
	------------------------------------------------------------------------------------------------
	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @TemplateHeaderLogo = TemplateHeaderLogo
		,@FeatureConfiguration = ISNULL(Configuration, '')
	FROM dbo.Configuration_Feature WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = @IdAccount
			OR IdAccount = 0
			)

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Region_Feature
			WHERE @AccountHierarchy LIKE AccountHierarchy + '%'
				AND ISNULL(TemplateHeaderLogo, '') <> ''
			)
	BEGIN
		SELECT @TemplateHeaderLogo = TemplateHeaderLogo
		FROM Configuration_Region_Feature
		WHERE @AccountHierarchy LIKE AccountHierarchy + '%'
	END

	SELECT @IdWebsite = a.IdWebsite
		,@ClientIdWebsite = a.ClientIdWebSite
		,@WebsiteURL = ISNULL(a.WebsiteUrl, '')
		,@AccountName = a.AccountName
		,@AccountPrimaryContactEmail = ISNULL(a.PrimaryContactEmail, 'crm@gabriels.net')
		,@AccountPrimaryContactPhone = ISNULL(ISNULL(a.PrimaryContactPhone1, a.PrimaryContactPhone2), '')
		,@AccountLogo = COALESCE(b.BrokerPhoto, a.AccountLogo, '')
		,@ListingsQueryAccountFilterType = ISNULL(cws.ListingsQueryAccountFilterType, 1)
		,@PrivateListingsQueryAccountFilterType = ISNULL(cws.PrivateListingsQueryAccountFilterType, 1)
		,@AgentOfficeAccountWebsiteUrl = a.LocalSiteURL
	FROM dbo.Cache_ParentAccounts a WITH (NOLOCK)
	LEFT JOIN dbo.Configuration_Feature b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN dbo.Configuration_Website_Settings cws WITH (NOLOCK) ON cws.IdWebsite = a.ClientIdWebSite
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount

	--------------------------------------------------------------------------------------------------
	---- Agent Address
	--------------------------------------------------------------------------------------------------
	--SELECT @AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(AccountAddress1 + ',<br/>','')
	--											+ ISNULL(' '+AccountAddress2 + '<br/>','')
	--											+ dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ',''))
	--											+ ISNULL(Us.Abbreviation + ' ',ISNULL(c.AccountAddressState + ' ',''))
	--											+ ISNULL(AccountAddressZip,''),												
	--									', ,', ','),
	--									',.', '.'),' <br/>',''),
	--		@AgentAddressStreet = REPLACE(ISNULL(AccountAddress1,'') + ISNULL(', ' + AccountAddress2 + ' ',''),',  ',''),
	--		@AgentAddressCity = ISNULL(AccountAddressCity,''),
	--		@AgentAddressState = ISNULL(AccountAddressState,''),
	--		@AgentAddressZip = ISNULL(AccountAddressZip,''),
	--		@AgentAddressCountry = ISNULL(AccountAddressCountry,'')
	--FROM vw_Admin_Accounts_LocationInfo c
	--LEFT JOIN US_Abbreviations Us
	--	ON c.AccountAddressState = Us.[state]
	--WHERE IdAccountGroup = @IdAccountGroup
	--	AND IdAccount = @IdAccount
	SET @CRMEnvironment = dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment')

	IF @CRMEnvironment = 'Production' -- Production Specific Logic
	BEGIN
		------------------------------------------------------------------------------------------------
		-- Virtual Account Details
		------------------------------------------------------------------------------------------------
		IF @RecordType = 4
			AND @IdWebsite = 180
		BEGIN
			SET @AccountName = 'Sotheby''s International Realty'
			SET @AccountPrimaryContactEmail = 'marketing@sothebysrealty.com'
			SET @AccountPrimaryContactPhone = '+1 866.899.4747'
			SET @AgentProfile = 
				'Founded in 1976 to provide independent brokerages with a powerful marketing and referral program for luxury listings, the Sotheby?s International Realty network was designed to connect the finest independent real estate companies to the most prestigious clientele in the world. Sotheby?s International Realty Affiliates LLC is a subsidiary of Realogy Holdings Corp. (NYSE: RLGY), a global leader in real estate franchising and provider of real estate brokerage, relocation and settlement services. In February 2004, Realogy entered into a long-term strategic alliance with Sotheby?s, the operator of the auction house. The agreement provided for the licensing of the Sotheby?s International Realty name and the development of a full franchise system. Affiliations in the system are granted only to brokerages and individuals meeting strict qualifications. Sotheby?s International Realty Affiliates LLC supports its affiliates with a host of operational, marketing, recruiting, educational and business development resources. Franchise affiliates also benefit from an association with the venerable Sotheby?s auction house, established in 1744.'
			SET @IdDripProcessPreference = 20 -- New Drip Mode, Use App User Context
			SET @AgentAddressHTML = '38 E 61st St, <br/>New York, NY 10065 USA'
			SET @AgentAddressStreet = '38 E 61st St'
			SET @AgentAddressCity = 'New York'
			SET @AgentAddressState = 'NY'
			SET @AgentAddressZip = '10065'
			SET @AgentAddressCountry = 'USA'
			SET @WebsiteURL = 'www.sothebysrealty.com'
			SET @AccountLogo = 'https://s3.amazonaws.com/xcelerate-us/assets/sircorp.jpg'
		END

		IF @IdWebsite = 434
		BEGIN
			SET @AccountName = 'Xcelerate CRM'
			SET @AccountPrimaryContactEmail = 'gts.xcelerate@gmail.com'
			SET @AccountPrimaryContactPhone = '+1 212.741.0700'
			SET @AgentProfile = 'Xcelerate is a complete real estate CRM, lead control and marketing platform that enables real estate brokers to convert real estate leads into sales and build long-term customer relationships with on-the-go, easy to use tools ? lead aggregation, lead routing, listing emails campaigns, marketing tools, contact management.'
			SET @IdDripProcessPreference = 20 -- New Drip Mode, Use App User Context
			SET @AgentAddressHTML = '9 East 40th St, <br/>New York, NY 10037 USA'
			SET @AgentAddressStreet = '9 East 40th St'
			SET @AgentAddressCity = 'New York'
			SET @AgentAddressState = 'NY'
			SET @AgentAddressZip = '10037'
			SET @AgentAddressCountry = 'USA'
			SET @WebsiteURL = 'www.gabriels.net'
		END

		------------------------------------------------------------------------------------------------
		-- Demo Account Detail
		------------------------------------------------------------------------------------------------
		IF @IdWebsite = 493
		BEGIN
			SET @AccountName = 'Xcelerate Realty'
			SET @AccountPrimaryContactEmail = 'info@xceleraterealty.com'
			SET @AccountPrimaryContactPhone = '+1 212.741.0700'
			SET @AgentProfile = 'Founded in 1976 to provide independent brokerages with a powerful marketing and referral program for luxury listings, Xcelerate Realty was designed to connect the finest independent real estate companies to the most prestigious clientele in the world.'
			SET @IdDripProcessPreference = 20 -- New Drip Mode, Use App User Context
			SET @AgentAddressHTML = '9 East 40th St, <br/>New York, NY 10037 USA'
			SET @AgentAddressStreet = '9 East 40th St'
			SET @AgentAddressCity = 'New York'
			SET @AgentAddressState = 'NY'
			SET @AgentAddressZip = '10037'
			SET @AgentAddressCountry = 'USA'
			SET @WebsiteURL = 'www.gabriels.net'
		END

		------------------------------------------------------------------------------------------------
		-- Mauritius Account Detail
		------------------------------------------------------------------------------------------------
		IF @IdWebsite = 487
		BEGIN
			SET @AccountPrimaryContactEmail = 'info@sir.mu'
			SET @IdDripProcessPreference = 20 -- New Drip Mode, Use App User Context
			SET @AgentProfile = 'Mauritius Sotheby''s International Realty focus on the sale and rental of quality and luxury properties in Mauritius for both local and international buyers. Our 15 years of experience on Luxury Golf, Marina and Lifestyle properties have earned us a reputation as skilled property consultants with an effective hands-on and attentive attention to our clients'' requirements.'
		END

		------------------------------------------------------------------------------------------------
		-- Terrace SIR Account Detail
		------------------------------------------------------------------------------------------------
		IF @IdWebsite = 243
		BEGIN
			SET @AccountName = ' Terrace Sothebys International Realty'
			SET @AccountPrimaryContactEmail = 'marketing@terracesothebysrealty.com'
			SET @IdDripProcessPreference = 20 -- New Drip Mode, Use App User Context
		END

		IF @IdWebsite = 288
		BEGIN
			SET @DeduplicationPolicy = 20 -- Deduplication based on Email / IdAgent
		END
				------Kuper SIR Morgan Leach Photo Update
				--IF @IdAppuser=2024
				--SET @AccountLogo=@ProfileImageUrl
	END

	------------------------------------------------------------------------------------------------
	-- Return User
	------------------------------------------------------------------------------------------------
	IF @IdRecord IS NOT NULL
	BEGIN
		--Agent Level User
		IF @RecordType = 2
		BEGIN
			SELECT IdAccount = @IdAccount
				,a.IdAccountGroup
				,a.IdAgent
				,AgentName = LTRIM(RTRIM(ISNULL(a.AgentNameFirst, '') + ' ' + ISNULL(a.AgentNameLast, '')))
				,AgentNameFirst = a.AgentNameFirst
				,AgentNameLast = a.AgentNameLast
				,FirstName = @FirstName
				,LastName = @LastName
				,AgentEmail = CASE 
					WHEN ISNULL(b.ContactEmail, '') = ''
						THEN a.AgentEmail
					ELSE b.ContactEmail
					END
				,AgentPhoto = CASE 
					WHEN @IdWebsite = 470
						AND ISNULL(@ProfileImageUrl, '') <> ''
						THEN @ProfileImageUrl
					ELSE ISNULL(a.AgentPhoto, '')
					END
				,a.AgentPhonePrimary
				,a.AgentPhoneOffice
				,AgentPhoneMobile = CASE 
					WHEN ISNULL(b.ContactMobile, '') = ''
						THEN a.AgentPhoneMobile
					ELSE b.ContactMobile
					END
				,AgentAddress = REPLACE(@AgentAddressHTML, '<br/>', '')
				,AgentAddressStreet = @AgentAddressStreet
				,AgentAddressCity = @AgentAddressCity
				,AgentAddressState = @AgentAddressState
				,AgentAddressZip = @AgentAddressZip
				,AgentAddressCountry = @AgentAddressCountry
				,AgentUrl = CASE 
					WHEN dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount) IN (
							887
							,517
							,689
							,3001
							,83246
							,4033
							)
						AND (
							B.ContactWebsite LIKE 'http://%'
							OR B.ContactWebsite LIKE 'www.%'
							OR B.ContactWebsite LIKE 'https://%'
							)
						THEN B.ContactWebsite
					WHEN a.Agenturl NOT LIKE 'http%'
						AND ISNULL(a.Agenturl, '') <> ''
						THEN 'http://' + a.Agenturl + '.' + SUBSTRING(ISNULL(CW.WebsiteURL, ''), 5, LEN(ISNULL(CW.WebsiteURL, '')))
					WHEN a.Agenturl IS NULL
						THEN 'http://' + ISNULL(CW.WebsiteURL, '') + '/' + 'eng' + '/' + 'associate' + '/' + Convert(VARCHAR(10), (
									CASE 
										WHEN a.IdWebsite IN (
												288
												,395
												,398
												,397
												)
											THEN 561
										ELSE a.IdWebsite
										END
									)) + '-a-' + a.IdAgent + '/'
					ELSE a.Agenturl
					END
				,a.AgentProfile
				,a.AgentTitle
				,AgentDesignation = CASE 
					WHEN a.IdAccount = 724
						AND a.IdAccountGroup = 10 -- Special Logic for Soleil SIR (https://workflow.gabriels.net/browse/SIRSOLEIL-122)
						THEN (
								CASE 
									WHEN a.IdAgent = '724-4007652'
										THEN 'Managing Broker/Owner'
									ELSE 'REALTOR Associate'
									END
								)
					ELSE a.AgentDesignation
					END
				,BrokerName = CASE 
					WHEN a.IdAccountGroup = 514
						THEN 'Berkshire Hathaway HomeServices New Jersey Properties'
					ELSE @AccountName
					END
				,TemplateHeaderLogo = @TemplateHeaderLogo
				,TemplateHeaderLogoDark = REPLACE(@TemplateHeaderLogo, 'bright', 'dark')
				,IdWebsite = @IdWebsite
				,WebsiteURL = CASE 
					WHEN ISNULL(b.ContactWebsite, '') = ''
						OR @IdWebsite = 279
						THEN @WebsiteURL
					ELSE b.ContactWebsite
					END
				,FacebookUrl = @FacebookUrl
				,TwitterUrl = @TwitterUrl
				,LinkedInUrl = @LinkedInUrl
				,InstagramUrl = @InstagramUrl
				,ReplyToEmail = ISNULL(@ReplyToEmail, '')
				,IdDripProcessPreference = @IdDripProcessPreference
				,AgentAddressHTML = CASE 
					WHEN (@IdWebsite = 546)
						THEN ISNULL(a.AgentDesignation + ' <br/>', '') + @AgentAddressHTML
					ELSE @AgentAddressHTML
					END
				,ZillowProfileUrl = ISNULL(c.ProfileUrl, '')
				,ZillowRecentSaleCount = ISNULL(c.RecentSaleCount, 0)
				,ZillowReviewCount = ISNULL(c.ReviewCount, 0)
				,ZillowAvgRating = ISNULL(c.AvgRating, 0)
				,OfficeName = ISNULL(@OfficeName, '')
				,DeduplicationPolicy = @DeduplicationPolicy
				,RealtorProfileUrl = ISNULL(@RealtorProfileUrl, '')
				,AgentTextCode = ISNULL(LS.AgentTextCode, '')
				,AgentDownloadUrl = ISNULL(LS.AgentDownloadUrl, '')
				,ProfileImageUrl = CASE 
					WHEN ISNULL(@ProfileImageUrl, '') = ''
						THEN a.AgentPhoto
					ELSE @ProfileImageUrl
					END
				,AgentDecodeSpokenLanguages = ca.AgentDecodeSpokenLanguages
				,MobileAppCode = ISNULL(AD.MobileAppCode, '')
				,FeatureConfiguration = @FeatureConfiguration
				/*						AgentFromEmail			= CASE WHEN a.IdWebsite=288 THEN
													CASE WHEN b.ContactEmail LIKE '%@deckerbullocksir.com' THEN b.ContactEmail 
													ELSE 'marketing@deckerbullocksir.com' END
												ELSE '' END*/
				,BrokerPhone = CASE 
					WHEN ISNULL(ca.PrimaryContactPhone1, '') <> ''
						THEN ca.PrimaryContactPhone1
					ELSE ca.AgentPhoneOffice
					END
				,BrokerEmail = ca.PrimaryContactEmail
				,BrokerOfficeName = d.WebsiteURL
				,IdAppUser = b.IdAppUser
				,MarketReport = CASE 
					WHEN @IdAccountGroup = 10
						AND @IdAccount = 83246
						AND a.AgentUrl LIKE 'http://%'
						THEN a.AgentUrl + '/eng/market-report'
					WHEN @IdAccountGroup = 10
						AND @IdAccount = 83246
						AND a.AgentUrl NOT LIKE 'http://%'
						AND ISNULL(a.AgentUrl, '') <> ''
						THEN 'http://' + a.AgentUrl + '.goldengatesir.com/eng/market-report'
					ELSE ''
					END
				,ListingsQueryAccountFilterType = @ListingsQueryAccountFilterType
				,PrivateListingsQueryAccountFilterType = @PrivateListingsQueryAccountFilterType
				,AgentOfficeAccountWebsiteUrl = d.LocalSiteURL
				,TeamName = ISNULL(a.TeamName, '')
				,AgentPhoneBroker = a.AgentPhoneBroker
				,ProfileRoundelImageUrl = CASE 
					WHEN ISNULL(@ProfileRoundelImageUrl, '') <> ''
						THEN @ProfileRoundelImageUrl
					ELSE CASE 
							WHEN ISNULL(@ProfileImageUrl, '') = ''
								THEN a.AgentPhoto
							ELSE @ProfileImageUrl
							END
					END
				,IdAppUserContext  = @IdAppUserContext
			FROM dbo.Cache_Agent a WITH (NOLOCK)
			INNER JOIN AppUser b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
				AND a.IdAccountGroup = b.IdAccountGroup
				AND a.IdAgent = b.IdRecord
			LEFT JOIN dbo.Cache_ZillowReview c WITH (NOLOCK) ON b.IdAppUser = c.IdAppUser
			LEFT JOIN dbo.vw_CMS_WebsiteURLsPerId CW WITH (NOLOCK) ON a.IdWebsite = CW.IdWebsite
				AND CW.IsDefault = 1
			LEFT JOIN dbo.AgentDesignation LS WITH (NOLOCK) ---------For List SIR https://workflow.gabriels.net/browse/SIRLIST-406
				ON a.IdAgent = LS.IdAgent
			INNER JOIN dbo.Cache_Agent_ContactInfo ca WITH (NOLOCK) ON a.IdAgent = ca.IdAgent
				AND a.IdWebsite = ca.IdWebsite
			LEFT JOIN [dbo].AgentDesignation AD ON a.IdAgent = AD.IdAgent
			INNER JOIN dbo.Cache_ParentAccounts d WITH (NOLOCK) ON a.IdAccount = d.IdAccount
				AND a.IdAccountGroup = d.IdAccountGroup
			WHERE a.IdAgent = @IdRecord
				AND (
					(a.IdWebsite = @IdWebsite)
					OR (a.IdWebsite = @ClientIdWebSite)
					)
				AND a.IdWebsite <> 180
				AND b.Active = 'Y'
				AND b.IdAppUser = @IdAppUser
		END
				--Broker-Level & Virtual Users
		ELSE
		BEGIN
			SELECT IdAccount = @IdAccount
				,IdAccountGroup = @IdAccountGroup
				,IdAgent = NULL
				,AgentName = @AccountName
				,FirstName = @FirstName
				,LastName = @LastName
				,AgentEmail = @AccountPrimaryContactEmail
				,AgentPhoto = @AccountLogo
				,AgentPhonePrimary = CASE 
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
				,AgentPhoneOffice = @AccountPrimaryContactPhone
				,AgentPhoneMobile = CASE 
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
				,AgentAddress = REPLACE(@AgentAddressHTML, '<br/>', '')
				,AgentAddressStreet = @AgentAddressStreet
				,AgentAddressCity = @AgentAddressCity
				,AgentAddressState = @AgentAddressState
				,AgentAddressZip = @AgentAddressZip
				,AgentAddressCountry = @AgentAddressCountry
				,AgentProfile = @AgentProfile
				,BrokerName = CASE 
					WHEN @IdAccountGroup = 514
						THEN 'Berkshire Hathaway HomeServices New Jersey Properties'
					ELSE @AccountName
					END
				,TemplateHeaderLogo = @TemplateHeaderLogo
				,TemplateHeaderLogoDark = REPLACE(@TemplateHeaderLogo, 'bright', 'dark')
				,AgentUrl = @WebsiteURL
				,IdWebsite = @IdWebsite
				,WebsiteURL = @WebsiteURL
				,FacebookUrl = @FacebookUrl
				,TwitterUrl = @TwitterUrl
				,LinkedInUrl = @LinkedInUrl
				,InstagramUrl = @InstagramUrl
				,ReplyToEmail = ISNULL(@ReplyToEmail, '')
				,IdDripProcessPreference = @IdDripProcessPreference
				,AgentAddressHTML = @AgentAddressHTML
				,OfficeName = ISNULL(@OfficeName, '')
				,DeduplicationPolicy = @DeduplicationPolicy
				,RealtorProfileUrl = ISNULL(@RealtorProfileUrl, '')
				,ProfileImageUrl = CASE 
					WHEN ISNULL(@ProfileImageUrl, '') = ''
						THEN @AccountLogo
					ELSE @ProfileImageUrl
					END
				,FeatureConfiguration = @FeatureConfiguration
				,IdAppUser = @IdAppuser
				,BrokerPhone = @AccountPrimaryContactPhone
				,BrokerEmail = @AccountPrimaryContactEmail
				,BrokerOfficeName = @WebsiteURL
				,ListingsQueryAccountFilterType = @ListingsQueryAccountFilterType
				,PrivateListingsQueryAccountFilterType = @PrivateListingsQueryAccountFilterType
				,AgentOfficeAccountWebsiteUrl = @AgentOfficeAccountWebsiteUrl
				,TeamName = ''
				,ProfileRoundelImageUrl = CASE 
					WHEN ISNULL(@ProfileRoundelImageUrl, '') <> ''
						THEN @ProfileRoundelImageUrl
					ELSE CASE 
							WHEN ISNULL(@ProfileImageUrl, '') = ''
								THEN @AccountLogo
							ELSE @ProfileImageUrl
							END
					END
				,IdAppUserContext  = @IdAppUserContext
		END
	END
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAgentByIdAppUser
	TO [crm]