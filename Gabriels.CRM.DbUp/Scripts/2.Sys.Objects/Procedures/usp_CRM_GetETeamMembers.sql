SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetETeamMembers') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetETeamMembers
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetETeamMembers] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM dbo.AppUser_Contexts WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT c.IdAppUser
		,c.FirstName + ' ' + c.LastName AS 'Name'
	FROM Roles a
	INNER JOIN AppUser_Context_Roles b ON a.IdRole = b.IdRole
	INNER JOIN dbo.vw_AppUser_AppUserContexts c ON c.IdAppUserContext = b.IdAppUserContext AND C.DefaultContext = 1	
	WHERE a.RoleName IN (
			'Clearing Center Consultant'
			,'Clearing Center Manager'
			)
		AND c.IdAccountGroup = @IdAccountGroup
		AND c.IdAccount = @IdAccount
		AND c.Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetETeamMembers
	TO [crm]