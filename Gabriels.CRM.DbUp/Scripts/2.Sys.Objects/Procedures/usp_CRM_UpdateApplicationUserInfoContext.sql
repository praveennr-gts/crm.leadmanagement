SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateApplicationUserInfoContext]
	@IdAppUser INT,
	@IdAppUserContext INT
AS
BEGIN	

	UPDATE dbo.AppUser_Contexts 
	 SET IsActive = 0
	WHERE IdAppUser = @IdAppUser

	UPDATE dbo.AppUser_Contexts 
	 SET IsActive = 1
	WHERE IdAppUserContext=@IdAppUserContext	
	
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateApplicationUserInfoContext
	TO [crm]