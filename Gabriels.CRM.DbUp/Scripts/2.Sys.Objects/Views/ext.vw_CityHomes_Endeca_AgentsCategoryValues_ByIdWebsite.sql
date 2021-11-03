SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_CityHomes_Endeca_AgentsCategoryValues_ByIdWebsite]
AS
	SELECT
		IdAccountGroup,
		IdAgent_Web,
		FieldName,
		Value
	FROM [CRM_AffinityData].[facade].[vw_CityHomes_Endeca_AgentsCategoryValues_ByIdWebsite];
GO
