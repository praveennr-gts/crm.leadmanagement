SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsite_DeleteAdminUser] @IdAppuser INT
	,@IdAccountgroup INT
	,@IdAccount INT
AS
BEGIN
	DECLARE @IdAppuserContext INT

	SET @IdAppuserContext = (
			SELECT IdAppuserContext
			FROM AppUser_Contexts
			WHERE IdAppuser = @IdAppuser
			)

	IF EXISTS (
			SELECT TOP 1 1
			FROM vw_AppUser_AppUserContexts
			WHERE IdAccountGroup = @IdAccountgroup
				AND IdAccount = @IdAccount
				AND IdAppuser = @IdAppuser
			)
	BEGIN
		DELETE
		FROM AppUser_ProfileInfo
		WHERE IdAppUser = @IdAppuser

		DELETE
		FROM AppUser_Context_Roles
		WHERE IdAppUserContext = @IdAppuserContext

		DELETE
		FROM AppUser_Contexts
		WHERE IdAppUser = @IdAppuser

		DELETE
		FROM AppUser
		WHERE IdAppUser = @IdAppuser
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_DeleteAdminUser
	TO [crm]
