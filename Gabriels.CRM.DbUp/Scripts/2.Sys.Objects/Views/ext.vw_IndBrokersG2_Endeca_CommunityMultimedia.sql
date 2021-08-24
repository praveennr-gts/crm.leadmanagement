SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_IndBrokersG2_Endeca_CommunityMultimedia]
AS
SELECT IdCommunity
	,FieldName
	,PropertyThumbnail
FROM [CRM_AffinityData].[facade].[vw_IndBrokersG2_Endeca_CommunityMultimedia];
GO