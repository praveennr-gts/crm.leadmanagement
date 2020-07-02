SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAgentsByRole') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAgentsByRole
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetAgentsByRole] @IdAppUserContext INT
	,@IdRole INT
	,@SearchTerm VARCHAR(50) = NULL
	,@Count INT = 20
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM AppUser_Contexts AC
	INNER JOIN Cache_ParentAccounts CP ON AC.IdAccount = CP.IdAccount
		AND AC.IdAccountGroup = CP.IdAccountGroup
		AND IdAppUserContext = @IdAppUserContext

	SELECT TOP (@Count) ca.IdAgent
		,a.FirstName + ' ' + a.LastName AS AgentName
		,a.IdAppUser
	FROM Appuser a
	INNER JOIN Cache_ParentAccounts CP ON a.IdAccount = CP.IdAccount
		AND CP.IdWebsite = @IdWebsite
	LEFT JOIN Cache_Agent ca ON a.IdRecord = ca.IdAgent
		AND a.IdAccountGroup = ca.IdAccountGroup
		AND a.IdAccount = ca.IdAccount
	INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
	INNER JOIN AppUser_Context_Roles c ON b.IdAppUserContext = c.IdAppUserContext
	INNER JOIN Roles d ON c.IdRole = d.IdRole
	WHERE d.IdRole = @IdRole
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR a.FirstName + ' ' + a.LastName LIKE '%' + @SearchTerm + '%'
			)
		AND a.Active = 'Y'
	ORDER BY a.FirstName + ' ' + a.LastName
END

GRANT EXEC
	ON [dbo].usp_CRM_GetAgentsByRole
	TO [crm]