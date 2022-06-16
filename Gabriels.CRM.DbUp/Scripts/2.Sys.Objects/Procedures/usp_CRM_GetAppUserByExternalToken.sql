SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_GetAppUserByExternalToken]
	@AuthenticationToken VARCHAR(500)
AS
BEGIN

	----------------------------------------------------
	-- Temp Variables
	----------------------------------------------------
	DECLARE @IdAppUser INT, @IdAccountGroup INT, @IdAccount INT, @IdWebsite INT
			
	----------------------------------------------------
	-- Get App User & Account Info
	----------------------------------------------------

	SELECT @IdAppUser = a.IdAppUser
	FROM dbo.AppUser a
	INNER JOIN dbo.AppUser_ExternalApi ae ON a.IdAppUser = ae.IdAppUser
	WHERE ae.AuthenticationToken = @AuthenticationToken 
		AND ae.Active = 'Y'

	SELECT @IdAccountGroup = IdAccountGroup,
			@IdAccount = IdAccount
	FROM vw_AppUser_AppUserContexts 
	WHERE IdAppUser = @IdAppUser
	AND DefaultContext = 1

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
	AND IdAccount = @IdAccount
	
	IF @IdAppUser IS NOT NULL
		BEGIN
			EXEC usp_CRM_GetAppUserDetails @IdAppUser
		END

	----------------------------------------------------
	-- Log Activity
	----------------------------------------------------

	IF @IdAppUser IS NOT NULL
		BEGIN
			INSERT INTO dbo.Log_LoginRequest
			(
				Email, LoginDate, IdAppuser, IdWebsite
			)
			VALUES
			(
				@IdAppUser, GETDATE(), @IdAppUser, @IdWebsite
			)		
		END

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUserByExternalToken
	TO [crm]


