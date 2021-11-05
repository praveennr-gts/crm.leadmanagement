SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_CityHomes_Endeca_AgentsByIdWebsite]
AS
	SELECT
		IdWebsite,
		IdAgent_Web,
		IdAgent,
		AgentRentalsListingsCount_Web,
		AgentSalesListingsCount_Web,
		AgentSubDomain_Web
	FROM [CRM_AffinityData].[facade].[vw_CityHomes_Endeca_AgentsByIdWebsite];
GO