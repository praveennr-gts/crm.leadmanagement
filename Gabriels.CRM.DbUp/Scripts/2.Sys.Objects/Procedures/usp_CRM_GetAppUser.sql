SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetAppUser') IS NOT NULL
    DROP PROCEDURE usp_CRM_GetAppUser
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

	DECLARE @IdAppUser INT,
			@IdAccountGroup INT,
			@IdAccount INT,
			@PrimaryAccount INT
			
	----------------------------------------------------
	-- Get App User & Account Info
	----------------------------------------------------

	IF @AuthenticationToken IS NOT NULL
		BEGIN
			IF EXISTS(SELECT * FROM dbo.Process_TempAuthenticationToken
				WHERE TempAuthenticationToken = @AuthenticationToken
				AND DateExpired > GETDATE() AND Active = 'Y')
			BEGIN
				SELECT @IdAppUser = a.IdAppUser,
					@IdAccountGroup = b.IdAccountGroup,
					@IdAccount = b.IdAccount
				FROM dbo.Process_TempAuthenticationToken a
				INNER JOIN dbo.AppUser b ON a.IdAppUser = b.IdAppUser
				WHERE a.TempAuthenticationToken = @AuthenticationToken
				
				-- Deactive the token
				UPDATE dbo.Process_TempAuthenticationToken
				SET Active = 'N', DateExpired = GETDATE()
				WHERE TempAuthenticationToken = @AuthenticationToken
			END
			ELSE			
				SELECT
					@IdAppUser					= IdAppUser,
					@IdAccountGroup				= IdAccountGroup,
					@IdAccount					= IdAccount
				FROM dbo.AppUser a
				WHERE AuthenticationToken = @AuthenticationToken AND Active = 'Y'					
		END
	ELSE
		BEGIN
			SELECT
				@IdAppUser					= IdAppUser,
				@IdAccountGroup				= IdAccountGroup,
				@IdAccount					= IdAccount
			FROM dbo.AppUser a
			WHERE Email = @Email AND Password = @Password AND Active = 'Y'
		END


	SET @PrimaryAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount)

	PRINT @IdAppUser
	----------------------------------------------------
	-- Return App User
	----------------------------------------------------

	SELECT
		IdAppUser					= a.IdAppUser,
		Email						= a.Email,
		FirstName					= a.FirstName,
		LastName					= a.LastName,
		IdAccountGroup				= a.IdAccountGroup,
		IdAccount					= @PrimaryAccount,
		IdRecord					= a.IdRecord,
		RecordType					= a.RecordType,
		FacebookUrl					= a.FacebookUrl,
		TwitterUrl					= a.TwitterUrl,
		LinkedInUrl					= a.LinkedInUrl,
		GoogleSyncEnabled			= ISNULL(ag.GoogleSyncEnabled,'N'),
		ExchangeSyncEnabled			= ISNULL(ae.ExchangeSyncEnabled,'N'),
		FeatureConfiguration		= ISNULL(b.Configuration,''),
		UserFeatures				= ISNULL(af.Features, ''),
		TemplateHeaderLogo			= ISNULL(b.TemplateHeaderLogo, ''),
		AuthenticationToken			= a.AuthenticationToken,
		IdWebsite					= c.IdWebsite,
		WebsiteURL					= c.WebsiteURL,
		LeadRoutingEnabled			= a.LeadRoutingEnabled,
		UTCOffsetMinutes			= b.UTCOffsetMinutes,
		IdNotificationPreference	= a.IdNotificationPreference,
		InstagramUrl				= ISNULL(a.InstagramUrl,''),
		ContactEmail				= ISNULL(a.ContactEmail,''),
		ContactMobile				= ISNULL(a.ContactMobile,''),
		ContactWebsite				= ISNULL(a.ContactWebsite,''),
		RealtorProfileUrl			= ISNULL(a.RealtorProfileUrl,'')
	FROM dbo.AppUser a
		LEFT JOIN dbo.AppUser_GoogleSync ag 
			ON a.IdAppUser = ag.IdAppUser
		LEFT JOIN dbo.AppUser_ExchangeSync ae
			ON a.IdAppUser = ae.IdAppUser
		LEFT JOIN dbo.Configuration_Feature b
			ON a.IdAccountGroup = b.IdAccountGroup AND (b.IdAccount = @PrimaryAccount OR b.IdAccount = 0)
		LEFT JOIN dbo.AppUser_Features af
			ON a.IdAppUser = af.IdAppUser
		INNER JOIN dbo.Cache_ParentAccounts c
			ON a.IdAccountGroup = c.IdAccountGroup AND a.IdAccount = c.IdAccount
	WHERE a.IdAppUser = @IdAppUser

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
