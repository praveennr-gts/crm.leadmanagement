SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_IndBrokersG3_Endeca_CommunityMultimedia]
AS
SELECT IdCommunity
	,FieldName
	,PropertyThumbnail
FROM [CRM_AffinityData].[facade].[vw_IndBrokersG3_Endeca_CommunityMultimedia];
GO