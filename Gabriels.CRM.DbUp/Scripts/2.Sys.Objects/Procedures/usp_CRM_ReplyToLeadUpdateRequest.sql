SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_ReplyToLeadUpdateRequest] @IdLead INT
	,@Comments VARCHAR(MAX)
	,@IdAppUser INT
	,@IdLeadActivity INT
AS
BEGIN
	DECLARE @LeadActivityType INT
		,@IdAgent VARCHAR(50)
		,@LeadActivityID INT;

	SELECT @LeadActivityType = ActivityType
	FROM ActivityType
	WHERE Description = 'Request Update Reply'

	SELECT @IdAgent = IdAgent
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUser = @IdAppUser
		AND Recordtype = 2

	-- IdNotificationType = 44 -send to lead update requester
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM [Configuration_UnsubscribedNotifications]
			WHERE IdAppuser = @IdAppUser
				AND IdNotificationType = 44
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
			44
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

		DECLARE @IdNotificationEmail INT = SCOPE_IDENTITY()
	END

	EXEC @LeadActivityID = usp_CRM_AppendLeadActivity @IdLead = @IdLead
		,@ActivityType = @LeadActivityType
		,@IdAgent = ''
		,@Comments = @Comments
		,@IdAppUser = @IdAppUser

	UPDATE RequestLeadUpdateActivityLog
	SET IdNotificationEmail_Reply = @IdNotificationEmail
		,IdLeadActivity_ReplyToRequestUpdate = @LeadActivityID
	WHERE IdLeadActivity = @IdLeadActivity
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_ReplyToLeadUpdateRequest]
	TO [crm]