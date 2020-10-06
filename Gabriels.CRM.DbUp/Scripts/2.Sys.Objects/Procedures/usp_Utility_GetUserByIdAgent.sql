SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetUserByIdAgent') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetUserByIdAgent
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetUserByIdAgent] 
	@IdAgent VARCHAR(50)
AS
BEGIN

	DECLARE @AuthenticationToken VARCHAR(500)

	SELECT @AuthenticationToken = AuthenticationToken
		FROM AppUser WHERE IdRecord = @IdAgent

	EXEC usp_Utility_GetAgentByIdAgentOrAuthenticationToken @AuthenticationToken

END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetUserByIdAgent
	TO [crm]