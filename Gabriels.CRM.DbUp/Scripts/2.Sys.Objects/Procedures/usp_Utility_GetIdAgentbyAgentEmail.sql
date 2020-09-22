SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetIdAgentbyAgentEmail') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetIdAgentbyAgentEmail
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetIdAgentbyAgentEmail] @AgentEmail VARCHAR(500)
	,@IdAccountGroup INT = NULL
AS
BEGIN
	SELECT a.IdAgent
		,a.IdWebsite
		,a.IdAccountGroup
		,a.IdAccount
	FROM Cache_Agent a
	INNER JOIN Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
		AND a.IdWebsite = b.ClientIdWebSite
	LEFT JOIN dbo.vw_AppUser_AppUserContexts c ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
		AND a.IdAgent = c.IdAgent
		AND c.DefaultContext = 1
	WHERE (
			AgentEmail = @AgentEmail
			OR AgentEmail = REPLACE(@AgentEmail, '@sothebysrealty.com', '@sir.com')
			)
		AND (
			a.IdAccountGroup = @IdAccountGroup
			OR @IdAccountGroup IS NULL
			)
		AND a.IdWebsite <> 180 -- Exclude from SIR Corp
	ORDER BY CASE 
			WHEN c.IdAppUser IS NOT NULL
				THEN 1
			ELSE 2
			END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_GetIdAgentbyAgentEmail
	TO [crm]