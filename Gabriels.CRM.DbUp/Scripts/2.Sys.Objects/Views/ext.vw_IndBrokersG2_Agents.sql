SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_IndBrokersG2_Agents]
AS
	SELECT
		IdAccountGroup,
		IdAccount,
		IdAgent,
		AgentEmail1,
		AgentEmail2,
		AgentFax,
		AgentNameFirst,
		AgentNameLast,
		AgentPhoneMobile,
		AgentPhoneOffice,
		AgentPhonePrimary,
		AgentPhoto,
		AgentProfile,
		AgentTitle,
		CodeAgentType,
		ExternalLinkHandler,
		GTSAgentId,
		IdTeam,
		VideoSlides,
		IdAgentForeignKey,
		AgentPhoneBroker,
		AgentAddressCity, 
		AgentAddressState, 
		AgentCountry,
		AgentLogo,
		AgentAddress1,
		AgentAddress2,
		AgentAddressZip,
		AgentAddressNeighborhood,
		AgentPhoneHome
	FROM [CRM_AffinityData].[facade].[vw_IndBrokersG2_Agents];


GO
