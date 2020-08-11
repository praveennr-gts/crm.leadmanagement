SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsDetailsBySharedIdAppUsers') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsDetailsBySharedIdAppUsers
GO

CREATE PROCEDURE usp_CRM_GetAgentsDetailsBySharedIdAppUsers @IdAppUser INT
	,@SharedIdAppUsers IntTVP READONLY
AS
BEGIN
	SELECT a.IdAppUser
		,a.IdRecord AS IdAgent
		,AgentName = ISNULL(a.FirstName, '') + ' ' + ISNULL(a.LastName, '')
	FROM AppUser a
	INNER JOIN @SharedIdAppUsers b ON a.IdAppUser = b.Value
	INNER JOIN Cache_Agent c ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
		AND a.IdRecord = c.IdAgent
	WHERE a.Active = 'Y'
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsDetailsBySharedIdAppUsers
	TO [crm]