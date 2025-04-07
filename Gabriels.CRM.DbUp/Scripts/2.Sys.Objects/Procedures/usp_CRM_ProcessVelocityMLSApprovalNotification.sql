SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_ProcessVelocityMLSApprovalNotification] @IdAppUserContext INT
	,@MLSName NVARCHAR(500)
	,@IsNewMLS BIT = 0
AS
BEGIN
	--- This SP is used for sending the Existing and New MLS notification for Broker.
	DECLARE @IdNotificationType INT
		,@MLS_Name NVARCHAR(500)
		,@NotificationTypeName VARCHAR(300)

	IF (@IsNewMLS = 0)
	BEGIN
		SELECT @IdNotificationType = IdNotificationType
			,@NotificationTypeName = [Description]
		FROM NotificationType
		WHERE [Description] = 'Velocity MLS Approval Notification'
	END
	ELSE
	BEGIN
		SELECT @IdNotificationType = IdNotificationType
			,@NotificationTypeName = [Description]
		FROM NotificationType
		WHERE [Description] = 'Velocity Add New MLS Notification'
	END

	SET @MLS_Name = '{"MLSName":' + @MLSName + '}'

	EXEC [usp_CRM_AddEmailNotification] @IdNotificationType = @IdNotificationType
		,@Comments = @NotificationTypeName
		,@IdAppUserContext = @IdAppUserContext
		,@NotificationData = @MLS_Name
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_ProcessVelocityMLSApprovalNotification
	TO [crm]