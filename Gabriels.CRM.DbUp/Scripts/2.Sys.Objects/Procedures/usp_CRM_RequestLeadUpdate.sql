SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_RequestLeadUpdate] @IdLead INT
	,@Comments VARCHAR(MAX)
	,@IdAppUser INT = NULL
AS
BEGIN
	DECLARE @IdLeadActivity INT
		,@LeadActivityType INT

	SELECT @LeadActivityType = ActivityType
	FROM ActivityType
	WHERE Description = 'Request Update to Agent'

	-- IdNotificationType = 40 - Request for Lead Update  
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM [Configuration_UnsubscribedNotifications]
			WHERE IdAppuser = @IdAppUser
				AND IdNotificationType = 40
			)
	BEGIN
		INSERT INTO dbo.Queue_EmailNotification (
			IdNotificationType
			,IdLead
			,IdShowingEvent
			,IdListingAgent
			,ProcessStatus
			,Comments
			,IdAppuser
			)
		VALUES (
			40
			,-- IdNotificationType - int  
			@IdLead
			,-- IdLead - int  
			NULL
			,-- IdShowingEvent - int  
			NULL
			,-- IdListingAgent - varchar(200)  
			(
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)
			,-- ProcessStatus - int  
			@Comments -- Comments - varchar(4000)  
			,@IdAppUser
			)

		DECLARE @IdNotificationEmail INT = SCOPE_IDENTITY();

		EXEC usp_CRM_Redis_AddNotification @IdNotificationEmail
	END

	-- Adding the activity to the lead  
	EXEC @IdLeadActivity = usp_CRM_AppendLeadActivity @IdLead = @IdLead
		,@ActivityType = @LeadActivityType
		,@IdAgent = ''
		,@Comments = @Comments
		,@IdAppUser = @IdAppUser

	-- Insert Valuse into RequestLeadUpdateActivityLog
	INSERT INTO RequestLeadUpdateActivityLog (
		IdLeadActivity
		,IdNotificationEmail
		,IdLeadActivity_ReplyToRequestUpdate
		,IdNotificationEmail_Reply
		)
	VALUES (
		@IdLeadActivity
		,@IdNotificationEmail
		,NULL
		,NULL
		)
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_RequestLeadUpdate]
	TO [crm]