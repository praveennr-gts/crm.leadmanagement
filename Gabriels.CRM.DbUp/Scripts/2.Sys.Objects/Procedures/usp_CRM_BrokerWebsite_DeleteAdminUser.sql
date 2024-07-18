SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_DeleteAdminUser] @IdAppUser INT
	,@IdAccountGroup INT
	,@IdAccount INT
AS
BEGIN
	DECLARE @IdAppUserContext INT

	SET @IdAppUserContext = (
			SELECT IdAppUserContext
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppUser
			)

	IF EXISTS (
			SELECT TOP 1 1
			FROM vw_AppUser_AppUserContexts
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND IdAppUser = @IdAppUser
			)
	BEGIN
		DELETE
		FROM AppUser_ProfileInfo
		WHERE IdAppUser = @IdAppUser

		DELETE
		FROM AppUser_Context_Roles
		WHERE IdAppUserContext = @IdAppUserContext

		DELETE
		FROM AppUser_Contexts
		WHERE IdAppUser = @IdAppUser

		DELETE
		FROM AppUser
		WHERE IdAppUser = @IdAppUser
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_DeleteAdminUser
	TO [crm]
