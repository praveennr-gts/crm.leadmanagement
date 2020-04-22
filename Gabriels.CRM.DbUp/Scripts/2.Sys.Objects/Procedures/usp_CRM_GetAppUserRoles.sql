SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAppUserRoles') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetAppUserRoles
GO

CREATE PROCEDURE usp_CRM_GetAppUserRoles
@IdAppUserContext INT

AS
Begin

Declare @IdAppUser INT

Select @IdAppUser=IdAppUser
From AppUser_Contexts
Where IdAppUserContext=@IdAppUserContext

Select a.IdRole,a.RoleName
From Roles a
Inner Join AppUser_Context_Roles b
ON a.IdRole=b.IdRole
Inner Join AppUser_Contexts c
ON b.IdAppUserContext=c.IdAppUserContext
Where c.IdAppUser=@IdAppUser

END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUserRoles
	TO [crm]