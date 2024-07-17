SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_BrokerWebsite_UpdateAdminUser] @IdAppuser INT
	,@IdAccountgroup INT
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
			WHERE IdAccountGroup = @IdAccountgroup
				AND IdAccount = @IdAccount
				AND IdAppuser = @IdAppuser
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
		WHERE IdAppuser = @IdAppuser

		UPDATE AppUser_ProfileInfo
		SET ProfileImageUrl = ISNULL(@ProfileImageUrl, ProfileImageUrl)
		WHERE IdAppuser = @IdAppuser
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsite_UpdateAdminUser
	TO [crm]