SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetETeamMembers') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetETeamMembers
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetETeamMembers] @IdAppUser INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM dbo.Appuser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	SELECT d.IdAppUser
		,d.FirstName + ' ' + d.LastName AS 'Name'
	FROM Roles a
	INNER JOIN AppUser_Context_Roles b ON a.IdRole = b.IdRole
	INNER JOIN AppUser_Contexts c ON c.IdAppUserContext = b.IdAppUserContext
	INNER JOIN Appuser d ON c.IdAppUser = d.IdAppUser
	WHERE a.RoleName IN (
			'Clearing Center Consultant'
			,'Clearing Center Manager'
			)
		AND d.IdAccountGroup = @IdAccountGroup
		AND d.IdAccount = @IdAccount
		AND d.Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetETeamMembers
	TO [crm]