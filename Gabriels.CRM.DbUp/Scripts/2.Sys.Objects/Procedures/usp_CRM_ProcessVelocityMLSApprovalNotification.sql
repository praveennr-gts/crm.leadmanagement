SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_ProcessVelocityMLSApprovalNotification]
	@IdAppUserContext INT
	,@MLSName NVARCHAR(500)
AS
BEGIN
	DECLARE @IdNotificationType INT, @MLS_Name NVARCHAR(500)

	SELECT @IdNotificationType = IdNotificationType
	FROM NotificationType
	WHERE [Description] = 'Velocity MLS Approval Notification'

	SET @MLS_Name = '{"MLSName":'+@MLSName+'}'

	EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
	,@Comments = 'Velocity MLS Approval Notification'
	,@IdAppUserContext = @IdAppUserContext
	,@NotificationData = @MLS_Name
END
GO
GRANT EXEC
	ON [dbo].usp_CRM_ProcessVelocityMLSApprovalNotification
	TO [crm]

