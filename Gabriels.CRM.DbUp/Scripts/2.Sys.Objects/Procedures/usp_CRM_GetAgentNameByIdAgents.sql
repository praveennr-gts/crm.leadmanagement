SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentNameByIdAgents') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentNameByIdAgents
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentNameByIdAgents] @IdWebsite INT
	,@IdAgents NVarCharTVP READONLY
AS
BEGIN
	SELECT IdAgent
		,AgentNameFirst + ' ' + AgentNameLast AS AgentName
	FROM Cache_Agent WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite
		AND IdAgent IN (
			SELECT Value
			FROM @IdAgents
			)
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentNameByIdAgents
	TO [crm]