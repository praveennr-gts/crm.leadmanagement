SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE usp_CRM_GetAgentsDetailsBySharedIdAppUsers @IdAppUser INT
	,@SharedIdAppUsers IntTVP READONLY
AS
BEGIN
	SELECT a.IdAppUser
		,a.IdAgent
		,AgentName = ISNULL(a.FirstName, '') + ' ' + ISNULL(a.LastName, '')
	FROM dbo.vw_AppUser_AppUserContexts a
	INNER JOIN @SharedIdAppUsers b ON a.IdAppUser = b.Value
	INNER JOIN Cache_Agent c ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
		AND a.IdAgent = c.IdAgent
	WHERE a.Active = 'Y' 
		AND a.DefaultContext = 1
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsDetailsBySharedIdAppUsers
	TO [crm]