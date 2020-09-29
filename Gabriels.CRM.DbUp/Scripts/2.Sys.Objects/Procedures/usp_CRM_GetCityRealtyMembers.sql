SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetCityRealtyMembers') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetCityRealtyMembers
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetCityRealtyMembers] 
@IdAppUser INT

As
Begin

Declare @IdAccountGroup INT,
@IdAccount INT

Select @IdAccountGroup=IdAccountGroup
FROM dbo.vw_AppUser_AppUserContexts WITH(NOLOCK)
WHERE IdAppUser=@IdAppUser

select c.IdAppUser,c.FirstName+' '+c.LastName as 'Name' from Roles a
Inner Join AppUser_Context_Roles b
on a.IdRole=b.IdRole
Inner Join vw_AppUser_AppUserContexts c
on c.IdAppUserContext=b.IdAppUserContext
where a.RoleName IN('City Realty Consultant','City Realty Manager')
AND c.IdAccountGroup=@IdAccountGroup
AND c.Active='Y'

END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetCityRealtyMembers
	TO [crm]