SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Admin_GetTempAuthenticationToken') IS NOT NULL
	DROP PROCEDURE usp_Admin_GetTempAuthenticationToken
GO

CREATE PROCEDURE [dbo].[usp_Admin_GetTempAuthenticationToken]
	@IdAppUser INT,
	@AuthenticationToken VARCHAR(200)
AS
BEGIN
	DECLARE @IdAccount INT,
			@IdAccountGroup INT,
			@IdWebsite INT,
			@TempAuthenticationToken VARCHAR(200),
			@AccountHierarchy VARCHAR(200)
	-- Verify if the existing user has permission to perform this action			

	SELECT @IdAccount = IdAccount, @IdAccountGroup = IdAccountGroup, @AccountHierarchy=AccountHierarchy
	FROM dbo.AppUser a WITH(NOLOCK)
    WHERE AuthenticationToken = @AuthenticationToken
	
	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount)

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH(NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup AND IdAccount = @IdAccount
	
	SET @TempAuthenticationToken = ''
	
	IF EXISTS (SELECT 1 FROM dbo.AppUser WITH(NOLOCK) 
				WHERE (([dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup,IdAccount) = @IdAccount OR @IdAccount = 0)
						OR (@IdAccount=83246 AND [dbo].[udf_CRM_GetPrimaryAccount](IdAccountGroup,IdAccount) IN(517,3001)) OR (AccountHierarchy LIKE @AccountHierarchy+'%'))
						AND IdAccountGroup = @IdAccountGroup AND IdAppUser = @IdAppUser)
	BEGIN
		SET @TempAuthenticationToken = NEWID()
		
		INSERT INTO dbo.Process_TempAuthenticationToken(IdAppUser, TempAuthenticationToken, DateExpired, Active)
		VALUES(@IdAppUser, @TempAuthenticationToken, DATEADD(HOUR, 1, GETDATE()), 'Y')
	END
	
	SELECT @TempAuthenticationToken AS TempAuthenticationToken
END

GO

GRANT EXEC
	ON [dbo].usp_Admin_GetTempAuthenticationToken
	TO [crm]