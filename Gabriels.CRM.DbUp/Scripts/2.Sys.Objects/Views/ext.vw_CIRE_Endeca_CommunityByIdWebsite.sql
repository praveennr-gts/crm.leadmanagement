SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_CIRE_Endeca_CommunityByIdWebsite]
AS
SELECT IdCommunity_Web
	,IdCommunity
	,Price
	,BathsMax
	,BedroomsMax
FROM [CRM_AffinityData].[facade].[vw_CIRE_Endeca_CommunityByIdWebsite];
GO