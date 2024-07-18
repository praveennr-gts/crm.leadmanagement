SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_UpdateAdminUser] @IdAppUser INT
	,@IdAccountGroup INT
	,@IdAccount INT
	,@Email NVARCHAR(300) = NULL
	,@Name NVARCHAR(300) = NULL
	,@Active BIT = NULL
	,@ProfileImageUrl NVARCHAR(300) = NULL
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM vw_AppUser_AppUserContexts
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount
				AND IdAppUser = @IdAppUser
			)
	BEGIN
		UPDATE Appuser
		SET [Email] = ISNULL(@Email, Email)
			,[FirstName] = ISNULL(@Name, FirstName)
			,[Active] = ISNULL(CASE 
					WHEN (@Active = 1)
						THEN 'Y'
					ELSE 'N'
					END, Active)
		WHERE IdAppUser = @IdAppUser

		UPDATE AppUser_ProfileInfo
		SET ProfileImageUrl = ISNULL(@ProfileImageUrl, ProfileImageUrl)
		WHERE IdAppUser = @IdAppUser
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_UpdateAdminUser
	TO [crm]