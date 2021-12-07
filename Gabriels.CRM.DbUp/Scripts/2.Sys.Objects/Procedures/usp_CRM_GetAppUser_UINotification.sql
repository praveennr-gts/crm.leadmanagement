SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE usp_CRM_GetAppUser_UINotification @IdAppUserContext INT
	,@UpdateNewToUnread BIT = 0
AS
BEGIN
	DECLARE @IdAppUser INT

	SELECT @IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT a.IdUINotificationType
		,a.UINotificationName
		,a.UINotificationData
		,a.IsDefaultNotification
		,b.IdUINotificationStatus AS 'Status'
		,b.DateAdded
		,b.DateUpdated
		,a.AllowRead
		,a.AllowRemove
	FROM Configuration_UINotification a
	INNER JOIN AppUser_UINotification b ON a.IdUINotificationType = b.IdUINotificationType
		AND b.IdAppUser = @IdAppUser
	WHERE b.IdUINotificationStatus NOT IN (
			3
			,5
			)

	IF @UpdateNewToUnread = 1
		UPDATE AppUser_UINotification
		SET IdUINotificationStatus = 1
		WHERE IdAppUser = @IdAppUser
			AND IdUINotificationStatus = 0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetAppUser_UINotification
	TO [crm]