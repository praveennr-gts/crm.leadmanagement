SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestGetAgentsByTeamLeader].[test GetAgentsByTeamLeader With All Possible conditions]
AS 
BEGIN

	--ARRANGE
	DROP TABLE IF EXISTS actual;
    DROP TABLE IF EXISTS expected;

	DECLARE @IdAppuserContext INT = 8088, @IdAgent VARCHAR(50), @IdAccountGroup INT, @SearchTerm NVARCHAR(300) = 'al'

	--EXEC tSQLt.FakeTable @TableName = 'TeamAgentAssociation', @Identity = 1, @Defaults = 1;	
	--EXEC tSQLt.FakeTable @TableName = 'Team', @Identity = 1, @Defaults = 1;
	
	CREATE TABLE [dbo].[Actual] (
		AgentName VARCHAR(500)
		,IdAgent VARCHAR(50)
		)

	CREATE TABLE [dbo].[Expected] (
		AgentName VARCHAR(500)
		,IdAgent VARCHAR(50)
		)

	SELECT @IdAgent = IdAgent,
			@IdAccountGroup = IdAccountGroup
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppuserContext

	INSERT INTO dbo.[Expected] (AgentName,IdAgent)
	SELECT FirstName+' '+LastName, a.IdAgent
	FROM vw_AppUser_AppUserContexts a
	INNER JOIN TeamAgentAssociation b ON a.IdAgent = b.IdAgent
	INNER JOIN Team c ON b.IdTeam = c.IdTeam
	WHERE c.Active = 'Y'
		AND a.Active = 'Y'
		AND a.DefaultContext = 1
		AND b.IdTeam IN (
			SELECT IdTeam
			FROM TeamAgentAssociation
			WHERE IdAgent = @IdAgent
				AND IsTeamLeader = 'Y'
			)
		AND c.IdAccountGroup = @IdAccountGroup
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR a.FirstName + ' ' + a.LastName LIKE '%' + @SearchTerm + '%'
			)

	INSERT INTO dbo.[Actual] (AgentName,IdAgent)
	EXEC [usp_CRM_GetAgentsByTeamLeader] @IdAppUserContext = @IdAppuserContext
	,@SearchTerm  = @SearchTerm
	,@MaxNoOfAgents  = 50

	--ASSERT
	EXEC tSQLt.AssertEqualsTable 'expected'
		,'actual';

END
GO
GRANT EXEC
	ON [test GetAgentsByTeamLeader With All Possible conditions]
	TO CRM
