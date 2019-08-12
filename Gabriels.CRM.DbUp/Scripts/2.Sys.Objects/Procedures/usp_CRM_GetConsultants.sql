SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetConsultants') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetConsultants
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetConsultants] @IdAppUserContext INT
AS
BEGIN
	SELECT A.IdAppUser
		,A.FirstName + ' ' + A.LastName AS 'Name'
	FROM AppUser A WITH (NOLOCK)
	INNER JOIN Cache_Agent CA WITH (NOLOCK) ON A.IdRecord = CA.IdAgent
		AND A.IdAccountGroup = CA.IdAccountGroup
	INNER JOIN AppUser_Contexts AC WITH (NOLOCK) ON A.IdAppUser = AC.IdAppUser
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON AC.IdAppUserContext = ACR.IdAppUserContext
	INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
	WHERE AC.IdAppUserContext = @IdAppUserContext
		AND R.RoleName = 'City Realty Consultant'
		AND A.Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetConsultants
	TO [crm]