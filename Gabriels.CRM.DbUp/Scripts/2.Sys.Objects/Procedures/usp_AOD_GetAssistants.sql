SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_AOD_GetAssistants') IS NOT NULL
	DROP PROCEDURE usp_AOD_GetAssistants
GO

CREATE PROCEDURE [dbo].[usp_AOD_GetAssistants] @IdAppUserContext INT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT a.IdAppUser
		,a.FirstName + ' ' + a.LastName AS Name
	FROM dbo.[vw_AppUser_AppUserContexts] a
	WHERE a.IdAccountGroup = 10
		AND dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount) = 948
		AND a.Active = 'Y'
		AND DefaultContext = 1
END
GO

GRANT EXEC
	ON [dbo].[usp_AOD_GetAssistants]
	TO [crm]