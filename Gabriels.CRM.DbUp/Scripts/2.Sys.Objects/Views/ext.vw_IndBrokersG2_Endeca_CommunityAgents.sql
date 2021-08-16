SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_IndBrokersG2_Endeca_CommunityAgents]
AS
SELECT IdCommunity_Web
	,FieldName
	,[Value]
FROM [CRM_AffinityData].[facade].[vw_IndBrokersG2_Endeca_CommunityAgents];
GO