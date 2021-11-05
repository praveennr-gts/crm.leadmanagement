SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER VIEW [dbo].[vw_Afterloading_Agents_TeamMembers]
AS
SELECT 
		AdminGroupId			= AdminGroupId,		
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId		
	FROM [ext].[vw_SIR_Agents_TeamMembers]

UNION

SELECT 
		AdminGroupId			= AdminGroupId,			
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId
	FROM [ext].[vw_IndBrokers_Agents_TeamMembers]

UNION

SELECT 
		AdminGroupId			= AdminGroupId,		
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId
	FROM [ext].[vw_CIRE_Agents_TeamMembers]

UNION

SELECT 
		AdminGroupId			= AdminGroupId,		
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId 
	FROM [ext].[vw_SIRAffG1_Agents_TeamMembers]

UNION

SELECT 
		AdminGroupId			= AdminGroupId,			
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId 
	FROM [ext].[vw_IndBrokersG2_Agents_TeamMembers]

UNION

SELECT 
		AdminGroupId			= AdminGroupId,			
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId 
	FROM [ext].[vw_IndBrokersG3_Agents_TeamMembers]

UNION

SELECT 
		AdminGroupId			= AdminGroupId,			
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId 
	FROM [ext].[vw_CityHomes_Agents_TeamMembers]
GO

