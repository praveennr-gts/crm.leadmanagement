SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.[vw_IndBrokersG2_Endeca_AgentsCategoryValues_ByIdWebsite]') IS NOT NULL
	DROP VIEW [ext].[vw_IndBrokersG2_Endeca_AgentsCategoryValues_ByIdWebsite]
GO

CREATE VIEW [ext].[vw_IndBrokersG2_Endeca_AgentsCategoryValues_ByIdWebsite]
AS
	SELECT
		IdAccountGroup,
		IdAgent_Web,
		FieldName,
		Value
	FROM [CRM_AffinityData].[facade].[vw_IndBrokersG2_Endeca_AgentsCategoryValues_ByIdWebsite];


GO


