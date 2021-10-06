SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestGetAgentsByTeamLeader].[test GetAgentsByTeamLeader With DefaultContext set as 0 and Inactive Team]
AS 
BEGIN

	--ARRANGE
	DROP TABLE IF EXISTS actual;
    DROP TABLE IF EXISTS expected;
	
	CREATE TABLE [dbo].[Actual] (
		AgentName VARCHAR(500)
		,IdAgent VARCHAR(50)
		)

	CREATE TABLE [dbo].[Expected] (
		AgentName VARCHAR(500)
		,IdAgent VARCHAR(50)
		)

	INSERT INTO dbo.[Actual] (AgentName,IdAgent)
	EXEC [usp_CRM_GetAgentsByTeamLeader] @IdAppUserContext = 8088
	,@SearchTerm  = NULL
	,@MaxNoOfAgents  = 50

	--ASSERT
	EXEC tSQLt.AssertEqualsTable 'expected'
		,'actual';

END
GO
GRANT EXEC
	ON [test GetAgentsByTeamLeader With DefaultContext set as 0 and Inactive Team]
	TO CRM