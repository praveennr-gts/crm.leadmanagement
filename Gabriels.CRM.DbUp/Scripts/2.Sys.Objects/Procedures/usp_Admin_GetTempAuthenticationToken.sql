SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Admin_GetTempAuthenticationToken') IS NOT NULL
	DROP PROCEDURE usp_Admin_GetTempAuthenticationToken
GO

CREATE PROCEDURE [dbo].[usp_Admin_GetTempAuthenticationToken] @IdAppUser INT
	,@AuthenticationToken VARCHAR(200)
AS
BEGIN
	DECLARE @IdAccount INT
		,@IdAccountGroup INT
		,@IdWebsite INT
		,@TempAuthenticationToken VARCHAR(200)
		,@AccountHierarchy VARCHAR(200)
		,@IdAppUserContext INT

	-- Verify if the existing user has permission to perform this action			
	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@AccountHierarchy = AccountHierarchy
		,@IdAppUserContext = IdAppUserContext
	FROM dbo.vw_AppUser_AppUserContexts a WITH (NOLOCK)
	WHERE AuthenticationToken = @AuthenticationToken
		AND 1 = CASE 
			WHEN ActiveContext = 1
				THEN 1
			ELSE DefaultContext
			END

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SET @TempAuthenticationToken = ''

	IF EXISTS (
			SELECT 1
			FROM dbo.AppUser_Contexts WITH (NOLOCK)
			WHERE (
					(
						[dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount) = @IdAccount
						OR @IdAccount = 0
						)
					OR (
						@IdAccount = 83246
						AND [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup, IdAccount) IN (
							517
							,3001
							)
						)
					OR (AccountHierarchy LIKE @AccountHierarchy + '%')
					)
				AND IdAccountGroup = @IdAccountGroup
				AND IdAppUserContext = @IdAppUserContext
			)
	BEGIN
		SET @TempAuthenticationToken = NEWID()

		INSERT INTO dbo.Process_TempAuthenticationToken (
			IdAppUser
			,TempAuthenticationToken
			,DateExpired
			,Active
			)
		VALUES (
			@IdAppUser
			,@TempAuthenticationToken
			,DATEADD(HOUR, 1, GETDATE())
			,'Y'
			)
	END

	SELECT @TempAuthenticationToken AS TempAuthenticationToken
END
GO

GRANT EXEC
	ON [dbo].usp_Admin_GetTempAuthenticationToken
	TO [crm]