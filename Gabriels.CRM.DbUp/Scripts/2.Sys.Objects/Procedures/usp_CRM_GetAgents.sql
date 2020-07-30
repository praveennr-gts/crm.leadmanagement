SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgents
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgents] @IdAgent VARCHAR(500) = NULL
	,@IdAccount INT = 0
	,@IdAccountGroup INT = 0
	,@Mode INT = 10 -- @Mode = 10 for Agent, @Mode = 20 for Staff
	,@IncludeAgentsWithoutUserAccounts BIT = 1
	,@IdAppuser INT = NULL
AS
BEGIN
	DECLARE @IdWebsite INT
		,@WebsiteUrl VARCHAR(500)
		,@IsPrimaryAccount BIT = 0
		,@AccessBrokerAgents BIT = 0
		,@AccountHierarchy NVARCHAR(200)

	IF EXISTS (
			SELECT TOP 1 1
			FROM AppUser_Contexts AC WITH (NOLOCK)
			INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
			INNER JOIN RolePermissions RP WITH (NOLOCK) ON ACR.IdRole = RP.IdRole
			INNER JOIN [Permissions] P WITH (NOLOCK) ON RP.IdPermission = P.IdPermission
			WHERE AC.IdAppUser = @IdAppuser
				AND P.[Key] = 'access-broker-agents' AND AC.IsDefault = 1
			)
		SET @AccessBrokerAgents = 1

	--05/12/15: CLM-1103 - Return largest IdTeam value for each Agent only	
	IF @IdAccount = 0
		AND @IdAccountGroup = 0
	BEGIN
		CREATE TABLE #Agents (
			OrderNo INT
			,IdAgent VARCHAR(50)
			)

		INSERT INTO #Agents
		SELECT a.Id
			,a.Value
		FROM dbo.Split(@IdAgent, ',') a
		WHERE ISNULL(a.Value, '') <> ''
		ORDER BY a.Id

		SELECT @IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
		FROM dbo.Cache_Agent WITH (NOLOCK)
		WHERE IdAgent IN (
				SELECT IdAgent
				FROM #Agents
				WHERE OrderNo = 1
				)
	END

	SELECT @IdWebsite = ClientIdWebSite
		,@WebsiteUrl = ISNULL(WebsiteUrl, '')
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = CASE 
			WHEN dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount) IN (
					517
					,3001
					)
				THEN 83246
			ELSE @IdAccount
			END

	SELECT *
	INTO #Cache_Agent_ContactInfo_Temp
	FROM Cache_Agent_ContactInfo WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite

	UPDATE #Cache_Agent_ContactInfo_Temp
	SET AccountAddress2 = NULL
	WHERE AccountAddress2 = ''

	SELECT IdAgent
	INTO #Cache_AgentTeamIdAgents
	FROM dbo.TeamAgentAssociation WITH (NOLOCK)
	WHERE IdTeam IN (
			SELECT a.IdTeam
			FROM dbo.TeamAgentAssociation a WITH (NOLOCK)
			INNER JOIN dbo.Team b WITH (NOLOCK) ON a.IdTeam = b.IdTeam
			WHERE a.IdAgent = @IdAgent
				AND a.IsTeamLeader = 'Y'
				AND b.IdAccountGroup = @IdAccountGroup --Assume IdAgent is unique for same IdAccountGroup
			)

	IF EXISTS (
			SELECT *
			FROM dbo.Configuration_WebsitePrimaryAccount WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		SET @IsPrimaryAccount = 1

	IF @IsPrimaryAccount = 1
	BEGIN
		IF @Mode = 10
			SELECT AdminGroup = a.AdminGroup
				,IdAccount = a.IdAccount
				,IdAccountGroup = a.IdAccountGroup
				,IdWebsite = a.IdWebsite
				,IdAgent = LOWER(a.IdAgent)
				,AgentNameFirst = a.AgentNameFirst
				,AgentNameLast = a.AgentNameLast
				,AgentEmail = CASE 
					WHEN ISNULL(b.ContactEmail, '') = ''
						THEN a.AgentEmail
					ELSE b.ContactEmail
					END
				,AgentPhoto = CASE 
					WHEN @IdWebsite = 470
						AND ISNULL(API.ProfileImageUrl, '') <> ''
						THEN API.ProfileImageUrl
					ELSE a.AgentPhoto
					END
				,AgentPhonePrimary = a.AgentPhonePrimary
				,AgentPhoneOffice = a.AgentPhoneOffice
				,AgentPhoneMobile = CASE 
					WHEN ISNULL(b.ContactMobile, '') = ''
						THEN a.AgentPhoneMobile
					ELSE b.ContactMobile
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
							B.ContactWebsite LIKE 'http://%'
							OR B.ContactWebsite LIKE 'www.%'
							OR B.ContactWebsite LIKE 'https://%'
							)
						THEN B.ContactWebsite
					WHEN a.AgentUrl LIKE '%http://%'
						OR a.AgentUrl LIKE '%https://%'
						THEN a.AgentUrl
					WHEN dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount) IN (
							517
							,689
							,3001
							,83246
							)
						AND ISNULL(a.AgentUrl, '') <> ''
						THEN 'http://' + a.AgentUrl + '.goldengatesir.com'
					WHEN dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup, @IdAccount) IN (887)
						AND ISNULL(a.AgentUrl, '') <> ''
						THEN 'http://' + a.AgentUrl + '.todaysothebysrealty.com'
					WHEN ISNULL(@WebsiteUrl, '') <> ''
						THEN 'http://' + @WebsiteUrl + '/associate/' + CONVERT(VARCHAR, (
									CASE 
										WHEN @IdWebsite IN (
												288
												,395
												,398
												)
											THEN 561
										ELSE @IdWebsite
										END
									)) + '-a-' + a.IdAgent
					ELSE ''
					END
				,AgentProfile = a.AgentProfile
				,AuthenticationToken = ISNULL(b.AuthenticationToken, '')
				,IdTeam = ISNULL((
						SELECT MAX(x.IdTeam)
						FROM dbo.Team x
						INNER JOIN TeamAgentAssociation y ON x.IdTeam = y.IdTeam
						WHERE x.IdAccountGroup = a.IdAccountGroup
							AND x.IdAccount = a.IdAccount
							AND y.IdAgent = a.IdAgent
						), 0)
				,AgentTitle = a.AgentTitle
				,AgentDesignation = a.AgentDesignation
				,AgentAddressHTML = REPLACE(REPLACE(ISNULL(a.AccountAddress1 + ' <br/>', '') + ISNULL(' ' + a.AccountAddress2 + ' <br/>', '') + dbo.udf_InitCap(ISNULL(a.AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(a.AccountAddressState + ' ', ' ')) + ISNULL(a.AccountAddressZip, ''),
						--+ ISNULL(REPLACE(REPLACE(c.AccountAddressCountry,'United States',''),'Cayman Islands','') + '.',''),
						', ,', ','), ',.', '.')
				,AgentAddress = REPLACE(REPLACE(REPLACE(ISNULL(a.AccountAddress1 + ' ', '') + ISNULL(a.AccountAddress2 + ' ', '') + dbo.udf_InitCap(ISNULL(a.AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(a.AccountAddressState + ' ', ' ')) + ISNULL(a.AccountAddressZip, ''),
							--+ ISNULL(REPLACE(REPLACE(c.AccountAddressCountry,'United States',''),'Cayman Islands','') + '.',''),
							', ,', ','), ',.', '.'), '  ', ' ')
				,BrokerAddress1 = a.AccountAddress1
				,BrokerAddress2 = a.AccountAddress2
				,BrokerAddressCity = a.AccountAddressCity
				,BrokerAddressState = a.AccountAddressState
				,BrokerAddressZip = a.AccountAddressZip
				,BrokerAddressCountry = a.AccountAddressCountry
				,BrokerName = d.AccountName
				,BrokerOfficeName = d.WebsiteURL
				,BrokerPhone = CASE 
					WHEN ISNULL(a.PrimaryContactPhone1, '') <> ''
						THEN a.PrimaryContactPhone1
					ELSE a.AgentPhoneOffice
					END
				,BrokerEmail = a.PrimaryContactEmail
				,IdNotificationPreference = ISNULL(b.IdNotificationPreference, 1)
				,AgentFax = ISNULL(a.AgentFax, '')
				,AgentDecodeSpokenLanguages = ISNULL(a.AgentDecodeSpokenLanguages, '')
				,MobileAppCode = ISNULL(AD.MobileAppCode, '')
				,Active = CASE 
					WHEN b.IdAppUser IS NULL
						THEN 0
					ELSE 1
					END
				,FacebookUrl = b.FacebookUrl
				,TwitterUrl = b.TwitterUrl
				,LinkedInUrl = b.LinkedInUrl
				,InstagramUrl = b.InstagramUrl
				,IdAppUser = ISNULL(b.IdAppUser, 0)
			FROM dbo.#Cache_Agent_ContactInfo_Temp a
			INNER JOIN dbo.Cache_ParentAccounts d WITH (NOLOCK) ON a.IdAccount = d.IdAccount
				AND a.IdAccountGroup = d.IdAccountGroup
			LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON a.AccountAddressState = Us.[state]
			LEFT JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAgent = b.IdRecord
				AND a.IdAccount = b.IdAccount
				AND a.IdAccountGroup = b.IdAccountGroup
				AND b.Active = 'Y'
			LEFT JOIN dbo.AppUser_ProfileInfo API WITH (NOLOCK) ON b.IdAppUser = API.IdAppUser
			LEFT JOIN [dbo].AgentDesignation AD WITH (NOLOCK) ON a.IdAgent = AD.IdAgent
			LEFT JOIN dbo.AppUser_Contexts AC WITH (NOLOCK) ON b.IdAppUser=Ac.IdAppUser AND AC.IsDefault = 1
			WHERE a.IdWebsite = @IdWebsite
				AND
				--AND (a.IdAgent = ISNULL(@IdAgent, a.IdAgent)
				(
					1 = CASE 
						WHEN ISNULL(@IdAgent, '') = ''
							THEN 1
						WHEN (',' + @IdAgent + ',') LIKE ('%,' + a.IdAgent + ',%')
							THEN 1
						ELSE 0
						END
					OR a.IdAgent IN (
						SELECT IdAgent
						FROM #Cache_AgentTeamIdAgents
						)
					OR @AccessBrokerAgents = 1
					)
				AND (
					AC.Name NOT IN ('City Realty Consultant','Clearing Center Consultant')
					OR AC.IdAppUserContext IS NULL
					)
				AND (
					(@IncludeAgentsWithoutUserAccounts = 1)
					OR (
						@IncludeAgentsWithoutUserAccounts = 0
						AND b.IdAppUser IS NOT NULL
						)
					)
			ORDER BY a.AgentNameFirst

		IF @Mode = 20
			SELECT IdAgent = 'STAFF-' + CONVERT(VARCHAR, a.IdAppUser)
				,AgentNameFirst = FirstName
				,AgentNameLast = LastName
				,AgentEmail = CASE 
					WHEN ISNULL(ContactEmail, '') <> ''
						THEN ContactEmail
					ELSE Email
					END
				,AgentPhoneMobile = CASE 
					WHEN ISNULL(ContactMobile, '') <> ''
						THEN ContactMobile
					ELSE ''
					END
				,AgentPhonePrimary = CASE 
					WHEN ISNULL(ContactMobile, '') <> ''
						THEN ContactMobile
					ELSE ''
					END
				,--Same value as mobile
				IdNotificationPreference = IdNotificationPreference
				,IdAppUser = ISNULL(a.IdAppUser, 0)
			FROM dbo.AppUser a WITH (NOLOCK)
			WHERE a.IdAccountGroup = @IdAccountGroup
				AND dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount) = @IdAccount
				AND a.RecordType = 3
			ORDER BY FirstName

		IF @Mode = 30
			SELECT IdAgent = 'AODAssistant-' + CONVERT(VARCHAR, a.IdAppUser)
				,AgentNameFirst = FirstName
				,AgentNameLast = LastName
				,AgentEmail = CASE 
					WHEN ISNULL(ContactEmail, '') <> ''
						THEN ContactEmail
					ELSE Email
					END
				,AgentPhoneMobile = CASE 
					WHEN ISNULL(ContactMobile, '') <> ''
						THEN ContactMobile
					ELSE ''
					END
				,AgentPhonePrimary = CASE 
					WHEN ISNULL(ContactMobile, '') <> ''
						THEN ContactMobile
					ELSE ''
					END
				,--Same value as mobile
				IdNotificationPreference = IdNotificationPreference
				,IdAppUser = ISNULL(a.IdAppUser, 0)
			FROM dbo.AppUser a WITH (NOLOCK)
			INNER JOIN AOD_Assistants aa WITH (NOLOCK) ON a.IdAppUser = aa.IdAppUser
			WHERE a.IdAccountGroup = @IdAccountGroup
				AND dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount) = @IdAccount
				AND a.Active = 'Y'
			ORDER BY FirstName
	END
	ELSE
	BEGIN
		IF @Mode = 10
			SELECT AdminGroup = a.AdminGroup
				,IdAccount = a.IdAccount
				,IdAccountGroup = a.IdAccountGroup
				,IdWebsite = a.IdWebsite
				,IdAgent = LOWER(a.IdAgent)
				,AgentNameFirst = a.AgentNameFirst
				,AgentNameLast = a.AgentNameLast
				,AgentEmail = CASE 
					WHEN ISNULL(b.ContactEmail, '') = ''
						THEN a.AgentEmail
					ELSE b.ContactEmail
					END
				,AgentPhoto = a.AgentPhoto
				,AgentPhonePrimary = a.AgentPhonePrimary
				,AgentPhoneOffice = a.AgentPhoneOffice
				,AgentPhoneMobile = CASE 
					WHEN ISNULL(b.ContactMobile, '') = ''
						THEN a.AgentPhoneMobile
					ELSE b.ContactMobile
					END
				,AgentUrl = CASE 
					WHEN a.AgentUrl LIKE '%http://%'
						THEN a.AgentUrl
					ELSE 'http://' + @WebsiteUrl + '/associate/' + CONVERT(VARCHAR, @IdWebsite) + '-a-' + a.IdAgent
					END
				,AgentProfile = a.AgentProfile
				,AuthenticationToken = ISNULL(b.AuthenticationToken, '')
				,IdTeam = ISNULL((
						SELECT MAX(x.IdTeam)
						FROM dbo.Team x
						INNER JOIN TeamAgentAssociation y ON x.IdTeam = y.IdTeam
						WHERE x.IdAccountGroup = a.IdAccountGroup
							AND x.IdAccount = a.IdAccount
							AND y.IdAgent = a.IdAgent
						), 0)
				,AgentTitle = a.AgentTitle
				,AgentDesignation = a.AgentDesignation
				,AgentAddressHTML = CASE 
					WHEN (@IdWebsite = 546)
						THEN ISNULL(a.AgentDesignation + ' <br/>', '') + REPLACE(REPLACE(ISNULL(a.AccountAddress1 + ' <br/>', '') + ISNULL(' ' + a.AccountAddress2 + ' <br/>', '') + dbo.udf_InitCap(ISNULL(a.AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(a.AccountAddressState + ' ', ' ')) + ISNULL(a.AccountAddressZip, ''),
									--+ ISNULL(REPLACE(REPLACE(c.AccountAddressCountry,'United States',''),'Cayman Islands','') + '.',''),
									', ,', ','), ',.', '.')
					ELSE REPLACE(REPLACE(ISNULL(a.AccountAddress1 + ' <br/>', '') + ISNULL(' ' + a.AccountAddress2 + ' <br/>', '') + dbo.udf_InitCap(ISNULL(a.AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(a.AccountAddressState + ' ', ' ')) + ISNULL(a.AccountAddressZip, ''),
								--+ ISNULL(REPLACE(REPLACE(c.AccountAddressCountry,'United States',''),'Cayman Islands','') + '.',''),
								', ,', ','), ',.', '.')
					END
				,AgentAddress = REPLACE(REPLACE(REPLACE(ISNULL(a.AccountAddress1 + ' ', '') + ISNULL(a.AccountAddress2 + ' ', '') + dbo.udf_InitCap(ISNULL(a.AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(a.AccountAddressState + ' ', ' ')) + ISNULL(a.AccountAddressZip, ''),
							--+ ISNULL(REPLACE(REPLACE(c.AccountAddressCountry,'United States',''),'Cayman Islands','') + '.',''),
							', ,', ','), ',.', '.'), '  ', ' ')
				,BrokerAddress1 = a.AccountAddress1
				,BrokerAddress2 = a.AccountAddress2
				,BrokerAddressCity = a.AccountAddressCity
				,BrokerAddressState = a.AccountAddressState
				,BrokerAddressZip = a.AccountAddressZip
				,BrokerAddressCountry = a.AccountAddressCountry
				,BrokerName = d.AccountName
				,BrokerOfficeName = d.WebsiteURL
				,BrokerPhone = a.PrimaryContactPhone1
				,BrokerEmail = a.PrimaryContactEmail
				,IdNotificationPreference = b.IdNotificationPreference
				,AgentFax = ISNULL(a.AgentFax, '')
				,AgentDecodeSpokenLanguages = ISNULL(a.AgentDecodeSpokenLanguages, '')
				,Active = CASE 
					WHEN b.IdAppUser IS NULL
						THEN 0
					ELSE 1
					END
				,FacebookUrl = b.FacebookUrl
				,TwitterUrl = b.TwitterUrl
				,LinkedInUrl = b.LinkedInUrl
				,InstagramUrl = b.InstagramUrl
				,IdAppUser = ISNULL(b.IdAppUser, 0)
			FROM dbo.#Cache_Agent_ContactInfo_Temp a
			INNER JOIN dbo.Cache_ParentAccounts d WITH (NOLOCK) ON a.IdAccount = d.IdAccount
				AND a.IdAccountGroup = d.IdAccountGroup
			LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON a.AccountAddressState = Us.[state]
			LEFT JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAgent = b.IdRecord
				AND a.IdAccount = b.IdAccount
				AND a.IdAccountGroup = b.IdAccountGroup
				AND b.Active = 'Y'
			LEFT JOIN dbo.AppUser_Contexts AC WITH (NOLOCK) ON b.IdAppUser=Ac.IdAppUser AND AC.IsDefault = 1
			WHERE (
					a.IdAccount = @IdAccount
					OR @IdAccount = 0
					OR d.AccountHierarchy LIKE @AccountHierarchy+'%'
					)
				AND a.IdAccountGroup = @IdAccountGroup
				AND (
					1 = CASE 
						WHEN ISNULL(@IdAgent, '') = ''
							THEN 1
						WHEN (',' + @IdAgent + ',') LIKE ('%,' + a.IdAgent + ',%')
							THEN 1
						ELSE 0
						END
					OR a.IdAgent IN (
						SELECT IdAgent
						FROM #Cache_AgentTeamIdAgents
						)
					OR @AccessBrokerAgents = 1
					)
				AND a.IdWebsite = @IdWebsite
				AND (
					AC.Name NOT IN ('City Realty Consultant','Clearing Center Consultant')
					OR AC.IdAppUserContext IS NULL
					)
				AND (
					(@IncludeAgentsWithoutUserAccounts = 1)
					OR (
						@IncludeAgentsWithoutUserAccounts = 0
						AND b.IdAppUser IS NOT NULL
						)
					)
			ORDER BY a.AgentNameFirst

		IF @Mode = 20
			SELECT IdAgent = 'STAFF-' + CONVERT(VARCHAR, a.IdAppUser)
				,AgentNameFirst = FirstName
				,AgentNameLast = LastName
				,AgentEmail = CASE 
					WHEN ISNULL(ContactEmail, '') <> ''
						THEN ContactEmail
					ELSE Email
					END
				,AgentPhoneMobile = CASE 
					WHEN ISNULL(ContactMobile, '') <> ''
						THEN ContactMobile
					ELSE ''
					END
				,AgentPhonePrimary = CASE 
					WHEN ISNULL(ContactMobile, '') <> ''
						THEN ContactMobile
					ELSE ''
					END
				,--Same value as mobile
				IdNotificationPreference = IdNotificationPreference
				,IdAppUser = ISNULL(a.IdAppUser, 0)
			FROM dbo.AppUser a WITH (NOLOCK)
			WHERE a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = @IdAccount
					OR @IdAccount = 0
					)
				AND a.RecordType = 3
			ORDER BY FirstName
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgents
	TO [crm]