SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsDetailsByIds') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsDetailsByIds
GO

CREATE  PROCEDURE [dbo].[usp_CRM_GetAgentsDetailsByIds] @IdWebsite INT
	,@IdAgents NVarCharTVP READONLY
AS
BEGIN
	DECLARE @WebsiteUrl VARCHAR(500)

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
		,AgentPhonePrimary = a.AgentPhonePrimary
		,AgentPhoneOffice = a.AgentPhoneOffice
		,AgentPhoneMobile = CASE 
			WHEN ISNULL(b.ContactMobile, '') = ''
				THEN a.AgentPhoneMobile
			ELSE b.ContactMobile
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
				THEN 'http://' + @WebsiteUrl + '/associate/' + CONVERT(VARCHAR, @IdWebsite) + '-a-' + a.IdAgent
			ELSE ''
			END
		,AgentProfile = a.AgentProfile		
		,AgentTitle = a.AgentTitle
		,AgentDesignation = a.AgentDesignation
		,AgentAddressHTML = REPLACE(REPLACE(ISNULL(a.AccountAddress1 + ' <br/>', '') + ISNULL(' ' + a.AccountAddress2 + ' <br/>', '') + dbo.udf_InitCap(ISNULL(a.AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(a.AccountAddressState + ' ', ' ')) + ISNULL(a.AccountAddressZip, ''), ', ,', ','), ',.', '.')
		,AgentAddress = REPLACE(REPLACE(REPLACE(ISNULL(a.AccountAddress1 + ' ', '') + ISNULL(a.AccountAddress2 + ' ', '') + dbo.udf_InitCap(ISNULL(a.AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(a.AccountAddressState + ' ', ' ')) + ISNULL(a.AccountAddressZip, ''), ', ,', ','), ',.', '.'), '  ', ' ')
		,AgentAddress1 = a.AccountAddress1
		,AgentAddress2 = a.AccountAddress2
		,AgentAddressCity = a.AccountAddressCity
		,AgentAddressState = a.AccountAddressState
		,AgentAddressZip = a.AccountAddressZip
		,AgentAddressCountry = a.AccountAddressCountry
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
		,AgentOfficeAccountWebsiteUrl = ISNULL(d.LocalSiteURL,'')
		,TeamName = ISNULL(a.TeamName,'')
		,AgentPhoneBroker = ca.AgentPhoneBroker
	FROM dbo.Cache_Agent_ContactInfo a WITH (NOLOCK)
	INNER JOIN Cache_Agent ca WITH (NOLOCK) ON a.IdAgent = ca.IdAgent		
	INNER JOIN dbo.Cache_ParentAccounts d WITH (NOLOCK) ON a.IdAccount = d.IdAccount
		AND a.IdAccountGroup = d.IdAccountGroup
	LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON a.AccountAddressState = Us.[state]
	LEFT JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAgent = b.IdRecord
		AND a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
		AND b.Active = 'Y'
	LEFT JOIN dbo.AppUser_ProfileInfo API WITH (NOLOCK) ON b.IdAppUser = API.IdAppUser
	LEFT JOIN [dbo].AgentDesignation AD WITH (NOLOCK) ON a.IdAgent = AD.IdAgent
	LEFT JOIN dbo.Configuration_AgentData adc WITH (NOLOCK) ON a.IdWebsite = adc.IdWebsite
	WHERE (d.IdWebsite = @IdWebsite OR d.ClientIdWebSite = @IdWebsite)
		AND (
			b.RecordType=2
			OR b.RecordType IS NULL
			)
		AND a.IdAgent IN (
			SELECT Value
			FROM @IdAgents
			)
	ORDER BY a.AgentNameFirst
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsDetailsByIds
	TO [crm]