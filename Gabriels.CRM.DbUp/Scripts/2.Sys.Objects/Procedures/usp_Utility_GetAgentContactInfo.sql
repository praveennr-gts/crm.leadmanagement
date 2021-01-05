SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetAgentContactInfo] @IdAgent VARCHAR(500)
AS
BEGIN
	DECLARE @IdClientAgents TABLE (
		Id INT IDENTITY(1, 1)
		,IdAgent VARCHAR(300)
		,IdWebsite INT
		,IdAgentClient VARCHAR(300)
		)

	INSERT INTO @IdClientAgents (
		IdAgent
		,IdWebsite
		,IdAgentClient
		)
	SELECT REPLACE(SUBSTRING(a.Value, CHARINDEX('a', a.value), LEN(a.value)), 'a-', '')
		,LEFT(a.value, CHARINDEX('-a-', a.Value) - 1)
		,a.Value
	FROM dbo.Split(@IdAgent, ',') a
	WHERE ISNULL(a.Value, '') <> ''

	SELECT DISTINCT a.IdWebsite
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
			WHEN ICA.IdWebsite = 598 AND a.Agenturl NOT LIKE 'http%'
						AND ISNULL(a.Agenturl, '') <> ''
						THEN 'http://' + a.Agenturl + '.' + SUBSTRING(ISNULL(VCW.WebsiteURL, ''), 5, LEN(ISNULL(VCW.WebsiteURL, '')))
			WHEN a.AgentUrl LIKE '%http://%'
				OR a.AgentUrl LIKE '%https://%'
				THEN a.AgentUrl
			WHEN ISNULL(adc.AgentUrlAppendValue, '') <> ''
				AND ISNULL(a.AgentUrl, '') <> ''
				THEN 'http://' + a.AgentUrl + adc.AgentUrlAppendValue
			WHEN ISNULL(ICA.IdWebsite, '') <> ''
				THEN 'http://' + VCW.WebsiteUrl + '/associate/' + CAST(ICA.IdWebsite AS VARCHAR) + '-a-' + a.IdAgent
			ELSE ''
			END
		,a.AgentProfile
		,a.AgentTitle
		,AgentDesignation = a.AgentDesignation
		,AgentAddressHTML = REPLACE(REPLACE(ISNULL(c.AccountAddress1 + ' <br/>', '') + ISNULL(' ' + c.AccountAddress2 + ' <br/>', '') + dbo.udf_InitCap(ISNULL(c.AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.AccountAddressState + ' ', ' ')) + ISNULL(c.AccountAddressZip, ''), ', ,', ','), ',.', '.')
		,AgentAddress1 = c.AccountAddress1
		,AgentAddressCity = c.AccountAddressCity
		,AgentAddressState = c.AccountAddressState
		,AgentAddressCountry = c.AccountAddressCountry
		,AgentAddressZip = c.AccountAddressZip
		,FacebookUrl = COALESCE(c.FacebookUrl, b.FacebookUrl, CWS.FacebookUrl)
		,TwitterUrl = COALESCE(c.TwitterUrl, b.TwitterUrl, CWS.TwitterUrl)
		,InstagramUrl = COALESCE(c.InstagramUrl, b.InstagramUrl, CWS.InstagramUrl)
		,LinkedInUrl = COALESCE(c.LinkedInUrl, b.LinkedInUrl, CWS.LinkedInUrl)
		,ICA.IdAgentClient AS AgentId
		,YoutubeUrl = c.YoutubeUrl
		,AgentAddress = REPLACE(REPLACE(REPLACE(ISNULL(c.AccountAddress1 + ' ', '') + ISNULL(c.AccountAddress2 + ' ', '') + dbo.udf_InitCap(ISNULL(c.AccountAddressCity + ', ', '')) + COALESCE(Us.Abbreviation + ' ', ISNULL(c.AccountAddressState + ' ', ' ')) + ISNULL(c.AccountAddressZip, ''), ', ,', ','), ',.', '.'), '  ', ' ')
		,AgentNameFirst = a.AgentNameFirst
		,AgentNameLast = a.AgentNameLast
		,AgentAddress2 = c.AccountAddress2
		,BrokerName = d.AccountName
		,BrokerOfficeName = d.WebsiteURL
		,BrokerPhone = c.PrimaryContactPhone1
		,BrokerEmail = c.PrimaryContactEmail
		,AgentDecodeSpokenLanguages = ISNULL(c.AgentDecodeSpokenLanguages, '')
		,MobileAppCode = ISNULL(AD.MobileAppCode, '')
		,AgentOfficeAccountWebsiteUrl = ISNULL(d.LocalSiteURL,'')
		,TeamName = ISNULL(a.TeamName,'')
		,AgentPhoneBroker = a.AgentPhoneBroker
		,ProfileRoundelImageUrl = ISNULL(api.ProfileRoundelImageUrl, api.ProfileImageUrl)
		,[Year] = DATEPART(YYYY, GETDATE())
	FROM dbo.Cache_Agent a WITH (NOLOCK)
	LEFT JOIN vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAccount = b.IdAccount
		AND a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAgent = b.IdAgent
		AND b.Active = 'Y'
	LEFT JOIN Cache_Agent_ContactInfo c WITH (NOLOCK) ON a.IdAgent = c.IdAgent
		AND a.IdWebsite = c.IdWebsite
	LEFT JOIN dbo.AppUser_ProfileInfo API WITH (NOLOCK) ON b.IdAppUser = API.IdAppUser
	LEFT JOIN dbo.Configuration_AgentData adc WITH (NOLOCK) ON a.IdWebsite = adc.IdWebsite
	LEFT JOIN US_Abbreviations Us WITH (NOLOCK) ON c.AccountAddressState = Us.[state]
	INNER JOIN dbo.Cache_ParentAccounts d WITH (NOLOCK) ON a.IdAccount = d.IdAccount
		AND a.IdAccountGroup = d.IdAccountGroup
	LEFT JOIN [dbo].AgentDesignation AD WITH (NOLOCK) ON a.IdAgent = AD.IdAgent
	INNER JOIN @IdClientAgents ICA ON a.IdAgent = ICA.IdAgent
		AND a.IdWebsite = ICA.IdWebsite
	LEFT JOIN dbo.vw_CMS_WebsiteURLsPerId VCW ON VCW.IdWebsite = ICA.IdWebsite
		AND VCW.IsDefault = 1
	LEFT JOIN dbo.Configuration_Website_Settings CWS ON a.IdWebsite = CWS.IdWebsite
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetAgentContactInfo
	TO [crm]