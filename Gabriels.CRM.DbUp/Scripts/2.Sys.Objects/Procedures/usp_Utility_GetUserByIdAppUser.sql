SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetUserByIdAppUser') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetUserByIdAppUser
GO

CREATE  PROCEDURE [dbo].[usp_Utility_GetUserByIdAppUser] 
	@IdAppUser INT
AS
BEGIN

	DECLARE @AuthenticationToken VARCHAR(500)

	SELECT @AuthenticationToken = AuthenticationToken
		FROM AppUser WHERE IdAppUser = @IdAppUSer

	EXEC usp_Utility_GetAgentByIdAgentOrAuthenticationToken @AuthenticationToken

END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetUserByIdAppUser
	TO [crm]