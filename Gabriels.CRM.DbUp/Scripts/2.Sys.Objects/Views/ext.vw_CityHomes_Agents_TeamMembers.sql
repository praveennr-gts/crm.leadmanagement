SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [ext].[vw_CityHomes_Agents_TeamMembers]
AS
	SELECT		
		IdAccountGroup,
		IdAgent,
		AgentTeamId,
		AdminGroupId
	FROM [CRM_AffinityData].[facade].[vw_CityHomes_Agents_TeamMembers];
GO