SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetUserByIdAgentAndIdAccountGroup') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetUserByIdAgentAndIdAccountGroup
GO

CREATE  PROCEDURE [dbo].[usp_Utility_GetUserByIdAgentAndIdAccountGroup] 
	@IdAgent VARCHAR(50),
	@IdAccountGroup INT
AS
BEGIN

	DECLARE @AuthenticationToken VARCHAR(500)

	SELECT @AuthenticationToken = AuthenticationToken
		FROM vw_AppUser_AppUserContexts WHERE IdAgent = @IdAgent AND IdAccountGroup=@IdAccountGroup

	EXEC usp_Utility_GetAgentByIdAgentOrAuthenticationToken @AuthenticationToken

END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetUserByIdAgentAndIdAccountGroup
	TO [crm]