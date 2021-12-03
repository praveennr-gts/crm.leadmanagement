SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_UpdateAppUser_UINotification @IdAppUserContext INT
	,@IdUINotificationType INT
	,@Status INT = NULL
AS
BEGIN
	DECLARE @IdAppUser INT

	SELECT @IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	UPDATE AppUser_UINotification
	SET IdUINotificationStatus = ISNULL(@Status, IdUINotificationStatus)
		,DateUpdated = GETDATE()
	WHERE IdAppUser = @IdAppUser
		AND IdUINotificationType = @IdUINotificationType
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateAppUser_UINotification
	TO [crm]