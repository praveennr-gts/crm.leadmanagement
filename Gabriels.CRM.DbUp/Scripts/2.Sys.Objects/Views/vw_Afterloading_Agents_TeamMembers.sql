SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('vw_Afterloading_Agents_TeamMembers') IS NOT NULL
	DROP VIEW [vw_Afterloading_Agents_TeamMembers]
GO

CREATE VIEW [dbo].[vw_Afterloading_Agents_TeamMembers]
AS
SELECT *
FROM OPENQUERY([$SIREndecaServer$], 'SELECT 
		AdminGroupId			= AdminGroupId,		
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId		
	FROM $SIREndecaDBName$.dbo.Agents_TeamMembers')

UNION

SELECT *
FROM OPENQUERY([$IBEndecaServer$], 'SELECT 
		AdminGroupId			= AdminGroupId,			
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId
	FROM $IBEndecaDBName$.dbo.Agents_TeamMembers')

UNION

SELECT *
FROM OPENQUERY([$CIREEndecaServer$], 'SELECT 
		AdminGroupId			= AdminGroupId,		
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId
	FROM $CIREEndecaDBName$.dbo.Agents_TeamMembers')

UNION

SELECT *
FROM OPENQUERY([$TTREndecaServer$], 'SELECT 
		AdminGroupId			= AdminGroupId,		
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId 
	FROM $TTREndecaDBName$.dbo.Agents_TeamMembers')

UNION

SELECT *
FROM OPENQUERY([$DEEndecaServer$], 'SELECT 
		AdminGroupId			= AdminGroupId,			
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId 
	FROM [$DEEndecaDBName$].dbo.Agents_TeamMembers')

UNION

SELECT *
FROM OPENQUERY([$IBG3EndecaServer$], 'SELECT 
		AdminGroupId			= AdminGroupId,			
		IdAccountGroup			= IdAccountGroup,
		IdAgent					= IdAgent,
		AgentTeamId				=  AgentTeamId 
	FROM [$IBG3EndecaDBName$].dbo.Agents_TeamMembers')
GO
