SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Admin_UpdateUser') IS NOT NULL
	DROP PROCEDURE usp_Admin_UpdateUser
GO

CREATE PROCEDURE [dbo].[usp_Admin_UpdateUser] @IdAppUser INT
	,@Password VARCHAR(500) = NULL
	,@Active CHAR(1) = NULL
	,@LoggedIdAppUserContext INT = NULL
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
		,@IdAgent = IdRecord
		,@Recordtype = RecordType
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	SELECT @IdAppuserContext = IdAppuserContext
	FROM AppUser_Contexts
	WHERE IdAppuser = @IdAppUser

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
			SELECT 1
			FROM dbo.AppUser WITH (NOLOCK)
			WHERE IdAppUser = @IdAppUser
				AND Active = 'Y'
			)
		AND @DeactivateUserData = 1
	BEGIN
		SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

		EXEC [usp_CRM_RemoveInactiveUserData] @IdAppuser = @IdAppUser
			,@IdAccountGroup = @IdAccountGroup
			,@IdAccount = @IdAccount
			,@IdAgent = @IdAgent
	END
	ELSE
	BEGIN
		UPDATE dbo.AppUser
		WITH (ROWLOCK)
		SET Active = 'N'
			,DeactivatedDate = GETDATE()
		WHERE IdAppUser = @IdAppUser
	END

	UPDATE dbo.AppUser
	WITH (ROWLOCK)
	SET Password = ISNULL(@Password, Password)
		,Active = ISNULL(@Active, Active)
	WHERE IdAppUser = @IdAppUser

	IF @IdAccountGroup = 530
		AND @Active = 'N'
	BEGIN
		EXEC [172.20.20.20].[REALESTATE_ADMIN].[dbo].[uspAdmin_Agents_DeleteManuallyEnteredByIdAgent] @pIdUser = 10252739 --xcelerate user
			,@pIdAccountGroup = @IdAccountGroup
			,@pIdPermission = 93
			,@pIdAccount = @IdAccount
			,@pIdAgent = @IdAgent
			,@pIPAddress = 'Xcelerate CRM'
	END

	SELECT IdAppUser
		,Email
		,FirstName
		,LastName
		,IdRecord
		,RecordType
		,ReplyToEmail
		,Active
		,LeadRoutingEnabled
		,TemplateHeaderLogo = @TemplateHeaderLogo
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser
END
GRANT EXEC
	ON [dbo].usp_Admin_UpdateUser
	TO [crm]
