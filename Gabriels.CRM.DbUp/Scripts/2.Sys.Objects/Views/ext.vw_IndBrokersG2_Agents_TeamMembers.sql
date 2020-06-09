SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('ext.vw_IndBrokersG2_Agents_TeamMembers') IS NOT NULL
	DROP VIEW [ext].[vw_IndBrokersG2_Agents_TeamMembers]
GO

CREATE VIEW [ext].[vw_IndBrokersG2_Agents_TeamMembers]
AS
	SELECT		
		IdAccountGroup,
		IdAgent,
		AgentTeamId,
		AdminGroupId
	FROM [CRM_AffinityData].[facade].[vw_IndBrokersG2_Agents_TeamMembers];


GO

