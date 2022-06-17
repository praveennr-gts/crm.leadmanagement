SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_GetAppUser]
	@Email VARCHAR(500) = NULL,
	@Password VARCHAR(500) = NULL,
	@AuthenticationToken VARCHAR(500) = NULL,
	@IdWebsite INT
AS
BEGIN

	----------------------------------------------------
	-- Temp Variables
	----------------------------------------------------
	DECLARE @IdAppUser INT, @IdAccountGroup INT

	SET @IdAccountGroup = (SELECT TOP 1 IdAccountGroup FROM Cache_ParentAccounts WHERE ClientIdWebSite = @IdWebsite)
			
	----------------------------------------------------
	-- Get App User & Account Info
	----------------------------------------------------

	IF @AuthenticationToken IS NOT NULL
		BEGIN
			IF EXISTS(SELECT * FROM dbo.Process_TempAuthenticationToken
				WHERE TempAuthenticationToken = @AuthenticationToken
				AND DateExpired > GETDATE() AND Active = 'Y')
			BEGIN
				SELECT @IdAppUser = a.IdAppUser
				FROM dbo.Process_TempAuthenticationToken a
					INNER JOIN dbo.AppUser b ON a.IdAppUser = b.IdAppUser
				WHERE a.TempAuthenticationToken = @AuthenticationToken
				
				-- Deactive the token
				UPDATE dbo.Process_TempAuthenticationToken
				SET Active = 'N', DateExpired = GETDATE()
				WHERE TempAuthenticationToken = @AuthenticationToken
			END
			ELSE			
				SELECT @IdAppUser = IdAppUser
				FROM dbo.AppUser a
				WHERE AuthenticationToken = @AuthenticationToken 
					AND Active = 'Y'					
		END
	ELSE
		BEGIN
			SET @IdAppUser = (SELECT TOP 1 IdAppUser
			FROM vw_AppUser_AppUserContexts a
			INNER JOIN Cache_ParentAccounts cp
			ON a.IdAccountGroup = cp.IdAccountGroup AND a.IdAccount = cp.IdAccount
			WHERE Email = @Email 
				AND DefaultContext = 1
				AND (cp.IdWebsite = @IdWebsite OR ISNULL(@IdWebsite,0) = 0)
				AND Password = @Password 
				AND Active = 'Y')
		END

	
	IF @IdAppUser IS NOT NULL
		BEGIN
			EXEC usp_CRM_GetAppUserDetails @IdAppUser
		END

	----------------------------------------------------
	-- Log Activity
	----------------------------------------------------

	IF @Email IS NOT NULL
		BEGIN
			INSERT INTO dbo.Log_LoginRequest
			(
				Email, LoginDate, IdAppuser, IdWebsite
			)
			VALUES
			(
				@Email, GETDATE(), @IdAppuser, @IdWebsite
			)		
		END

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUser
	TO [crm]


