SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_GetUserByIdAgent] 
	@IdAgent VARCHAR(50)
AS
BEGIN

	DECLARE @AuthenticationToken VARCHAR(500)

	SELECT @AuthenticationToken = AuthenticationToken
		FROM dbo.vw_AppUser_AppUserContexts WHERE IdAgent = @IdAgent AND DefaultContext = 1

	EXEC usp_Utility_GetAgentByIdAgentOrAuthenticationToken @AuthenticationToken

END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetUserByIdAgent
	TO [crm]