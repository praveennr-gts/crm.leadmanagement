SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Project_GetUserDetails') IS NOT NULL
	DROP PROCEDURE usp_Project_GetUserDetails
GO

CREATE PROCEDURE [dbo].[usp_Project_GetUserDetails]
	@IdAccountGroup INT,
	@IdAccount INT
AS
BEGIN
	
	DECLARE @IdWebsite INT

	SELECT @IdWebsite=IdWebsite FROM dbo.Cache_ParentAccounts 
						WHERE IdAccountGroup=@IdAccountGroup AND IdAccount=@IdAccount
					
	
	SET @IdAccount=dbo.udf_CRM_GetPrimaryAccount(@IdAccountGroup,@IdAccount)


	SELECT 
		ISNULL(a.FirstName,'') as 'FirstName',
		ISNULL(a.LastName,'') as 'LastName',
		a.Email,
		a.IdAppUser,
		a.IdAgent AS IdRecord ,
		a.RecordType,
		ISNULL(a.ContactEmail,'') as 'ContactEmail',
		ISNULL(a.ContactWebsite,'') as 'ContactWebsite',
		ISNULL(a.ContactMobile,'') as 'ContactMobile',
		AgentPhoto = ISNULL(c.ProfileImageUrl ,ISNULL(b.AgentPhoto, ''))
	FROM dbo.vw_AppUser_AppUserContexts a
		LEFT JOIN dbo.Cache_Agent b
			ON a.IdAccount = b.IdAccount 
			AND a.IdAccountGroup = b.IdAccountGroup 
			AND a.IdAgent = b.IdAgent 
			AND b.IdWebsite = @IdWebsite
			AND a.DefaultContext = 1
		LEFT JOIN AppUser_ProfileInfo c
			ON a.IdAppUser = c.IdAppUser
	WHERE dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup,a.IdAccount) = @IdAccount
		AND Active='Y' 
		
END
GO

GRANT EXEC
	ON [dbo].usp_Project_GetUserDetails
	TO [crm]