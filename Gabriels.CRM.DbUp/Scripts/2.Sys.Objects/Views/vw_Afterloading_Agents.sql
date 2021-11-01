SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[vw_Afterloading_Agents]
AS
SELECT 
		AdminGroup				= 'SIR',
		IdAccount				= a.IdAccount,
		IdAccountGroup			= a.IdAccountGroup,
		IdAgent					= a.IdAgent,
		IdWebSite				= b.IdWebSite,
		AgentNameFirst			= a.AgentNameFirst,
		AgentNameLast			= a.AgentNameLast,
		AgentEmail				= CASE WHEN b.IdWebsite = 352 AND a.AgentEmail2 LIKE '%@maltasothebysrealty.com'
											THEN a.AgentEmail2
									   WHEN b.IdWebsite = 328 AND a.AgentEmail2 LIKE '%@warrenlewis.com'
											THEN a.AgentEmail2
										WHEN b.IdWebsite = 274 AND a.AgentEmail2 LIKE '%_@klsir.com'
											THEN a.AgentEmail2
										WHEN b.IdWebsite = 258 AND a.AgentEmail2 LIKE '%_@atlantafinehomes.com'	
											THEN a.AgentEmail2
										WHEN b.Idwebsite = 279 AND a.AgentEmail2 LIKE '%_@ttrsir.com'
											THEN a.AgentEmail2
										WHEN b.IdWebsite = 436 AND a.AgentEmail2 LIKE '%_@carvillsir.com'
											THEN a.AgentEmail2
										WHEN b.IdWebsite = 470 AND a.AgentEmail2 LIKE '%_@venturesir.com'
											THEN a.AgentEmail2
										WHEN b.IdWebsite = 198 AND a.AgentEmail2 LIKE '%_@sothebysrealty.com'
											THEN a.AgentEmail2		
										ELSE ISNULL(a.AgentEmail1, a.AgentEmail2) END,
        AgentEmail2             = a.AgentEmail2,
		AgentPhoto				= a.AgentPhoto,
		AgentPhonePrimary		= a.AgentPhonePrimary,
		AgentPhoneOffice		= a.AgentPhoneOffice,
		AgentPhoneMobile		= a.AgentPhoneMobile,
		AgentUrl				= b.AgentSubDomain_Web,
		AgentProfile			= a.AgentProfile,
		AgentTitle				= a.AgentTitle,
		AgentDesignation		= REPLACE(c.[Value],'^','; '),
		AgentFax				= a.AgentFax,
		AgentDecodeSpokenLanguages = REPLACE(d.[Value],'^','; '),
		GTSAgentId				= a.GTSAgentId,
		ExternalLinkHandler     = a.ExternalLinkHandler,
		VideoSlides				= '',
		IdTeam					= a.IdTeam,
		CodeAgentType	        = a.CodeAgentType,
		IdAgentForeignKey		= a.IdAgentForeignKey,
		AgentPhoneBroker		= a.AgentPhoneBroker,
		AgentAddressCity		= a.AgentAddressCity, 
		AgentAddressState		= a.AgentAddressState, 
		AgentCountry			= a.AgentCountry,
		AgentLogo 				= a.AgentLogo,
		AgentAddress1 			= a.AgentAddress1,
		AgentAddress2 			= a.AgentAddress2,
		AgentAddressZip 		= a.AgentAddressZip,

		AgentAddressNeighborhood = a.AgentAddressNeighborhood,
		AgentPhoneHome	 		= a.AgentPhoneHome
	FROM [ext].[vw_SIR_Agents] a
		INNER JOIN [ext].[vw_SIR_Endeca_AgentsByIdWebsite] b 
			ON CAST(a.IdAccountGroup AS VARCHAR) + '-a-' + a.IdAgent = b.IdAgent
		LEFT JOIN [ext].[vw_SIR_Endeca_AgentsCategoryValues_ByIdWebsite] c
			ON a.IdAccountGroup = c.IdAccountGroup
				AND b.IdAgent_Web = c.IdAgent_Web
				AND c.FieldName = 'DecodeAgentDesignations'
		LEFT JOIN [ext].[vw_SIR_Endeca_AgentsCategoryValues_ByIdWebsite] d
			ON a.IdAccountGroup = d.IdAccountGroup
				AND b.IdAgent_Web = d.IdAgent_Web
				AND d.FieldName = 'DecodeSpokenLanguages'
	

UNION

SELECT 
		AdminGroup				= 'Brokers',
		IdAccount				= a.IdAccount,
		IdAccountGroup			= a.IdAccountGroup,
		IdAgent					= a.IdAgent,
		IdWebSite				= b.IdWebSite,
		AgentNameFirst			= a.AgentNameFirst,
		AgentNameLast			= a.AgentNameLast,
		AgentEmail				= ISNULL(a.AgentEmail1, a.AgentEmail2),
		AgentEmail2             = ISNULL(a.AgentEmail2,''),
		AgentPhoto				= a.AgentPhoto,
		AgentPhonePrimary		= a.AgentPhonePrimary,
		AgentPhoneOffice		= a.AgentPhoneOffice,
		AgentPhoneMobile		= a.AgentPhoneMobile,
		AgentUrl				= b.AgentSubDomain_Web,
		AgentProfile			= a.AgentProfile,
		AgentTitle				= a.AgentTitle,
		AgentDesignation		= REPLACE(c.[Value],'^','; '),
		AgentFax				= a.AgentFax,
		AgentDecodeSpokenLanguages = REPLACE(d.[Value],'^','; '),
		GTSAgentId				= a.GTSAgentId,
		ExternalLinkHandler     = a.ExternalLinkHandler,
		VideoSlides				= '',
		IdTeam					= a.IdTeam,
		CodeAgentType	        = a.CodeAgentType,
		IdAgentForeignKey		= a.IdAgentForeignKey,
		AgentPhoneBroker		= a.AgentPhoneBroker,
		AgentAddressCity		= a.AgentAddressCity, 
		AgentAddressState		= a.AgentAddressState, 
		AgentCountry			= a.AgentCountry,
		AgentLogo 				= a.AgentLogo,
		AgentAddress1 			= a.AgentAddress1,
		AgentAddress2 			= a.AgentAddress2,
		AgentAddressZip 		= a.AgentAddressZip,
		AgentAddressNeighborhood = a.AgentAddressNeighborhood,
		AgentPhoneHome	 		= a.AgentPhoneHome
		
	FROM [ext].[vw_IndBrokers_Agents] a 
		INNER JOIN [ext].[vw_IndBrokers_Endeca_AgentsByIdWebsite] b 
			ON CAST(a.IdAccountGroup AS VARCHAR) + '-a-' + a.IdAgent = b.IdAgent
		LEFT JOIN [ext].[vw_IndBrokers_Endeca_AgentsCategoryValues_ByIdWebsite] c
			ON a.IdAccountGroup = c.IdAccountGroup
				AND b.IdAgent_Web = c.IdAgent_Web
				AND c.FieldName = 'DecodeAgentDesignations'
		LEFT JOIN [ext].[vw_IndBrokers_Endeca_AgentsCategoryValues_ByIdWebsite] d
			ON a.IdAccountGroup = d.IdAccountGroup
				AND b.IdAgent_Web = d.IdAgent_Web
				AND d.FieldName = 'DecodeSpokenLanguages'
		WHERE a.IdAccountgroup not in(567,526)
	

UNION

		SELECT 
		AdminGroup				= 'CIRE',
		IdAccount				= a.IdAccount,
		IdAccountGroup			= a.IdAccountGroup,
		IdAgent					= a.IdAgent,
		IdWebSite				= b.IdWebSite,
		AgentNameFirst			= a.AgentNameFirst,
		AgentNameLast			= a.AgentNameLast,
		AgentEmail				= ISNULL(a.AgentEmail1, a.AgentEmail2),
		AgentEmail2             = ISNULL(a.AgentEmail2,''),
		AgentPhoto				= a.AgentPhoto,
		AgentPhonePrimary		= a.AgentPhonePrimary,
		AgentPhoneOffice		= a.AgentPhoneOffice,
		AgentPhoneMobile		= a.AgentPhoneMobile,
		AgentUrl				= b.AgentSubDomain_Web,
		AgentProfile			= a.AgentProfile,
		AgentTitle				= a.AgentTitle,
		AgentDesignation		= REPLACE(c.[Value],'^','; '),
		AgentFax				= a.AgentFax,
		AgentDecodeSpokenLanguages = REPLACE(d.[Value],'^','; '),
		GTSAgentId				= a.GTSAgentId,
		ExternalLinkHandler     = a.ExternalLinkHandler,
		VideoSlides				= '',
		IdTeam					= a.IdTeam,
		CodeAgentType	        = a.CodeAgentType,
		IdAgentForeignKey		= a.IdAgentForeignKey,
		AgentPhoneBroker		= a.AgentPhoneBroker,
		AgentAddressCity		= a.AgentAddressCity, 
		AgentAddressState		= a.AgentAddressState, 
		AgentCountry			= a.AgentCountry,
		AgentLogo 				= a.AgentLogo,
		AgentAddress1 			= a.AgentAddress1,
		AgentAddress2 			= a.AgentAddress2,
		AgentAddressZip 		= a.AgentAddressZip,
		AgentAddressNeighborhood = a.AgentAddressNeighborhood,
		AgentPhoneHome	 		= a.AgentPhoneHome

	FROM [ext].[vw_CIRE_Agents] a 
		INNER JOIN [ext].[vw_CIRE_Endeca_AgentsByIdWebsite] b 
			ON CAST(a.IdAccountGroup AS VARCHAR) + '-a-' + a.IdAgent = b.IdAgent
		LEFT JOIN [ext].[vw_CIRE_Endeca_AgentsCategoryValues_ByIdWebsite] c
			ON a.IdAccountGroup = c.IdAccountGroup
				AND b.IdAgent_Web = c.IdAgent_Web
				AND c.FieldName = 'DecodeAgentDesignations'
		LEFT JOIN [ext].[vw_CIRE_Endeca_AgentsCategoryValues_ByIdWebsite] d
			ON a.IdAccountGroup = d.IdAccountGroup
				AND b.IdAgent_Web = d.IdAgent_Web
				AND d.FieldName = 'DecodeSpokenLanguages'
	

UNION

	SELECT 
		AdminGroup				= 'SIR',
		IdAccount				= a.IdAccount,
		IdAccountGroup			= a.IdAccountGroup,  --10, -- Hardcode to 10?
		IdAgent					= a.IdAgent,
		IdWebSite				= b.IdWebSite,
		AgentNameFirst			= a.AgentNameFirst,
		AgentNameLast			= a.AgentNameLast,
		AgentEmail				= CASE WHEN b.Idwebsite = 279 AND a.AgentEmail2 LIKE '%_@ttrsir.com'
											THEN a.AgentEmail2
									ELSE ISNULL(a.AgentEmail1, a.AgentEmail2) END ,
		AgentEmail2             = ISNULL(a.AgentEmail2,''),
		AgentPhoto				= a.AgentPhoto,
		AgentPhonePrimary		= a.AgentPhonePrimary,
		AgentPhoneOffice		= a.AgentPhoneOffice,
		AgentPhoneMobile		= a.AgentPhoneMobile,
		AgentUrl				= b.AgentSubDomain_Web,
		AgentProfile			= a.AgentProfile,
		AgentTitle				= a.AgentTitle,
		AgentDesignation		= REPLACE(c.[Value],'^','; '),
		AgentFax				= a.AgentFax,
		AgentDecodeSpokenLanguages = REPLACE(d.[Value],'^','; '),
		GTSAgentId				= a.GTSAgentId,
		ExternalLinkHandler     = a.ExternalLinkHandler,
		VideoSlides				= '',
		IdTeam					= a.IdTeam,
		CodeAgentType	        = a.CodeAgentType,
		IdAgentForeignKey		= a.IdAgentForeignKey,
		AgentPhoneBroker		= a.AgentPhoneBroker,
		AgentAddressCity		= a.AgentAddressCity, 
		AgentAddressState		= a.AgentAddressState, 
		AgentCountry			= a.AgentCountry,
		AgentLogo 				= a.AgentLogo,
		AgentAddress1 			= a.AgentAddress1,
		AgentAddress2 			= a.AgentAddress2,
		AgentAddressZip 		= a.AgentAddressZip,
		AgentAddressNeighborhood = a.AgentAddressNeighborhood,
		AgentPhoneHome	 		= a.AgentPhoneHome

	FROM [ext].[vw_SIRAffG1_Agents] a 
		INNER JOIN [ext].[vw_SIRAffG1_Endeca_AgentsByIdWebsite] b 
			ON CAST(a.IdAccountGroup AS VARCHAR) + '-a-' + a.IdAgent = b.IdAgent
		LEFT JOIN [ext].[vw_SIRAffG1_Endeca_AgentsCategoryValues_ByIdWebsite] c
			ON a.IdAccountGroup = c.IdAccountGroup
				AND b.IdAgent_Web = c.IdAgent_Web
				AND c.FieldName = 'DecodeAgentDesignations'
		LEFT JOIN [ext].[vw_SIRAffG1_Endeca_AgentsCategoryValues_ByIdWebsite] d
			ON a.IdAccountGroup = d.IdAccountGroup
				AND b.IdAgent_Web = d.IdAgent_Web
				AND d.FieldName = 'DecodeSpokenLanguages'
	

UNION

		SELECT 
		AdminGroup				= 'Brokers',
		IdAccount				= a.IdAccount,
		IdAccountGroup			= a.IdAccountGroup,
		IdAgent					= a.IdAgent,
		IdWebSite				= b.IdWebSite,
		AgentNameFirst			= a.AgentNameFirst,
		AgentNameLast			= a.AgentNameLast,
		AgentEmail				= ISNULL(a.AgentEmail1, a.AgentEmail2),
		AgentEmail2             = ISNULL(a.AgentEmail2,''),
		AgentPhoto				= a.AgentPhoto,
		AgentPhonePrimary		= a.AgentPhonePrimary,
		AgentPhoneOffice		= a.AgentPhoneOffice,
		AgentPhoneMobile		= a.AgentPhoneMobile,
		AgentUrl				= b.AgentSubDomain_Web,
		AgentProfile			= a.AgentProfile,
		AgentTitle				= a.AgentTitle,
		AgentDesignation		= REPLACE(c.[Value],'^','; '),
		AgentFax				= a.AgentFax,
		AgentDecodeSpokenLanguages = REPLACE(d.[Value],'^','; '),
		GTSAgentId				= a.GTSAgentId,
		ExternalLinkHandler     = a.ExternalLinkHandler,
		VideoSlides				= CAST(VideoSlides AS VARCHAR(MAX)),
		IdTeam					= a.IdTeam,
		CodeAgentType	        = a.CodeAgentType,
		IdAgentForeignKey		= a.IdAgentForeignKey,
		AgentPhoneBroker		= a.AgentPhoneBroker,
		AgentAddressCity		= a.AgentAddressCity, 
		AgentAddressState		= a.AgentAddressState, 
		AgentCountry			= a.AgentCountry,
		AgentLogo 				= a.AgentLogo,
		AgentAddress1 			= a.AgentAddress1,
		AgentAddress2 			= a.AgentAddress2,
		AgentAddressZip 		= a.AgentAddressZip,
		AgentAddressNeighborhood = a.AgentAddressNeighborhood,
		AgentPhoneHome	 		= a.AgentPhoneHome

	FROM [ext].[vw_IndBrokersG2_Agents] a
		INNER JOIN [ext].[vw_IndBrokersG2_Endeca_AgentsByIdWebsite] b 
			ON CAST(a.IdAccountGroup AS VARCHAR) + '-a-' + a.IdAgent = b.IdAgent 
		LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_AgentsCategoryValues_ByIdWebsite] c
			ON a.IdAccountGroup = c.IdAccountGroup
				AND b.IdAgent_Web = c.IdAgent_Web
				AND c.FieldName = 'DecodeAgentDesignations'
		LEFT JOIN [ext].[vw_IndBrokersG2_Endeca_AgentsCategoryValues_ByIdWebsite] d
			ON a.IdAccountGroup = d.IdAccountGroup
				AND b.IdAgent_Web = d.IdAgent_Web
				AND d.FieldName = 'DecodeSpokenLanguages'
	
	
	UNION
	
		SELECT 
		AdminGroup				= 'Brokers',
		IdAccount				= a.IdAccount,
		IdAccountGroup			= a.IdAccountGroup,
		IdAgent					= a.IdAgent,
		IdWebSite				= b.IdWebSite,
		AgentNameFirst			= a.AgentNameFirst,
		AgentNameLast			= a.AgentNameLast,
		AgentEmail				= ISNULL(a.AgentEmail1, a.AgentEmail2),
		AgentEmail2             = ISNULL(a.AgentEmail2,''),
		AgentPhoto				= a.AgentPhoto,
		AgentPhonePrimary		= a.AgentPhonePrimary,
		AgentPhoneOffice		= a.AgentPhoneOffice,
		AgentPhoneMobile		= a.AgentPhoneMobile,
		AgentUrl				= b.AgentSubDomain_Web,
		AgentProfile			= a.AgentProfile,
		AgentTitle				= a.AgentTitle,
		AgentDesignation		= REPLACE(c.[Value],'^','; '),
		AgentFax				= a.AgentFax,
		AgentDecodeSpokenLanguages = REPLACE(d.[Value],'^','; '),
		GTSAgentId				= a.GTSAgentId,
		ExternalLinkHandler     = a.ExternalLinkHandler,
		VideoSlides				= CAST(VideoSlides AS VARCHAR(MAX)),
		IdTeam					= a.IdTeam,
		CodeAgentType	        = a.CodeAgentType,
		IdAgentForeignKey		= a.IdAgentForeignKey,
		AgentPhoneBroker		= a.AgentPhoneBroker,
		AgentAddressCity		= a.AgentAddressCity, 
		AgentAddressState		= a.AgentAddressState, 
		AgentCountry			= a.AgentCountry,
		AgentLogo 				= a.AgentLogo,
		AgentAddress1 			= a.AgentAddress1,
		AgentAddress2 			= a.AgentAddress2,
		AgentAddressZip 		= a.AgentAddressZip,
		AgentAddressNeighborhood = a.AgentAddressNeighborhood,
		AgentPhoneHome	 		= a.AgentPhoneHome

	FROM [ext].[vw_IndBrokersG3_Agents] a
		INNER JOIN [ext].[vw_IndBrokersG3_Endeca_AgentsByIdWebsite] b 
			ON CAST(a.IdAccountGroup AS VARCHAR) + '-a-' + a.IdAgent = b.IdAgent 
		LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_AgentsCategoryValues_ByIdWebsite] c
			ON a.IdAccountGroup = c.IdAccountGroup
				AND b.IdAgent_Web = c.IdAgent_Web
				AND c.FieldName = 'DecodeAgentDesignations'
		LEFT JOIN [ext].[vw_IndBrokersG3_Endeca_AgentsCategoryValues_ByIdWebsite] d
			ON a.IdAccountGroup = d.IdAccountGroup
				AND b.IdAgent_Web = d.IdAgent_Web
				AND d.FieldName = 'DecodeSpokenLanguages'

	UNION
	
		SELECT 
		AdminGroup				= 'Brokers',
		IdAccount				= a.IdAccount,
		IdAccountGroup			= a.IdAccountGroup,
		IdAgent					= a.IdAgent,
		IdWebSite				= b.IdWebSite,
		AgentNameFirst			= a.AgentNameFirst,
		AgentNameLast			= a.AgentNameLast,
		AgentEmail				= ISNULL(a.AgentEmail1, a.AgentEmail2),
		AgentEmail2             = ISNULL(a.AgentEmail2,''),
		AgentPhoto				= a.AgentPhoto,
		AgentPhonePrimary		= a.AgentPhonePrimary,
		AgentPhoneOffice		= a.AgentPhoneOffice,
		AgentPhoneMobile		= a.AgentPhoneMobile,
		AgentUrl				= b.AgentSubDomain_Web,
		AgentProfile			= a.AgentProfile,
		AgentTitle				= a.AgentTitle,
		AgentDesignation		= REPLACE(c.[Value],'^','; '),
		AgentFax				= a.AgentFax,
		AgentDecodeSpokenLanguages = REPLACE(d.[Value],'^','; '),
		GTSAgentId				= a.GTSAgentId,
		ExternalLinkHandler     = a.ExternalLinkHandler,
		VideoSlides				= CAST(VideoSlides AS VARCHAR(MAX)),
		IdTeam					= a.IdTeam,
		CodeAgentType	        = a.CodeAgentType,
		IdAgentForeignKey		= a.IdAgentForeignKey,
		AgentPhoneBroker		= a.AgentPhoneBroker,
		AgentAddressCity		= a.AgentAddressCity, 
		AgentAddressState		= a.AgentAddressState, 
		AgentCountry			= a.AgentCountry,
		AgentLogo 				= a.AgentLogo,
		AgentAddress1 			= a.AgentAddress1,
		AgentAddress2 			= a.AgentAddress2,
		AgentAddressZip 		= a.AgentAddressZip,
		AgentAddressNeighborhood = a.AgentAddressNeighborhood,
		AgentPhoneHome	 		= a.AgentPhoneHome

	FROM [ext].[vw_CityHomes_Agents] a
		INNER JOIN [ext].[vw_CityHomes_Endeca_AgentsByIdWebsite] b 
			ON CAST(a.IdAccountGroup AS VARCHAR) + '-a-' + a.IdAgent = b.IdAgent 
		LEFT JOIN [ext].[vw_CityHomes_Endeca_AgentsCategoryValues_ByIdWebsite] c
			ON a.IdAccountGroup = c.IdAccountGroup
				AND b.IdAgent_Web = c.IdAgent_Web
				AND c.FieldName = 'DecodeAgentDesignations'
		LEFT JOIN [ext].[vw_CityHomes_Endeca_AgentsCategoryValues_ByIdWebsite] d
			ON a.IdAccountGroup = d.IdAccountGroup
				AND b.IdAgent_Web = d.IdAgent_Web
				AND d.FieldName = 'DecodeSpokenLanguages'
GO