SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_SaveAutomationNotification') IS NOT NULL
	DROP PROCEDURE usp_Utility_SaveAutomationNotification
GO

CREATE PROCEDURE [dbo].[usp_Utility_SaveAutomationNotification] @IdMkListingAutomation INT
	,@AutomationNotificationTVP AutomationNotificationTVP READONLY
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM MkListingAutomation
	WHERE IdMkListingAutomation = @IdMkListingAutomation

	DELETE
	FROM MkListingAutomation_Notification
	WHERE IdMkListingAutomation = @IdMkListingAutomation

	INSERT INTO MkListingAutomation_Notification (
		IdMkListingAutomation
		,IdAppUser
		,NotificationBody
		,IdStatus
		,ValidationToken
		,IdNotificationType
		)
	SELECT @IdMkListingAutomation
		,c.IdAppUser
		,a.NotificationBody
		,0
		,a.ValidationToken
		,a.NotificationType
	FROM @AutomationNotificationTVP a
	INNER JOIN Cache_Agent b ON a.IdAgent = b.IdAgent
	INNER JOIN dbo.vw_AppUser_AppUserContexts c ON b.IdAgent = c.IdAgent
		AND c.DefaultContext = 1
		AND b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE c.Active = 'Y'
		AND b.IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_SaveAutomationNotification
	TO [crm]