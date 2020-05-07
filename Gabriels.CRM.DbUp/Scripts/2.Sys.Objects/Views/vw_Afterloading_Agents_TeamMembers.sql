SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('dbo.vw_Afterloading_Agents_TeamMembers') IS NOT NULL
	DROP VIEW [dbo].[vw_Afterloading_Agents_TeamMembers]
GO

CREATE VIEW [dbo].[vw_Afterloading_Agents_TeamMembers]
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
GO


