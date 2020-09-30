SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_GetUsers') IS NOT NULL
	DROP PROCEDURE usp_Project_GetUsers
GO

CREATE  PROCEDURE [dbo].[usp_Project_GetUsers]
	@IdAppUser INT
AS
BEGIN
	
	DECLARE @IdWebsite INT,@IdAccountGroup INT,@IdAccount INT;

	SELECT @IdAccountGroup=IdAccountGroup,
		@IdAccount=IdAccount
	FROM AppUser_Contexts
	WHERE IdAppUser=@IdAppUser
		AND IsActive = 1

	SELECT @IdWebsite=IdWebsite FROM dbo.Cache_ParentAccounts 
						WHERE IdAccountGroup=@IdAccountGroup AND IdAccount=@IdAccount
					
	
	SET @IdAccount=dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount)


	SELECT ISNULL(a.FirstName,'') as 'FirstName',
			ISNULL(a.LastName,'') as 'LastName',
			a.Email,
			a.IdAppUser,
			a.IdAgent as IdRecord ,
			a.RecordType,
			ISNULL(a.ContactEmail,'') as 'ContactEmail',
			ISNULL(a.ContactWebsite,'') as 'ContactWebsite',
			ISNULL(a.ContactMobile,'') as 'ContactMobile',
			AgentPhoto = ISNULL(c.ProfileImageUrl ,ISNULL(b.AgentPhoto, ''))
	FROM dbo.vw_AppUser_AppUserContexts a
	LEFT JOIN dbo.Cache_Agent b
	ON a.IdAccount = b.IdAccount AND a.IdAccountGroup = b.IdAccountGroup AND a.IdAgent = b.IdAgent AND b.IdWebsite=@IdWebsite
	LEFT JOIN AppUser_ProfileInfo c
	ON a.IdAppUser = c.IdAppUser
	WHERE dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup,a.IdAccount)=@IdAccount
	AND Active='Y' 
		
END

GO

GRANT EXEC
	ON [dbo].usp_Project_GetUsers
	TO [crm]