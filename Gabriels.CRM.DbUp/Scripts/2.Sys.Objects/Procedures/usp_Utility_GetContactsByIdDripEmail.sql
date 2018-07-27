SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetContactsByIdDripEmail') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetContactsByIdDripEmail
GO


CREATE PROCEDURE [dbo].[usp_Utility_GetContactsByIdDripEmail]
	@IdDripEmail INT
AS
BEGIN

	SET NOCOUNT ON;

	DECLARE	@AccountName VARCHAR(500),
			@AccountLogo VARCHAR(2000),
			@AccountPrimaryContactEmail VARCHAR(500),
			@AccountPrimaryContactPhone VARCHAR(100),
			@IdWebsite INT,
			@WebsiteUrl VARCHAR(500),
			@OfficeName VARCHAR(500),
			@IdAccountGroup INT,
			@IdAccount INT,
			@PrimaryIdAccount INT,
			@IdAgent VARCHAR(30),
			@RecordType INT,
			@IncludeChildrenContactsOnly CHAR(1) = 'Y',
			@AppuserName VARCHAR(500),
			@AppuserContactEmail VARCHAR(200),
			@TemplateHeaderLogo VARCHAR(500),
			@AgentAddressHTML VARCHAR(MAX) = '',
			@AgentIdAccount INT


	SELECT
		@IdAccountGroup = IdAccountGroup,
		@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount),
		@IdAgent = IdRecord,
		@RecordType = RecordType,
		@IncludeChildrenContactsOnly = IncludeChildrenContactsOnly,
		@AppuserName = ISNULL(FirstName, '') + ' ' + ISNULL(LastName, ''),
		@AppuserContactEmail = ISNULL(ContactEmail, ''),
		@AgentIdAccount = b.IdAccount
	FROM dbo.Queue_DripEmail a WITH (NOLOCK)
		INNER JOIN dbo.AppUser b WITH (NOLOCK)
			ON a.AuthenticationToken = B.AuthenticationToken
	WHERE a.IdDripEmail = @IdDripEmail

	SELECT
		@PrimaryIdAccount = @PrimaryIdAccount

	SET @IdAgent =
					CASE
						WHEN @RecordType > 2 THEN NULL
						ELSE @IdAgent
					END


	SELECT
		@TemplateHeaderLogo = TemplateHeaderLogo
	FROM dbo.Configuration_Feature WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (IdAccount = @IdAccount
			OR IdAccount = 0)



	CREATE TABLE #Contacts (
		Idcontact INT
	)

	INSERT INTO #Contacts
	EXEC usp_CRM_GetContactsByIdDripEmail @IdDripEmail


	SELECT
		* INTO #Cache_Agent_ContactInfo_Temp
	FROM Cache_Agent_ContactInfo WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite


	SELECT
		@AccountName =
						CASE
							WHEN @IdAccountGroup = 514 THEN 'Berkshire Hathaway HomeServices New Jersey Properties'
							ELSE a.AccountName
						END,
		@AccountLogo = ISNULL(b.BrokerPhoto, ISNULL(a.AccountLogo, '')),
		@AccountPrimaryContactEmail = ISNULL(a.PrimaryContactEmail, 'crm@gabriels.net'),
		@AccountPrimaryContactPhone = COALESCE(a.PrimaryContactPhone1, a.PrimaryContactPhone2, ''),
		@IdWebsite = a.IdWebsite,
		@WebsiteUrl = ISNULL(a.WebsiteUrl, '')
	FROM dbo.Cache_ParentAccounts a WITH (NOLOCK)
		LEFT JOIN dbo.Configuration_Feature b WITH (NOLOCK)
			ON (a.IdAccount = b.IdAccount OR b.IdAccount = 0)
			AND a.IdAccountGroup = b.IdAccountGroup
	WHERE a.IdAccount = @IdAccount
		AND a.IdAccountGroup = @IdAccountGroup

	SELECT
		@AgentAddressHTML =
							CASE
								WHEN @PrimaryIdAccount = 82278 THEN REPLACE(REPLACE(REPLACE(ISNULL(AccountAddress1 + ',<br/>', '')
									+ ISNULL(' ' + AccountAddress2 + '<br/>', '')
									+ dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', ''))
									+ dbo.udf_InitCap(ISNULL(c.AccountAddressState, ''))
									+ ISNULL(AccountAddressZip + ',', ',') + '<br/>' + dbo.udf_InitCap(ISNULL(AccountAddressCountry, '')),
									', ,', ','),
									',.', '.'), ' <br/>', '')
								ELSE REPLACE(REPLACE(REPLACE(ISNULL(AccountAddress1 + ',<br/>', '')
									+ ISNULL(' ' + AccountAddress2 + '<br/>', '')
									+ dbo.udf_InitCap(ISNULL(AccountAddressCity + ', ', ''))
									+ COALESCE(Us.Abbreviation + ' ', ISNULL(c.AccountAddressState + ' ', ''))
									+ ISNULL(AccountAddressZip, ''),
									', ,', ','),
									',.', '.'), ' <br/>', '')
							END
	FROM [dbo].[Cache_Accounts_LocationInfo] c WITH (NOLOCK)
		LEFT JOIN US_Abbreviations Us WITH (NOLOCK)
			ON c.AccountAddressState = Us.[state]
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount =
						CASE
							WHEN @IdAccountGroup = 279 AND
								@RecordType = 2 THEN @AgentIdAccount
							ELSE @IdAccount
						END


	IF @AgentAddressHTML = ''
	BEGIN

		SELECT
			@AgentAddressHTML = REPLACE(REPLACE(REPLACE(ISNULL(BrokerAddress1 + ',<br/>', '')
			+ ISNULL(' ' + BrokerAddress2 + '<br/>', '')
			+ dbo.udf_InitCap(ISNULL(BrokerAddressCity + ', ', ''))
			+ COALESCE(Us.Abbreviation + ' ', ISNULL(c.BrokerAddressState + ' ', ''))
			+ ISNULL(BrokerAddressZip, ''),
			', ,', ','),
			',.', '.'), ' <br/>', '')

		FROM [172.20.20.20].REALESTATE_ADMIN.dbo.Brokers_ManuallyEntered c WITH (NOLOCK)
			LEFT JOIN US_Abbreviations Us WITH (NOLOCK)
				ON c.BrokerAddressState = Us.[state]
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount =
							CASE
								WHEN @IdAccountGroup = 279 AND
									@RecordType = 2 THEN @AgentIdAccount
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


	SELECT
		IdContact,
		IdAgent,
		ContactEmail,
		ExtraInfo,
		ContactName,
		ContactFirstName,
		AgentEmail,
		AgentName,
		AgentFirstName,
		AgentNameFirst,
		AgentNameLast,
		AgentPhonePrimary,
		AgentPhoneOffice,
		AgentPhoto,
		AgentUrl,
		AgentTitle,
		AgentDesignation,
		OfficeName,
		BrokerPhone,
		BrokerEmail,
		BrokerOfficeName,
		MobileAppCode,
		TemplateHeaderLogo,
		TemplateHeaderLogoDark,
		MarketReport,
		BrokerName,
		AgentAddress,
		AgentAddr
		essHTML,
		CacheAgentMail
	FROM (SELECT
		IdContact = a.IdContact,
		IdContactGroup = a.IdcontactGroup,
		IdAgent = a.IdAgent,
		ContactEmail = ce.Email,
		ExtraInfo = a.ExtraInfo,
		-- For token purpose  
		ContactName = a.Name,
		ContactFirstName =
							CASE
								WHEN a.Name LIKE '% %' THEN LEFT(a.Name, CHARINDEX(' ', a.Name) - 1)
								ELSE a.Name
							END,
		AgentEmail =
					CASE
						WHEN a.IdAccountGroup = 10 AND
							a.IdAccount IN (948, 83246) AND
							@RecordType > 2 AND
							ISNULL(@AppuserContactEmail, '') LIKE '%_@_%._%' THEN @AppuserContactEmail
						WHEN ISNULL(ap.ContactEmail, '') LIKE '%_@_%._%' THEN ap.ContactEmail
						WHEN b.IdAgent IS NULL THEN @AccountPrimaryContactEmail
						ELSE b.AgentEmail
					END,
		AgentName =
					CASE
						WHEN a.IdAccountGroup = 10 AND
							a.IdAccount = 948 AND
							@RecordType > 2 AND
							ISNULL(@AppuserName, '') <> '' THEN @AppuserName
						WHEN b.IdAgent IS NULL THEN @AccountName
						ELSE (b.AgentNameFirst + ' ' + b.AgentNameLast)
					END,
		AgentFirstName =
						CASE
							WHEN b.IdAgent IS NULL THEN @AccountName
							ELSE b.AgentNameFirst
						END,
		AgentNameFirst =
						CASE
							WHEN b.IdAgent IS NULL THEN @AccountName
							ELSE b.AgentNameFirst
						END,
		AgentNameLast =
						CASE
							WHEN b.IdAgent IS NULL THEN @AccountName
							ELSE b.AgentNameLast
						END,
		AgentPhonePrimary =
							CASE
								WHEN a.IdAccountGroup = 10 AND
									a.IdAccount = 948 AND
									@RecordType > 2 THEN ISNULL(ap.ContactMobile, @AccountPrimaryContactPhone)
								WHEN b.IdAgent IS NULL THEN @AccountPrimaryContactPhone
								ELSE ISNULL(b.AgentPhonePrimary, b.AgentPhoneMobile)
							END,
		AgentPhoneOffice =
							CASE
								WHEN a.IdAccountGroup = 10 AND
									a.IdAccount = 948 AND
									@RecordType > 2 THEN ISNULL(ap.ContactMobile, @AccountPrimaryContactPhone)
								WHEN b.IdAgent IS NULL THEN @AccountPrimaryContactPhone
								ELSE b.AgentPhoneOffice
							END,
		AgentPhoto =
					CASE
						WHEN a.IdAccountGroup = 10 AND
							a.IdAccount = 948 AND
							@RecordType > 2 THEN ISNULL(api.ProfileImageUrl, @AccountLogo)
						WHEN b.IdAgent IS NULL THEN @AccountLogo
						ELSE b.AgentPhoto
					END,
		AgentUrl =
					CASE
						WHEN a.IdAccountGroup = 10 AND
							a.IdAccount = 948 AND
							@RecordType > 2 THEN ap.ContactWebsite
						WHEN b.Agenturl NOT LIKE 'http%' AND
							ISNULL(b.Agenturl, '') <> '' AND
							@PrimaryIdAccount IN (1145) THEN 'http://' + ISNULL(CW.WebsiteURL, '') + '/associate/' + '198' + '-a-' + a.IdAgent
						WHEN @PrimaryIdAccount IN (887, 517, 689, 3001, 83246, 4033) AND
							(ap.ContactWebsite LIKE 'http://%' OR
							ap.ContactWebsite LIKE 'www.%' OR
							ap.ContactWebsite LIKE 'https://%') THEN ap.ContactWebsite
						WHEN b.IdAgent IS NULL THEN 'http://' + @WebsiteUrl
						ELSE (CASE
								WHEN b.AgentUrl LIKE '%http://%' THEN b.AgentUrl
								ELSE 'http://' + @WebsiteUrl + '/associate/' + CONVERT(VARCHAR, @IdWebsite) + '-a-' + ISNULL(@IdAgent, a.IdAgent)
							END)
					END,
		AgentTitle = b.AgentTitle,
		AgentDesignation =
							CASE
								WHEN a.IdAccount = 724 AND
									a.IdAccountGroup = 10
								-- Special Logic for Soleil SIR (https://workflow.gabriels.net/browse/SIRSOLEIL-122)  
								THEN (CASE
										WHEN a.IdAgent = '724-4007652' THEN 'Managing Broker/Owner'
										ELSE 'REALTOR Associate'
									END)
								ELSE b.AgentDesignation
							END,
		OfficeName = ISNULL(cp.AccountName, @AccountName),
		--ContactFlag     = ISNULL(a.ContactFlag,''),  
		BrokerPhone = ISNULL(CAT.PrimaryContactPhone1, @AccountPrimaryContactPhone),
		BrokerEmail = ISNULL(CAT.PrimaryContactEmail, @AccountPrimaryContactEmail),
		BrokerOfficeName =
							CASE
								WHEN CP.IdAccountGroup = 10 AND
									dbo.udf_CRM_GetPrimaryAccount(CP.IdAccountGroup, CP.IdAccount) = 601 THEN ''
								ELSE ISNULL(CP.AccountName, @AccountName)
							END,
		MobileAppCode = ISNULL(AD.MobileAppCode, ''),
		TemplateHeaderLogo = @TemplateHeaderLogo,
		TemplateHeaderLogoDark = REPLACE(@TemplateHeaderLogo, 'bright', 'dark'),
		MarketReport =
						CASE
							WHEN @IdAccountGroup = 10 AND
								@IdAccount = 83246 AND
								b.AgentUrl LIKE 'http://%' THEN b.AgentUrl + '/eng/market-report'
							WHEN @IdAccountGroup = 10 AND
								@IdAccount = 83246 AND
								b.AgentUrl NOT LIKE 'http://%' AND
								ISNULL(b.AgentUrl, '') <> '' THEN 'http://' + b.AgentUrl + '.goldengatesir.com/eng/market-report'
							ELSE ''
						END,
		BrokerName = @AccountName,
		AgentAddress = REPLACE(@AgentAddressHTML, '<br/>', ''),
		AgentAddressHTML = REPLACE(@AgentAddressHTML, '<br/>', ''),
		CacheAgentMail = b.AgentEmail
	FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN #Contacts X
			ON a.IdContact = X.IdContact
	LEFT JOIN dbo.Cache_Agent b WITH (NOLOCK)
		ON ISNULL(@IdAgent, a.IdAgent) = b.IdAgent  --Use @IdAgent's info for sender when not NULL  
			AND b.IdWebsite = @IdWebsite  --Agent is distinct by IdWebsite level  
	LEFT JOIN dbo.ContactGroup c WITH (NOLOCK)
		ON a.IdContactGroup = c.IdContactGroup
	LEFT JOIN dbo.Cache_ParentAccounts cp WITH (NOLOCK)
		ON b.IdAccountGroup = cp.IdAccountGroup
			AND b.IdAccount = cp.IdAccount
			AND cp.IdWebsite = @IdWebsite
	LEFT JOIN dbo.AppUser ap WITH (NOLOCK)
		ON b.IdAccountGroup = ap.IdAccountGroup
			AND b.IdAccount = ap.IdAccount
			AND b.IdAgent = ap.IdRecord
			AND ap.active = 'Y'
	LEFT JOIN dbo.#Cache_Agent_ContactInfo_Temp CAT WITH (NOLOCK)
		ON ISNULL(@IdAgent, a.IdAgent) = CAT.IdAgent
			AND CAT.IdWebsite = @IdWebsite
	LEFT JOIN [dbo].AgentDesignation AD WITH (NOLOCK)
		ON b.IdAgent = AD.IdAgent
			AND AD.IdWebsite = @IdWebsite
	LEFT JOIN dbo.AppUser_ProfileInfo api WITH (NOLOCK)
		ON ap.IdAppUser = api.IdAppUser
	LEFT JOIN dbo.vw_CMS_WebsiteURLsPerId CW WITH (NOLOCK)
		ON b.IdWebsite = CW.IdWebsite
			AND CW.IsDefault = 1
	LEFT JOIN dbo.ContactEmails ce WITH (NOLOCK)
		ON a.IdContact = ce.IdContact
			AND ce.[Primary] = 1
	ORDER BY ContactName ASC
	
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetContactsByIdDripEmail
	TO [crm]