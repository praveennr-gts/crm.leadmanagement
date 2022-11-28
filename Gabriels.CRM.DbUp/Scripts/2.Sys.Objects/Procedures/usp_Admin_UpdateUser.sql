SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Admin_UpdateUser] @IdAppUser INT
	,@Password VARCHAR(500) = NULL
	,@Active CHAR(1) = NULL
	,@LoggedIdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent NVARCHAR(50)
		,@TemplateHeaderLogo VARCHAR(500)
		,@DeactivateUserData BIT = 0
		,@IdAppuserContext INT
		,@Recordtype INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdAgent = IdAgent
		,@Recordtype = RecordType
		,@IdAppuserContext = IdAppuserContext
	FROM vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUser
		AND DefaultContext = 1

	SELECT @TemplateHeaderLogo = TemplateHeaderLogo
	FROM dbo.Configuration_Feature WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND (
			IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)
			OR IdAccount = 0
			)

	IF (dbo.udf_IsUserAuthorizedByContext(@LoggedIdAppUserContext, 'deactivate-users') = 1)
	BEGIN
		SET @DeactivateUserData = 1
	END

	IF @Active = 'N'
		AND EXISTS (
			SELECT TOP 1 1
			FROM dbo.AppUser WITH (NOLOCK)
			WHERE IdAppUser = @IdAppUser
				AND Active = 'Y'
			)
		AND @DeactivateUserData = 1
	BEGIN
		SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

		UPDATE dbo.AppUser
		WITH (ROWLOCK)

		SET Active = 'N'
			,DeactivatedDate = GETDATE()
		WHERE IdAppUser = @IdAppUser

		INSERT INTO UserActivateDeactivateLogs (
			IdAppuser
			,Active
			,LoggedDate
			,LoggedInIdAppUserContext
			)
		SELECT @IdAppuser
			,'N'
			,GETDATE()
			,@LoggedIdAppUserContext

		EXEC [usp_CRM_RemoveInactiveUserData] @IdAppUser = @IdAppUser
			,@IdAccountGroup = @IdAccountGroup
			,@IdAccount = @IdAccount
			,@IdAgent = @IdAgent
	END

	UPDATE dbo.AppUser
	WITH (ROWLOCK)

	SET Password = ISNULL(@Password, Password)
		,Active = ISNULL(@Active, Active)
	WHERE IdAppUser = @IdAppUser

	IF @Active = 'Y'
	BEGIN
		INSERT INTO UserActivateDeactivateLogs (
			IdAppuser
			,Active
			,LoggedDate
			,LoggedInIdAppUserContext
			)
		SELECT @IdAppuser
			,'Y'
			,GETDATE()
			,@LoggedIdAppUserContext
	END

	SELECT IdAppUser
		,Email
		,FirstName
		,LastName
		,IdAgent AS IdRecord
		,RecordType
		,ReplyToEmail
		,Active
		,LeadRoutingEnabled
		,TemplateHeaderLogo = @TemplateHeaderLogo
	FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser AND DefaultContext = 1
END
GO

GRANT EXEC
	ON [dbo].usp_Admin_UpdateUser
	TO [crm]