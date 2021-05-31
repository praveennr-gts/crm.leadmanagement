SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetAgentByIdMLSOrEmail] @IdMLS VARCHAR(100) = NULL
	,@Email VARCHAR(100) = NULL
AS
BEGIN
	SELECT DISTINCT IdAgent
		,AgentNameFirst + ' ' + AgentNameLast AS [Name]
		,AgentEmail AS Email
	FROM Cache_Agent
	WHERE IdAgentForeignKey = @IdMLS
		OR AgentEmail = @Email
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentByIdMLSOrEmail
	TO [crm]