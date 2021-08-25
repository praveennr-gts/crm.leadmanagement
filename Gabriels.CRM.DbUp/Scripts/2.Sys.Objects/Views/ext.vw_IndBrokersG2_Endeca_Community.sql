SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_IndBrokersG2_Endeca_Community]
AS
SELECT IdCommunity
	,AddrDisplay
	,AddrCity
	,AddrStateAbbr
	,AddrZip
	,CodeListingType
	,CodePropertyType
	,DecodePropertyType
	,AdvertiserName
FROM [CRM_AffinityData].[facade].[vw_IndBrokersG2_Endeca_Community];
GO