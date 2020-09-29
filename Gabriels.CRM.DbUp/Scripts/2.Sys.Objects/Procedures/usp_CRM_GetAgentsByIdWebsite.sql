
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsByIdWebsite') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsByIdWebsite
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentsByIdWebsite] 
	@IdWebsite INT
AS
BEGIN

	--05/12/15: CLM-1103 - Return largest IdTeam value for each Agent only


	DECLARE @WebsiteUrl VARCHAR(500)
	
	SELECT		
		@WebsiteUrl	= ISNULL(WebsiteUrl, '')
	FROM dbo.Cache_ParentAccounts
	WHERE IdWebsite = @IdWebsite

	IF @IdWebsite IN(288,398,561)
	BEGIN

	SELECT * INTO #Cache_Agent_ContactInfo_Temp 
	FROM Cache_Agent_ContactInfo 
	WHERE IdWebsite IN(288,398,561)

	SELECT
		AdminGroup				= a.AdminGroup,
		IdAccount				= a.IdAccount,
		IdAccountGroup			= a.IdAccountGroup,
		IdWebsite				= a.IdWebsite,
		IdAgent					= LOWER(a.IdAgent),
		AgentNameFirst			= a.AgentNameFirst,
		AgentNameLast			= a.AgentNameLast,
		AgentEmail				= a.AgentEmail,
		AgentPhoto				= a.AgentPhoto,
		AgentPhonePrimary		= a.AgentPhonePrimary,
		AgentPhoneOffice		= a.AgentPhoneOffice,
		AgentPhoneMobile		= a.AgentPhoneMobile,
		AgentUrl				= CASE WHEN a.AgentUrl LIKE '%http://%'
											THEN a.AgentUrl
									   WHEN ISNULL(@WebsiteUrl,'') <> ''
											THEN 'http://' + @WebsiteUrl + '/associate/' + CONVERT(VARCHAR, a.IdWebsite) + '-a-' + a.IdAgent
									   ELSE '' END,
		AgentProfile			= a.AgentProfile,
		AuthenticationToken		= ISNULL(b.AuthenticationToken, ''),
		IdTeam					= ISNULL((SELECT MAX(x.IdTeam)
										  FROM dbo.Team x
												INNER JOIN TeamAgentAssociation y
													ON x.IdTeam = y.IdTeam
										  WHERE x.IdAccountGroup = a.IdAccountGroup
											AND x.IdAccount = a.IdAccount
											AND y.IdAgent = a.IdAgent),0),
		AgentTitle				= a.AgentTitle,
		AgentDesignation		= a.AgentDesignation,
		AgentAddressHTML		= REPLACE(REPLACE(REPLACE(ISNULL(a.AccountAddress1 + ',<br/>','')
										+ ISNULL(' '+a.AccountAddress2 + '<br/>','')
										+ dbo.udf_InitCap(ISNULL(a.AccountAddressCity + ', ',''))
										+ ISNULL(Us.Abbreviation + ' ',ISNULL(a.AccountAddressState + ' ',''))
										+ ISNULL(a.AccountAddressZip ,''),
										--+ ISNULL(c.AccountAddressCountry + '.',''),
								', ,', ','),
								',.', '.'),' <br/>',''),
		BrokerAddress1			= a.AccountAddress1,
		BrokerAddress2			= a.AccountAddress2,
		BrokerAddressCity		= a.AccountAddressCity,
		BrokerAddressState		= a.AccountAddressState,
		BrokerAddressZip		= a.AccountAddressZip,
		BrokerAddressCountry	= a.AccountAddressCountry,
		BrokerName				= d.AccountName,
		BrokerOfficeName		= d.WebsiteURL,
		BrokerPhone				= a.PrimaryContactPhone1,
		BrokerEmail				= a.PrimaryContactEmail,	
	    IdNotificationPreference = b.IdNotificationPreference
	FROM dbo.#Cache_Agent_ContactInfo_Temp a
		INNER JOIN dbo.Cache_ParentAccounts d
			ON a.IdAccount = d.IdAccount
				AND a.IdAccountGroup = d.IdAccountGroup
		LEFT JOIN US_Abbreviations Us
					ON a.AccountAddressState = Us.[state]
		LEFT JOIN dbo.vw_AppUser_AppUserContexts b
			ON a.IdAgent = b.IdAgent
				AND a.IdAccount = b.IdAccount
				AND a.IdAccountGroup = b.IdAccountGroup
				AND b.RecordType = 2
				AND b.Active = 'Y'
	WHERE a.IdWebsite IN(288,398,561)				
	ORDER BY a.AgentNameFirst

	END

	ELSE
	BEGIN

	SELECT * INTO #Cache_Agent_ContactInfo_Temp1 
	FROM Cache_Agent_ContactInfo 
	WHERE IdWebsite=@IdWebsite

	SELECT
		AdminGroup				= a.AdminGroup,
		IdAccount				= a.IdAccount,
		IdAccountGroup			= a.IdAccountGroup,
		IdWebsite				= a.IdWebsite,
		IdAgent					= LOWER(a.IdAgent),
		AgentNameFirst			= a.AgentNameFirst,
		AgentNameLast			= a.AgentNameLast,
		AgentEmail				= a.AgentEmail,
		AgentPhoto				= a.AgentPhoto,
		AgentPhonePrimary		= a.AgentPhonePrimary,
		AgentPhoneOffice		= a.AgentPhoneOffice,
		AgentPhoneMobile		= a.AgentPhoneMobile,
		AgentUrl				= CASE WHEN a.AgentUrl LIKE '%http://%'
											THEN a.AgentUrl
									   WHEN ISNULL(@WebsiteUrl,'') <> ''
											THEN 'http://' + @WebsiteUrl + '/associate/' + CONVERT(VARCHAR, @IdWebsite) + '-a-' + a.IdAgent
									   ELSE '' END,
		AgentProfile			= a.AgentProfile,
		AuthenticationToken		= ISNULL(b.AuthenticationToken, ''),
		IdTeam					= ISNULL((SELECT MAX(x.IdTeam)
										  FROM dbo.Team x
												INNER JOIN TeamAgentAssociation y
													ON x.IdTeam = y.IdTeam
										  WHERE x.IdAccountGroup = a.IdAccountGroup
											AND x.IdAccount = a.IdAccount
											AND y.IdAgent = a.IdAgent),0),
		AgentTitle				= a.AgentTitle,
		AgentDesignation		= a.AgentDesignation,
		AgentAddressHTML		= REPLACE(REPLACE(REPLACE(ISNULL(a.AccountAddress1 + ',<br/>','')
										+ ISNULL(' '+a.AccountAddress2 + '<br/>','')
										+ dbo.udf_InitCap(ISNULL(a.AccountAddressCity + ', ',''))
										+ ISNULL(Us.Abbreviation + ' ',ISNULL(a.AccountAddressState + ' ',''))
										+ ISNULL(a.AccountAddressZip ,''),
										--+ ISNULL(c.AccountAddressCountry + '.',''),
								', ,', ','),
								',.', '.'),' <br/>',''),
		BrokerAddress1			= a.AccountAddress1,
		BrokerAddress2			= a.AccountAddress2,
		BrokerAddressCity		= a.AccountAddressCity,
		BrokerAddressState		= a.AccountAddressState,
		BrokerAddressZip		= a.AccountAddressZip,
		BrokerAddressCountry	= a.AccountAddressCountry,
		BrokerName				= d.AccountName,
		BrokerOfficeName		= d.WebsiteURL,
		BrokerPhone				= a.PrimaryContactPhone1,
		BrokerEmail				= a.PrimaryContactEmail,	
	    IdNotificationPreference = b.IdNotificationPreference
	FROM dbo.#Cache_Agent_ContactInfo_Temp1 a
		INNER JOIN dbo.Cache_ParentAccounts d
			ON a.IdAccount = d.IdAccount
				AND a.IdAccountGroup = d.IdAccountGroup
		LEFT JOIN US_Abbreviations Us
					ON a.AccountAddressState = Us.[state]
		LEFT JOIN dbo.vw_AppUser_AppUserContexts b
			ON a.IdAgent = b.IdAgent
				AND a.IdAccount = b.IdAccount
				AND a.IdAccountGroup = b.IdAccountGroup
				AND b.RecordType = 2
				AND b.Active = 'Y'
	WHERE a.IdWebsite = @IdWebsite				
	ORDER BY a.AgentNameFirst

	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsByIdWebsite
	TO [crm]