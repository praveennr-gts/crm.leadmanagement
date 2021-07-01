SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Admin_SetCityHomesUserActive] @IdAppUser INT
AS
BEGIN
	UPDATE AppUser
	SET Active = 'Y'
	WHERE IdAppUser = @IdAppUser

	INSERT INTO UserActivateDeactivateLogs (
		IdAppuser
		,Active
		,LoggedDate
		)
	SELECT @IdAppuser
		,'Y'
		,GETDATE()
END
GO

GRANT EXEC
	ON [dbo].usp_Admin_SetCityHomesUserActive
	TO [crm]