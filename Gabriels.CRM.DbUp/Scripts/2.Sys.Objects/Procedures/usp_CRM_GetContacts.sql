SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetContacts') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetContacts
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetContacts] @IdAccountGroup INT = NULL
	,-- IdAgent is uniquely identified under each IdAccountGroup
	@IdAgent NVARCHAR(50) = NULL
	,@IdAccount INT = NULL
	,@Mode INT = 1
	,@IdContacts VARCHAR(MAX) = NULL
	,@IncludeChildrenContactsOnly CHAR(1) = 'N'
	,@IncludeExtraInfo CHAR(1) = 'N'
	,@ExcludeUnsubscribedContacts CHAR(1) = 'N'
	,@IdLead INT = NULL
	,-- ADDED BY IRINA for CLM-2563 GTS CRM - Lead Detail / Customer Detail - Send Email 
	@EnableAgentContactGroup CHAR(1) = 'N'
	,@IncludeCompanyDetails BIT = 0
	,@IncludeLeadDetails BIT = 0
	-- @Mode = 1 for .NET Use
	-- @Mode = 2 for Node to generate contact context
	-- @Mode = 3 for Email alert to generate contact context without IdAccount / IdAccountGroup
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	--08/21/15: Adjust all dates with UTC offset for display
	--------------------------------------------------------------------------------------
	-- Temp Variables
	--------------------------------------------------------------------------------------
	DECLARE @AccountName VARCHAR(500)
		,@AccountLogo VARCHAR(2000)
		,@AccountPrimaryContactEmail VARCHAR(500)
		,@AccountPrimaryContactPhone VARCHAR(100)
		,@IdWebsite INT
		,@WebsiteUrl VARCHAR(500)
		,@OfficeName VARCHAR(500)
		,@AllowAgentAccessBrokerContacts CHAR(1) = 'N'
		,@AllowBrokerAccessAgentContact CHAR(1) = 'Y'

	--------------------------------------------------------------------------------------
	-- Get Primary Account & Website
	--------------------------------------------------------------------------------------
	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT *
	INTO #Cache_Agent_ContactInfo_Temp
	FROM Cache_Agent_ContactInfo WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite

	--------------------------------------------------------------------------------------
	-- Special Logic
	--------------------------------------------------------------------------------------
	-- Mauritius SIR: Agents can access Broker's contacts
	IF @IdAccountGroup = 10
		AND @IdAccount = 4246
	BEGIN
		SET @AllowAgentAccessBrokerContacts = 'Y'
	END

	-- BHHS Result to stop broker viewing agent contacts
	IF @IdAccountGroup = 530
		AND @IdAccount = 1
	BEGIN
		SET @AllowBrokerAccessAgentContact = 'N'
	END

	-- Venture SIR to stop broker viewing agent contacts
	IF @IdAccountGroup = 10
		AND @IdAccount = 4033
	BEGIN
		SET @AllowBrokerAccessAgentContact = 'N'
	END

	--------------------------------------------------------------------------------------
	-- Mode 1: For .NET Use
	--------------------------------------------------------------------------------------
	IF @Mode = 1
	BEGIN
		--IMPORTANT NOTE: @IncludeChildrenContactsOnly = 'Y' for mode one actually means the opposite (return parent contacts only)
		--				  GTS Drip Email uses Mode 1 with this setting to return parent contacts, then call Mode 2 to return children
		SELECT DISTINCT IdContact = a.IdContact
			,IdContactGroup = a.IdContactGroup
			,ContactGroupName = b.Name
			,IdParentContact = a.IdParentContact
			,ParentContactName = ISNULL(c.FirstName, '') + ' ' + ISNULL(c.LastName, '')
			,IdAccount = a.IdAccount
			,IdAccountGroup = a.IdAccountGroup
			,IdAgent = a.IdAgent
			,Name = ISNULL(a.FirstName, '') + ' ' + ISNULL(a.LastName, '')
			,Email = ce.Email
			,Phone = cp.Phone
			,ExtraInfo = CASE 
				WHEN @IncludeExtraInfo = 'Y'
					THEN a.ExtraInfo
				ELSE '[]'
				END
			,
			--ExtraInfo				= '[]',
			Tag = STUFF((
					SELECT ',' + CT.Tag
					FROM ContactTag CT
					WHERE CT.IdContact = a.IdContact
						AND ISNULL(CT.Active, 1) = 1
					FOR XML PATH('')
					), 1, 1, '')
			,
			--DateCreated			= dbo.udf_CRM_GetUTCAdjustedDateTime(a.IdAccountGroup, a.IdAccount, a.DateCreated, NULL),
			DateCreated = a.DateCreated
			,Active = a.Active
			,IdLead = ISNULL(d.IdLead, - 1)
			,IdLeadStatus = d.IdLeadStatus
			,IdLeadType = d.IdLeadType
			,SubscribedToEmails = a.SubscribedToEmails
			,
			--DateLastActive		= dbo.udf_CRM_GetUTCAdjustedDateTime(a.IdAccountGroup, a.IdAccount, d.DateLastActive, NULL)
			DateLastActive = d.DateLastActive
			,CompanyName = cc.Name
			,EmployeeCount = cc.EmployeeCount
			,LeadFlag = d.LeadFlag
			,ContactListingsCount = cclp.ContactListingsCount
			,SavedListingsCount = cclp.SavedListingsCount
			,SavedSearchesCount = cclp.SavedSearchesCount
			,ListingSearchesCount = cclp.ListingSearchesCount
			,Address1 = ca.Address1
			,Address2 = ca.Address2
			,City = ca.City
			,STATE = ca.STATE
			,Zip = ca.Zip
			,Country = ca.Country
		FROM dbo.Contact a WITH (NOLOCK)
		INNER JOIN dbo.ContactGroup b WITH (NOLOCK) ON a.IdContactGroup = b.IdContactGroup
		LEFT JOIN dbo.Contact c WITH (NOLOCK) ON a.IdParentContact = c.IdContact
		LEFT JOIN dbo.Lead d WITH (NOLOCK) ON a.IdContact = d.IdContact
			AND d.IdLeadStatus > 0
		LEFT JOIN dbo.ContactGroup e WITH (NOLOCK) ON a.IdContactGroup = e.IdContactGroup
		LEFT JOIN dbo.Lead f WITH (NOLOCK) ON c.IdContact = f.IdContact
			AND f.IdLeadStatus > 0
		LEFT JOIN dbo.Configuration_UnSubscribedEmails cu WITH (NOLOCK) ON cu.Email = a.Email
			AND cu.IdWebsite = @IdWebsite
			AND (
				cu.Idagent = @IdAgent
				OR ISNULL(cu.IdAgent, '') = ''
				)
		LEFT JOIN ContactEmails ce ON a.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN ContactPhones cp ON a.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		LEFT JOIN ContactCompanies cc ON a.IdCompany = cc.IdCompany
			AND @IncludeCompanyDetails = 1
		LEFT JOIN dbo.Cache_ClientListingPortfolioCount cclp ON d.IdLead = cclp.IdLead
			AND @IncludeLeadDetails = 1
		LEFT JOIN (
			SELECT Idcontact
				,Address1
				,Address2
				,City
				,STATE
				,Zip
				,Country
				,ROW_NUMBER() OVER (
					PARTITION BY IdContactAddress ORDER BY IdContactAddress
					) AS RowNo
			FROM ContactAddresses
			) ca ON a.IdContact = ca.IdContact
			AND @IncludeExtraInfo = 'Y'
			AND RowNo = 1
		WHERE (
				a.IdAgent = ISNULL(@IdAgent, CASE 
						WHEN @AllowBrokerAccessAgentContact = 'Y'
							OR d.LeadFlag = 'Company Lead'
							THEN a.IdAgent
						ELSE ''
						END)
				OR e.IsShared = 'Y'
				OR @AllowAgentAccessBrokerContacts = 'Y'
				OR (
					d.IdLeadStatus >= 1000
					AND d.IdLeadStatus < 2000
					)
				OR (
					f.IdLeadStatus >= 1000
					AND f.IdLeadStatus < 2000
					)
				)
			AND (
				a.IdAccount = @IdAccount
				OR @IdAccount = 0
				OR (
					a.IdAccount = 0
					AND a.IdAccountGroup = 546
					)
				)
			AND a.IdAccountGroup = @IdAccountGroup
			AND a.Active = 1
			AND (
				@IncludeChildrenContactsOnly = 'N'
				OR EXISTS (
					SELECT *
					FROM dbo.Contact
					WHERE IdParentContact = a.IdContact
					)
				)
			AND (
				@ExcludeUnsubscribedContacts = 'N'
				OR (
					a.SubscribedToEmails = 1
					AND cu.Email IS NULL
					)
				)
			AND (
				(',' + @IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR, a.IdContact) + ',%') -- If @IdContacts is NOT NULL
				OR @IdContacts IS NULL
				)
			AND 1 = CASE 
				WHEN ISNULL(@Idlead, '') <> ''
					AND EXISTS (
						SELECT *
						FROM dbo.Contact WITH (NOLOCK)
						WHERE (
								IdContact = d.IdContact
								OR IdParentContact = f.IdContact
								)
							AND (
								d.idlead = @Idlead
								OR f.idlead = @Idlead
								)
						)
					THEN 1
				WHEN ISNULL(@Idlead, '') = ''
					THEN 1
				END
			AND 1 = CASE 
				WHEN @EnableAgentContactGroup = 'N'
					AND a.IdAgent <> ISNULL(@IdAgent, a.IdAgent)
					THEN 0
				ELSE 1
				END
		ORDER BY ISNULL(a.FirstName, '') + ' ' + ISNULL(a.LastName, '') ASC
	END

	--------------------------------------------------------------------------------------
	-- Mode 2: For Node to generate contact context
	--------------------------------------------------------------------------------------
	IF @Mode = 2
	BEGIN
		SELECT @AccountName = CASE 
				WHEN @IdAccountGroup = 514
					THEN 'Berkshire Hathaway HomeServices New Jersey Properties'
				ELSE a.AccountName
				END
			,@AccountLogo = ISNULL(b.BrokerPhoto, ISNULL(a.AccountLogo, ''))
			,@AccountPrimaryContactEmail = ISNULL(a.PrimaryContactEmail, 'crm@gabriels.net')
			,@AccountPrimaryContactPhone = COALESCE(a.PrimaryContactPhone1, a.PrimaryContactPhone2, '')
			,@IdWebsite = a.IdWebsite
			,@WebsiteUrl = ISNULL(a.WebsiteUrl, '')
		FROM dbo.Cache_ParentAccounts a WITH (NOLOCK)
		LEFT JOIN dbo.Configuration_Feature b WITH (NOLOCK) ON (
				a.IdAccount = b.IdAccount
				OR b.IdAccount = 0
				)
			AND a.IdAccountGroup = b.IdAccountGroup
		WHERE a.IdAccount = @IdAccount
			AND a.IdAccountGroup = @IdAccountGroup

		IF @IdAccount = 601
			AND @IdAccountGroup = 10
		BEGIN
			SET @AccountPrimaryContactEmail = 'news@listsothebysrealty.com'
		END

		-- Customization for Kuper SIR
		IF @IdAccount = 874
			AND @IdAccountGroup = 10
		BEGIN
			--					SET @AccountPrimaryContactEmail = 'denese.kerns@kupersir.com'
			--					SET @AccountPrimaryContactPhone = '210.477.9254'
			SET @AccountPrimaryContactEmail = 'lynn.hernandez@kupersir.com'
			---SET @AccountPrimaryContactPhone = ''
			SET @AccountLogo = 'https://s3.amazonaws.com/gtsmedia/[55ac910e-84d2-493e-b965-06b23bed9a50]Morgan_Leach.jpg'
		END

		IF @IncludeChildrenContactsOnly = 'Y'
		BEGIN
			SELECT IdContact
				,IdAgent
				,ContactEmail
				,Tag
				,ExtraInfo
				,ContactName
				,ContactFirstName
				,AgentEmail
				,AgentName
				,AgentFirstName
				,AgentNameFirst
				,AgentNameLast
				,AgentPhonePrimary
				,AgentPhoneOffice
				,AgentPhoto
				,AgentUrl
				,AgentTitle
				,AgentDesignation
				,CustomerName
				,BetaSiteUrl
				,ProductionLaunchUrl
				,BetaSiteDeliveryDate
				,[BetaSiteDeliveryDate+30]
				,OfficeName
				,BrokerPhone
				,BrokerEmail
				,BrokerOfficeName
				,MobileAppCode
			FROM (
				SELECT IdContact = a.IdContact
					,IdAgent = a.IdAgent
					,ContactEmail = ce.Email
					,Tag = STUFF((
							SELECT ',' + CT.Tag
							FROM ContactTag CT
							WHERE CT.IdContact = a.IdContact
								AND ISNULL(CT.Active, 1) = 1
							FOR XML PATH('')
							), 1, 1, '')
					,ExtraInfo = a.ExtraInfo
					,
					-- For token purpose
					ContactName = ISNULL(a.FirstName, '') + ' ' + ISNULL(a.LastName, '')
					,ContactFirstName = ISNULL(a.FirstName, '')
					,AgentEmail = CASE 
						WHEN b.IdAgent IS NULL
							THEN @AccountPrimaryContactEmail
						ELSE b.AgentEmail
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
							THEN @AccountPrimaryContactPhone
						ELSE ISNULL(b.AgentPhonePrimary, b.AgentPhoneMobile)
						END
					,AgentPhoneOffice = CASE 
						WHEN b.IdAgent IS NULL
							THEN @AccountPrimaryContactPhone
						ELSE b.AgentPhoneOffice
						END
					,AgentPhoto = CASE 
						WHEN b.IdAgent IS NULL
							THEN @AccountLogo
						ELSE b.AgentPhoto
						END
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
					,CustomerName = ISNULL(d.FirstName, '') + ' ' + ISNULL(d.LastName, '')
					,BetaSiteUrl = ISNULL(f.BetaSiteUrl, '')
					,ProductionLaunchUrl = ISNULL(f.ProductionLaunchUrl, '')
					,
					--BetaSiteDeliveryDate		= ISNULL(dbo.udf_CRM_GetUTCAdjustedDateTime(d.IdAccountGroup, d.IdAccount, s_bsd.DateCreated, NULL), ''),
					BetaSiteDeliveryDate = ISNULL(s_bsd.DateCreated, '')
					,
					--[BetaSiteDeliveryDate+30]	= DATEADD(DAY, 30, ISNULL(dbo.udf_CRM_GetUTCAdjustedDateTime(d.IdAccountGroup, d.IdAccount, s_bsd.DateCreated, NULL), '')),						
					[BetaSiteDeliveryDate+30] = DATEADD(DAY, 30, ISNULL(s_bsd.DateCreated, ''))
					,ContactOrder = ROW_NUMBER() OVER (
						PARTITION BY a.IdContact ORDER BY (
								CASE 
									WHEN (b.IdAgent IS NOT NULL)
										AND b.AgentUrl LIKE '%http://%'
										THEN 1
									WHEN (b.IdAgent IS NOT NULL)
										AND b.AgentUrl NOT LIKE '%http://%'
										THEN 2
									ELSE 3
									END
								)
							,b.AgentURL
						)
					,OfficeName = ISNULL(cp.AccountName, '')
					,BrokerPhone = CAT.PrimaryContactPhone1
					,BrokerEmail = CAT.PrimaryContactEmail
					,BrokerOfficeName = CP.WebsiteURL
					,MobileAppCode = ISNULL(AD.MobileAppCode, '')
				FROM dbo.Contact a WITH (NOLOCK)
				INNER JOIN dbo.Contact d WITH (NOLOCK) ON a.IdParentContact = d.IdContact
				INNER JOIN dbo.Lead e WITH (NOLOCK) ON d.IdContact = e.IdContact
				LEFT JOIN dbo.Cache_Agent b WITH (NOLOCK) ON ISNULL(@IdAgent, d.IdAgent) = b.IdAgent --Use @IdAgent's info for sender when not NULL
					AND b.IdWebsite = @IdWebsite --Agent is distinct by IdWebsite level														
				LEFT JOIN dbo.ContactGroup c WITH (NOLOCK) ON a.IdContactGroup = c.IdContactGroup
				LEFT JOIN dbo.GTS_CustomerInfo f WITH (NOLOCK) ON e.IdLead = f.IdLead
				LEFT JOIN dbo.GTS_CustomerLaunch s_bsd WITH (NOLOCK) ON e.IdLead = s_bsd.IdLead
					AND s_bsd.IdLaunchStatus = 200
				LEFT JOIN dbo.Cache_Agent ca WITH (NOLOCK) ON a.IdAgent = ca.IdAgent
					AND ca.IdWebsite = @IdWebsite
				LEFT JOIN dbo.Cache_ParentAccounts cp WITH (NOLOCK) ON ca.IdAccountGroup = cp.IdAccountGroup
					AND ca.IdAccount = cp.IdAccount
				LEFT JOIN dbo.#Cache_Agent_ContactInfo_Temp CAT ON CAT.IdAccount = Cp.IdAccount
					AND CAT.IdAccountGroup = Cp.IdAccountGroup
				LEFT JOIN [dbo].AgentDesignation AD ON Ca.IdAgent = AD.IdAgent
					AND AD.IdWebsite = @IdWebsite
				LEFT JOIN dbo.[vw_AppUser_AppUserContexts] ap WITH (NOLOCK) ON b.IdAccountGroup = ap.IdAccountGroup
					AND b.IdAccount = ap.IdAccount
					AND b.IdAgent = ap.IdAgent
				LEFT JOIN ContactEmails ce ON a.IdContact = ce.IdContact
					AND ce.[Primary] = 1
				LEFT JOIN ContactPhones cp1 ON a.IdContact = cp1.IdContact
					AND cp1.[Primary] = 1
				LEFT JOIN ContactCompanies cc ON a.IdCompany = cc.IdCompany
					AND @IncludeCompanyDetails = 1
				WHERE a.Active = 1
					AND (',' + @IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR, a.IdParentContact) + ',%')
					AND a.SubscribedToEmails = 1 --Contact didn't unsubscribe
					AND NOT EXISTS (
						SELECT *
						FROM dbo.Configuration_UnSubscribedEmails WITH (NOLOCK)
						WHERE IdWebsite = @IdWebsite
							AND Email = ce.Email
							AND (
								Idagent = @IdAgent
								OR ISNULL(IdAgent, '') = ''
								)
						)
				) X
			WHERE ContactOrder = 1
			ORDER BY ContactName ASC
		END
		ELSE
		BEGIN
			SELECT IdContact
				,IdAgent
				,ContactEmail
				,Tag
				,ExtraInfo
				,ContactName
				,ContactFirstName
				,AgentEmail
				,AgentName
				,AgentFirstName
				,AgentNameFirst
				,AgentNameLast
				,AgentPhonePrimary
				,AgentPhoneOffice
				,AgentPhoto
				,AgentUrl
				,AgentTitle
				,AgentDesignation
				,OfficeName
				,BrokerPhone
				,BrokerEmail
				,BrokerOfficeName
				,MobileAppCode
			FROM (
				SELECT IdContact = a.IdContact
					,IdAgent = a.IdAgent
					,ContactEmail = ce.Email
					,Tag = STUFF((
							SELECT ',' + CT.Tag
							FROM ContactTag CT
							WHERE CT.IdContact = a.IdContact
								AND ISNULL(CT.Active, 1) = 1
							FOR XML PATH('')
							), 1, 1, '')
					,ExtraInfo = a.ExtraInfo
					,
					-- For token purpose
					ContactName = ISNULL(a.FirstName, '') + ' ' + ISNULL(a.LastName, '')
					,IdContactGroup = a.IdContactGroup
					,ContactFirstName = ISNULL(a.FirstName, '')
					,AgentEmail = CASE 
						WHEN ISNULL(ap.ContactEmail, '') LIKE '%_@_%._%'
							THEN ap.ContactEmail
						WHEN b.IdAgent IS NULL
							THEN @AccountPrimaryContactEmail
						ELSE b.AgentEmail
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
							THEN @AccountPrimaryContactPhone
						ELSE ISNULL(b.AgentPhonePrimary, b.AgentPhoneMobile)
						END
					,AgentPhoneOffice = CASE 
						WHEN b.IdAgent IS NULL
							THEN @AccountPrimaryContactPhone
						ELSE b.AgentPhoneOffice
						END
					,AgentPhoto = CASE 
						WHEN b.IdAgent IS NULL
							THEN @AccountLogo
						ELSE b.AgentPhoto
						END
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
					,ContactOrder = ROW_NUMBER() OVER (
						PARTITION BY a.IdContact ORDER BY (
								CASE 
									WHEN (b.IdAgent IS NOT NULL)
										AND b.AgentUrl LIKE '%http://%'
										THEN 1
									WHEN (b.IdAgent IS NOT NULL)
										AND b.AgentUrl NOT LIKE '%http://%'
										THEN 2
									ELSE 3
									END
								)
							,b.AgentURL
						)
					,OfficeName = ISNULL(cp.AccountName, '')
					,BrokerPhone = ISNULL(CAT.PrimaryContactPhone1, @AccountPrimaryContactPhone)
					,BrokerEmail = ISNULL(CAT.PrimaryContactEmail, @AccountPrimaryContactEmail)
					,BrokerOfficeName = CASE 
						WHEN CP.IdAccountGroup = 10
							AND dbo.udf_CRM_GetPrimaryAccount(CP.IdAccountGroup, CP.IdAccount) = 601
							THEN ''
						ELSE CP.AccountName
						END
					,MobileAppCode = ISNULL(AD.MobileAppCode, '')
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
				FROM dbo.Contact a WITH (NOLOCK)
				LEFT JOIN dbo.Cache_Agent b WITH (NOLOCK) ON ISNULL(@IdAgent, a.IdAgent) = b.IdAgent --Use @IdAgent's info for sender when not NULL
					AND b.IdWebsite = @IdWebsite --Agent is distinct by IdWebsite level
				LEFT JOIN dbo.ContactGroup c WITH (NOLOCK) ON a.IdContactGroup = c.IdContactGroup
				--LEFT JOIN dbo.Cache_Agent ca
				--ON a.IdAgent=ca.IdAgent
				LEFT JOIN dbo.Cache_ParentAccounts cp WITH (NOLOCK) ON b.IdAccountGroup = cp.IdAccountGroup
					AND b.IdAccount = cp.IdAccount
				LEFT JOIN dbo.[vw_AppUser_AppUserContexts] ap WITH (NOLOCK) ON b.IdAccountGroup = ap.IdAccountGroup
					AND b.IdAccount = ap.IdAccount
					AND b.IdAgent = ap.IdAgent
				LEFT JOIN dbo.#Cache_Agent_ContactInfo_Temp CAT ON CAT.IdAccount = Cp.IdAccount
					AND CAT.IdAccountGroup = Cp.IdAccountGroup
				LEFT JOIN [dbo].AgentDesignation AD ON b.IdAgent = AD.IdAgent
					AND AD.IdWebsite = @IdWebsite
				--LEFT JOIN US_Abbreviations Us
				--		ON CAT.AccountAddressState = Us.[state]		
				LEFT JOIN ContactEmails ce ON a.IdContact = ce.IdContact
					AND ce.[Primary] = 1
				LEFT JOIN ContactPhones cp1 ON a.IdContact = cp1.IdContact
					AND cp1.[Primary] = 1
				LEFT JOIN ContactCompanies cc ON a.IdCompany = cc.IdCompany
					AND @IncludeCompanyDetails = 1
				WHERE a.Active = 1
					AND (',' + @IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR, a.IdContact) + ',%')
					AND a.SubscribedToEmails = 1 --Contact didn't unsubscribe
					AND NOT EXISTS (
						SELECT *
						FROM dbo.Configuration_UnSubscribedEmails WITH (NOLOCK)
						WHERE IdWebsite = @IdWebsite
							AND Email = ce.Email
							AND (
								Idagent = @IdAgent
								OR ISNULL(IdAgent, '') = ''
								)
						)
				) X
			WHERE ContactOrder = 1
			ORDER BY ContactName ASC
		END
	END

	--------------------------------------------------------------------------------------
	-- Mode 3: For Email alert to generate contact context without IdAccount / IdAccountGroup
	--------------------------------------------------------------------------------------
	IF @Mode = 3
	BEGIN
		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
		FROM Contact WITH (NOLOCK)
		WHERE IdContact IN (
				SELECT Value
				FROM dbo.Split(@IdContacts, ',')
				)

		IF @IdAccountGroup IS NOT NULL
			AND @IdAccount IS NOT NULL
		BEGIN
			SELECT @AccountName = CASE 
					WHEN @IdAccountGroup = 514
						THEN 'Berkshire Hathaway HomeServices New Jersey Properties'
					ELSE a.AccountName
					END
				,@AccountLogo = ISNULL(b.BrokerPhoto, ISNULL(a.AccountLogo, ''))
				,@AccountPrimaryContactEmail = ISNULL(a.PrimaryContactEmail, 'crm@gabriels.net')
				,@AccountPrimaryContactPhone = COALESCE(a.PrimaryContactPhone1, a.PrimaryContactPhone2, '')
				,@IdWebsite = a.IdWebsite
				,@WebsiteUrl = ISNULL(a.WebsiteUrl, '')
			FROM dbo.Cache_ParentAccounts a WITH (NOLOCK)
			LEFT JOIN dbo.Configuration_Feature b WITH (NOLOCK) ON (
					a.IdAccount = b.IdAccount
					OR b.IdAccount = 0
					)
				AND a.IdAccountGroup = b.IdAccountGroup
			WHERE a.IdAccount = @IdAccount
				AND a.IdAccountGroup = @IdAccountGroup

			SELECT IdContact
				,IdAgent
				,ContactEmail
				,Tag
				,ExtraInfo
				,ContactName
				,ContactFirstName
				,AgentEmail
				,AgentName
				,AgentFirstName
				,AgentPhonePrimary
				,AgentPhoneOffice
				,AgentPhoto
				,AgentUrl
				,AgentTitle
				,AgentDesignation
			FROM (
				SELECT DISTINCT IdContact = a.IdContact
					,IdAgent = a.IdAgent
					,ContactEmail = ce.Email
					,Tag = STUFF((
							SELECT ',' + CT.Tag
							FROM ContactTag CT
							WHERE CT.IdContact = a.IdContact
								AND ISNULL(CT.Active, 1) = 1
							FOR XML PATH('')
							), 1, 1, '')
					,ExtraInfo = a.ExtraInfo
					,
					-- For token purpose
					ContactName = ISNULL(a.FirstName, '') + ' ' + ISNULL(a.LastName, '')
					,ContactFirstName = ISNULL(a.FirstName, '')
					,AgentEmail = CASE 
						WHEN b.IdAgent IS NULL
							THEN @AccountPrimaryContactEmail
						ELSE b.AgentEmail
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
					,AgentPhonePrimary = CASE 
						WHEN b.IdAgent IS NULL
							THEN @AccountPrimaryContactPhone
						ELSE ISNULL(b.AgentPhonePrimary, b.AgentPhoneMobile)
						END
					,AgentPhoneOffice = CASE 
						WHEN b.IdAgent IS NULL
							THEN @AccountPrimaryContactPhone
						ELSE b.AgentPhoneOffice
						END
					,AgentPhoto = CASE 
						WHEN b.IdAgent IS NULL
							THEN @AccountLogo
						ELSE b.AgentPhoto
						END
					,AgentUrl = CASE 
						WHEN b.IdAgent IS NULL
							THEN 'http://' + @WebsiteUrl
						ELSE CASE 
								WHEN b.AgentUrl LIKE '%http://%'
									THEN b.AgentUrl
								ELSE 'http://' + @WebsiteUrl + '/associate/' + CONVERT(VARCHAR, @IdWebsite) + '-a-' + ISNULL(@IdAgent, a.IdAgent)
								END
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
					,ContactOrder = ROW_NUMBER() OVER (
						PARTITION BY a.IdContact ORDER BY (
								CASE 
									WHEN (b.IdAgent IS NOT NULL)
										AND b.AgentUrl LIKE '%http://%'
										THEN 1
									WHEN (b.IdAgent IS NOT NULL)
										AND b.AgentUrl NOT LIKE '%http://%'
										THEN 2
									ELSE 3
									END
								)
							,b.AgentURL
						)
				FROM dbo.Contact a WITH (NOLOCK)
				LEFT JOIN dbo.Cache_Agent b WITH (NOLOCK) ON ISNULL(@IdAgent, a.IdAgent) = b.IdAgent --Use @IdAgent's info for sender when not NULL
					AND b.IdWebsite = @IdWebsite
				LEFT JOIN ContactEmails ce ON a.IdContact = ce.IdContact
					AND ce.[Primary] = 1
				LEFT JOIN ContactPhones cp1 ON a.IdContact = cp1.IdContact
					AND cp1.[Primary] = 1
				LEFT JOIN ContactCompanies cc ON a.IdCompany = cc.IdCompany
					AND @IncludeCompanyDetails = 1 --Agent is distinct by IdWebsite level
				WHERE a.Active = 1
					AND (',' + @IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR, a.IdContact) + ',%')
					AND a.SubscribedToEmails = 1 --Contact didn't unsubscribe
					AND NOT EXISTS (
						SELECT *
						FROM dbo.Configuration_UnSubscribedEmails WITH (NOLOCK)
						WHERE IdWebsite = @IdWebsite
							AND Email = ce.Email
							AND (
								Idagent = @IdAgent
								OR ISNULL(IdAgent, '') = ''
								)
						)
				) X
			WHERE ContactOrder = 1
			ORDER BY ContactName ASC
		END
	END
			--------------------------------------------------------------------------------------
			---- Update Cache Signature
			----------------------------------------------------------------------------------------
			--IF (@Mode IN (1,2)
			--		AND @IdAccountGroup IS NOT NULL
			--		AND @IdAccount IS NOT NULL)
			--	BEGIN
			--		DECLARE @Signature VARCHAR(500) = NEWID()
			--		--Update Signature
			--		EXEC usp_Utility_UpdateCacheSignature
			--				@IdAccountGroup = @IdAccountGroup,
			--				@IdAccount = @IdAccount,
			--				@IdAgent = @IdAgent,
			--				@IdCacheType = 200,			--Contact Type
			--				@Signature = @Signature
			--		SELECT @Signature AS [Signature]
			--	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_GetContacts]
	TO [crm]