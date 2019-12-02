SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetAgentContactInfo') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetAgentContactInfo
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetAgentContactInfo] @AccountHierarchy VARCHAR(200)
	,@IdAgent VARCHAR(50)
AS
BEGIN

	SELECT a.IdWebsite
		,AgentPhoto = ISNULL(API.ProfileImageUrl, a.AgentPhoto)
		,AgentName = ISNULL(a.AgentNameFirst, '') + ' ' + ISNULL(a.AgentNameLast, '')
		,AgentEmail = CASE 
			WHEN ISNULL(b.ContactEmail, '') = ''
				THEN a.AgentEmail
			ELSE b.ContactEmail
			END
		,AgentPhonePrimary = a.AgentPhonePrimary
		,AgentPhoneOffice = a.AgentPhoneOffice
		,AgentPhoneMobile = CASE 
			WHEN ISNULL(b.ContactMobile, '') = ''
				THEN a.AgentPhoneMobile
			ELSE b.ContactMobile
			END
		,AgentFax = ISNULL(c.AgentFax, '')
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
			WHEN ISNULL(w.WebsiteUrl, '') <> ''
				THEN 'http://' + CONVERT(VARCHAR, w.WebsiteUrl) + '/associate/' + CONVERT(VARCHAR, a.IdWebsite) + '-a-' + a.IdAgent
			ELSE ''
			END
		,a.AgentProfile
		,a.AgentTitle
		,AgentDesignation = a.AgentDesignation
		,AgentAddressHTML = REPLACE(REPLACE(ISNULL(c.AccountAddress1 + ' <br/>', '') + ISNULL(' ' + c.AccountAddress2 + ' <br/>', '') + dbo.udf_InitCap(ISNULL(c.AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.AccountAddressState + ' ', ' ')) + ISNULL(c.AccountAddressZip, ''), ', ,', ','), ',.', '.')
		,BrokerAddress1 = c.AccountAddress1
		,BrokerAddressCity = c.AccountAddressCity
		,BrokerAddressState = c.AccountAddressState
		,BrokerAddressCountry = c.AccountAddressCountry
		,BrokerAddressZip = c.AccountAddressZip
		,FacebookUrl = ISNULL(c.FacebookUrl, b.FacebookUrl)
		,TwitterUrl = ISNULL(c.TwitterUrl, b.TwitterUrl)
		,InstagramUrl = ISNULL(c.InstagramUrl, b.InstagramUrl)
		,LinkedInUrl = ISNULL(c.LinkedInUrl, b.LinkedInUrl)
		,a.IdAgent
		,YoutubeUrl = c.YoutubeUrl
		,AgentAddress = REPLACE(REPLACE(REPLACE(ISNULL(c.AccountAddress1 + ' ', '') + ISNULL(c.AccountAddress2 + ' ', '') + dbo.udf_InitCap(ISNULL(c.AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.AccountAddressState + ' ', ' ')) + ISNULL(c.AccountAddressZip, ''),
							', ,', ','), ',.', '.'), '  ', ' ')
		,AgentNameFirst = a.AgentNameFirst
		,AgentNameLast = a.AgentNameLast
		,BrokerAddress2 = c.AccountAddress2
		,BrokerName = d.AccountName
		,BrokerOfficeName = d.WebsiteURL
		,BrokerPhone = c.PrimaryContactPhone1
		,BrokerEmail = c.PrimaryContactEmail
		,AgentDecodeSpokenLanguages = ISNULL(c.AgentDecodeSpokenLanguages, '')
		,MobileAppCode = ISNULL(AD.MobileAppCode, '')
	FROM dbo.Cache_Agent a WITH (NOLOCK)
	LEFT JOIN AppUser b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAgent = b.IdRecord
	LEFT JOIN Cache_Agent_ContactInfo c WITH (NOLOCK) ON a.IdAgent = c.IdAgent
		AND a.IdWebsite = c.IdWebsite
	LEFT JOIN dbo.AppUser_ProfileInfo API WITH (NOLOCK) ON b.IdAppUser = API.IdAppUser
	LEFT JOIN dbo.Configuration_AgentData adc WITH (NOLOCK) ON a.IdWebsite = adc.IdWebsite
	LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.AccountAddressState = Us.[state]
	INNER JOIN dbo.Cache_ParentAccounts d WITH (NOLOCK) ON a.IdAccount = d.IdAccount
		AND a.IdAccountGroup = d.IdAccountGroup
	LEFT JOIN [dbo].AgentDesignation AD WITH (NOLOCK) ON a.IdAgent = AD.IdAgent
	LEFT JOIN vw_CMS_WebsiteURLsPerId w WITH (NOLOCK) ON a.IdWebsite = w.IdWebsite AND w.IsDefault = 1
	WHERE a.AccountHierarchy = @AccountHierarchy
		AND a.IdAgent IN (
			SELECT a.Value
			FROM dbo.Split(@IdAgent, ',') a
			WHERE ISNULL(a.Value, '') <> ''
			)
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAgentContactInfo
	TO [crm]