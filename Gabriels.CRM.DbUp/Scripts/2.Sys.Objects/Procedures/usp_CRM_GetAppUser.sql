SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sysobjects WHERE id = object_id(N'[dbo].[usp_CRM_GetAppUser]') AND OBJECTPROPERTY(id, N'IsProcedure') = 1 )
BEGIN
    DROP PROCEDURE [dbo].[usp_CRM_GetAppUser]
END
GO 

CREATE PROCEDURE [dbo].[usp_CRM_GetAppUser]
	@Email VARCHAR(500) = NULL,
	@Password VARCHAR(500) = NULL,
	@AuthenticationToken VARCHAR(500) = NULL
AS
BEGIN

	----------------------------------------------------
	-- Temp Variables
	----------------------------------------------------
	DECLARE @IdAppUser INT
			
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
			SELECT @IdAppUser = IdAppUser
			FROM dbo.AppUser a
			WHERE Email = @Email 
				AND Password = @Password 
				AND Active = 'Y'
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
				Email, LoginDate
			)
			VALUES
			(
				@Email, GETDATE()
			)		
		END

END


GO

GRANT EXEC ON [dbo].[usp_CRM_GetAppUser] TO [crm]