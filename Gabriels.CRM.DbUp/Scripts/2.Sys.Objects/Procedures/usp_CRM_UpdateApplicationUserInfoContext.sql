SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_CRM_UpdateApplicationUserInfoContext]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_CRM_UpdateApplicationUserInfoContext]
END
GO 

CREATE PROCEDURE [dbo].[usp_CRM_UpdateApplicationUserInfoContext]
	@IdAppUser INT,
	@IdAppUserContext INT
AS
BEGIN

	UPDATE dbo.AppUser
	SET 
		IdAccountGroup = (SELECT IdAccountGroup FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext),
		IdAccount = (SELECT IdAccount FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext)
	WHERE IdAppUser = @IdAppUser

	UPDATE dbo.AppUser_Contexts 
	 SET IsActive = 0
	WHERE IdAppUser = @IdAppUser

	UPDATE dbo.AppUser_Contexts 
	 SET IsActive = 1
	WHERE IdAppUserContext=@IdAppUserContext
	
END	
GO

GRANT EXEC ON [dbo].[usp_CRM_UpdateApplicationUserInfoContext] TO [crm]