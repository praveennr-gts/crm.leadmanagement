SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROC usp_Utility_GetActiveEmailNotificationTypes
AS
BEGIN
	SELECT IdNotificationType
		,[Description]
	FROM NotificationType
	WHERE IsActive = 1
	ORDER BY IdNotificationType
END
GO

GRANT EXEC
	ON [dbo].[usp_Utility_GetActiveEmailNotificationTypes]
	TO [crm]
