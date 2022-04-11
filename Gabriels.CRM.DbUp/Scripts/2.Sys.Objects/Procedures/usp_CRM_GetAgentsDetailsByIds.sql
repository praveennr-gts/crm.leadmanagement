SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_GetAgentsDetailsByIds] @IdWebsite INT
	,@IdAgents NVarCharTVP READONLY
AS
BEGIN
	DECLARE @WebsiteUrl VARCHAR(500)

	CREATE TABLE #GetAgents (
		Id INT Identity(1, 1)
		,IdAgent VARCHAR(300)
		,WebsiteUrl VARCHAR(500)
		,IdWebsite INT
		,ClientIdWebsite INT
		)

	INSERT INTO #GetAgents (
		IdAgent
		,WebsiteUrl
		,IdWebsite
		,ClientIdWebsite
		)
	SELECT DISTINCT Value
		,c.WebsiteURL
		,@IdWebsite
		,c.ClientIdWebSite
	FROM @IdAgents a
	INNER JOIN Cache_Agent_ContactInfo b ON a.Value = b.IdAgent
	INNER JOIN Cache_ParentAccounts c ON b.IdAccount = c.IdAccount
		AND b.IdAccountGroup = c.IdAccountGroup

	SELECT @WebsiteUrl = ISNULL(WebsiteUrl, '')
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite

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
			WHEN adc.AgentPhotoTable = 'AppUser_ProfileInfo'
				AND ISNULL(API.ProfileImageUrl, '') <> ''
				THEN API.ProfileImageUrl
			ELSE a.AgentPhoto
			END
		,AgentPhonePrimary = CASE 
			WHEN a.IdAccountGroup = 680
				THEN ISNULL(b.PrimaryPhone, a.AgentPhonePrimary)
			ELSE a.AgentPhonePrimary
			END
		,AgentPhoneOffice = CASE 
				WHEN a.IdAccountGroup = 680
					AND PT.[Name] = 'Work'
					THEN ISNULL(b.PrimaryPhone, a.AgentPhoneOffice)
				WHEN a.IdAccountGroup = 680
					AND SPT.[Name] = 'Work'
					THEN ISNULL(b.SecondaryPhone, a.AgentPhoneOffice)
				ELSE a.AgentPhoneOffice
				END
		,AgentPhoneMobile = CASE 
				WHEN PT.[Name] = 'Mobile'
					AND a.IdAccountGroup = 680
					THEN b.PrimaryPhone
				WHEN SPT.[Name] = 'Mobile'
					AND a.IdAccountGroup = 680
					THEN b.SecondaryPhone
				WHEN ISNULL(b.PrimaryPhone, '') <> ''
					AND a.IdAccountGroup <> 680
					THEN b.PrimaryPhone
				ELSE a.AgentPhoneMobile
				END
		,AgentUrl = CASE 
			WHEN adc.AgentUrlTable = 'AppUser'
				AND (
					B.ContactWebsite LIKE 'http://%'
					OR B.ContactWebsite LIKE 'www.%'
					OR B.ContactWebsite LIKE 'https://%'
					)
				THEN B.ContactWebsite
			WHEN a.AgentUrl LIKE '%http://%'
				OR a.AgentUrl LIKE '%https://%'
				THEN a.AgentUrl
			WHEN ISNULL(adc.AgentUrlAppendValue, '') <> ''
				AND ISNULL(a.AgentUrl, '') <> ''
				THEN 'http://' + a.AgentUrl + adc.AgentUrlAppendValue
			WHEN ISNULL(@WebsiteUrl, '') <> ''
				THEN 'http://' + GA.WebsiteUrl + '/associate/' + CASE 
						WHEN (GA.IdWebsite <> GA.ClientIdWebsite)
							THEN CONVERT(VARCHAR, GA.ClientIdWebsite)
						ELSE CONVERT(VARCHAR, GA.IdWebsite)
						END + '-a-' + a.IdAgent
			ELSE ''
			END
		,AgentProfile = a.AgentProfile
		,AgentTitle = a.AgentTitle
		,AgentDesignation = a.AgentDesignation
		,AgentAddressHTML = REPLACE(REPLACE(ISNULL(ISNULL(a.AccountAddress1, AA.Address1) + ' <br/>', '') + ISNULL(' ' + ISNULL(a.AccountAddress2, AA.Address2) + ' <br/>', '') + dbo.udf_InitCap(ISNULL(Isnull(a.AccountAddressCity, aa.City) + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(isnull(a.AccountAddressState, aa.STATE) + ' ', ' ')) + ISNULL(isnull(a.AccountAddressZip, aa.zip), ''), ', ,', ','), ',.', '.')
		,AgentAddress = REPLACE(REPLACE(ISNULL(ISNULL(a.AccountAddress1, AA.Address1) + ' <br/>', '') + ISNULL(' ' + ISNULL(a.AccountAddress2, AA.Address2) + ' <br/>', '') + dbo.udf_InitCap(ISNULL(Isnull(a.AccountAddressCity, aa.City) + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(isnull(a.AccountAddressState, aa.STATE) + ' ', ' ')) + ISNULL(isnull(a.AccountAddressZip, aa.zip), ''), ', ,', ','), ',.', '.')
		,AgentAddress1 = ISNULL(a.AccountAddress1, AA.Address1)
		,AgentAddress2 = ISNULL(a.AccountAddress2, aa.Address2)
		,AgentAddressCity = ISNULL(a.AccountAddressCity, aa.City)
		,AgentAddressState = ISNULL(a.AccountAddressState, AA.STATE)
		,AgentAddressZip = ISNULL(a.AccountAddressZip, AA.Zip)
		,AgentAddressCountry = ISNULL(a.AccountAddressCountry, AA.Country)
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
		,AgentOfficeAccountWebsiteUrl = ISNULL(d.LocalSiteURL, '')
		,AgentOfficeAccountWebsiteUrlDomain = ISNULL(d.LocalSiteURL, '')
		,TeamName = ISNULL(a.TeamName, '')
		,AgentPhoneBroker = ca.AgentPhoneBroker
		,ProfileRoundelImageUrl = COALESCE(API.ProfileRoundelImageUrl, API.ProfileImageUrl, a.AgentPhoto)
		,[Year] = DATEPART(YYYY, GETDATE())
	FROM dbo.Cache_Agent_ContactInfo a WITH (NOLOCK)
	INNER JOIN Cache_Agent ca WITH (NOLOCK) ON a.IdAgent = ca.IdAgent
	INNER JOIN dbo.Cache_ParentAccounts d WITH (NOLOCK) ON a.IdAccount = d.IdAccount
		AND a.IdAccountGroup = d.IdAccountGroup
		AND d.ClientIdWebSite = a.IdWebsite
	LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON a.AccountAddressState = Us.[state]
	INNER JOIN dbo.vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAgent = b.IdAgent
		AND a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
		AND b.Active = 'Y'
	--AND b.DefaultContext = 1  
	LEFT JOIN dbo.AppUser_ProfileInfo API WITH (NOLOCK) ON b.IdAppUser = API.IdAppUser
	LEFT JOIN [dbo].AgentDesignation AD WITH (NOLOCK) ON a.IdAgent = AD.IdAgent
	LEFT JOIN dbo.Configuration_AgentData adc WITH (NOLOCK) ON a.IdWebsite = adc.IdWebsite
	LEFT JOIN AppUser_Addresses AA WITH (NOLOCK) ON AA.IdAppuser = b.IdAppuser
	LEFT JOIN #GetAgents GA ON a.IdAgent = GA.IdAgent
	LEFT JOIN Configuration_PhoneTypes PT ON PT.IdPhoneType=b.PrimaryPhoneType
	LEFT JOIN Configuration_PhoneTypes SPT ON SPT.IdPhoneType =b.SecondaryPhoneType
	WHERE (
			d.IdWebsite = @IdWebsite
			OR d.ClientIdWebSite = @IdWebsite
			)
		AND a.IdAgent IN (
			SELECT Value
			FROM @IdAgents
			)
	ORDER BY a.AgentNameFirst
END

GO

GRANT EXEC
	ON [dbo].[usp_CRM_GetAgentsDetailsByIds]
	TO [crm]