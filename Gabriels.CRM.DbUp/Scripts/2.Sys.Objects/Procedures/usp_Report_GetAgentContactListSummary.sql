SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetAgentContactListSummary] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext		

	SELECT COALESCE(B.AgentNameFirst + ' ' + B.AgentNameLast, B.AgentNameFirst, B.AgentNameLast) AS Agentname
		,COUNT(DISTINCT A.IdContact) AS [Number Of Contacts]
	FROM Contact A WITH (NOLOCK)
	INNER JOIN Cache_Agent B WITH (NOLOCK) ON A.IdAgent = B.IdAgent
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND (
			A.IdAccount = @IdAccount
			OR @IdAccount = 0
			OR A.AccountHierarchy LIKE @AccountHierarchy + '%'
			)
		AND A.Active = 1
	GROUP BY COALESCE(B.AgentNameFirst + ' ' + B.AgentNameLast, B.AgentNameFirst, B.AgentNameLast)
	ORDER BY COALESCE(B.AgentNameFirst + ' ' + B.AgentNameLast, B.AgentNameFirst, B.AgentNameLast)
END
GO
GRANT EXECUTE ON [dbo].[usp_Report_GetAgentContactListSummary] TO [crm]
GO