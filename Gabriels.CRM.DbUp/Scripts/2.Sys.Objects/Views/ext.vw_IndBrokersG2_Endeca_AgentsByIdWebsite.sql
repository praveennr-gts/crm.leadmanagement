SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.[vw_IndBrokersG2_Endeca_AgentsByIdWebsite]') IS NOT NULL
	DROP VIEW [ext].[vw_IndBrokersG2_Endeca_AgentsByIdWebsite]
GO

CREATE VIEW [ext].[vw_IndBrokersG2_Endeca_AgentsByIdWebsite]
AS
	SELECT
		IdWebsite,
		IdAgent_Web,
		IdAgent,
		AgentRentalsListingsCount_Web,
		AgentSalesListingsCount_Web,
		AgentSubDomain_Web
	FROM [CRM_AffinityData].[facade].[vw_IndBrokersG2_Endeca_AgentsByIdWebsite];


GO


