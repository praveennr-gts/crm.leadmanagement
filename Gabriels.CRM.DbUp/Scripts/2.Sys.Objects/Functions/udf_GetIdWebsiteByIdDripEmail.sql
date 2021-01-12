SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Robert Gheorghitoiu
-- Create date: 01.08.2019
-- Description:	The function is used for getting the idWebsite by idDripEmail
-- =============================================
--SELECT dbo.udf_GetIdWebsiteByIdDripEmail(1)
CREATE OR ALTER FUNCTION udf_GetIdWebsiteByIdDripEmail 
(
	@idDripEmail int
)
RETURNS INT
AS
BEGIN
	IF(EXISTS(SELECT TOP 1 1 FROM Queue_DripEmail WHERE IdDripEmail = @idDripEmail))
	BEGIN
		DECLARE  @IdAccount INT, @IdAccountGroup INT;

		SELECT @IdAccount = IdAccount, @IdAccountGroup = IdAccountGroup 
		FROM dbo.vw_AppUser_AppUserContexts WHERE AuthenticationToken = (SELECT TOP 1 AuthenticationToken FROM Queue_DripEmail WHERE IdDripEmail = @idDripEmail)
		AND DefaultContext = 1

		RETURN 
			(SELECT TOP 1 IdWebsite
			FROM dbo.Cache_ParentAccounts WITH(NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount))
	END
	
	RETURN NULL;
END
GO

GRANT EXEC ON udf_GetIdWebsiteByIdDripEmail
TO CRM
GO