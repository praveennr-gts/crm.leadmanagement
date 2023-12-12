SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SupportService_GetSupportTeamMembers] @IdAppUser INT = NULL
AS
BEGIN
	SELECT A.IdAppUser
		,ISNULL(A.Firstname, '') + ' ' + ISNULL(A.LastName, '') AS UserName
	FROM vw_AppUser_AppUserContexts A WITH (NOLOCK)
	INNER JOIN AppUser_Context_Roles B WITH (NOLOCK) ON A.IdAppUserContext = B.IdAppUserContext
	INNER JOIN Roles C WITH (NOLOCK) ON B.IdRole = C.IdRole
	WHERE A.IdAccountGroup = 493
		AND C.IdWebsite = 493
		AND C.RoleName = 'Support Team Member'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SupportService_GetSupportTeamMembers
	TO [crm]