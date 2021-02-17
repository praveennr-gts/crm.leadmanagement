SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_AcknowledgeRSVPEvent] @IdAppUserContext INT
	,@IdRSVPEvent INT
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@IdAppUser INT
		,@ParticipantLimit INT
		,@AgentsAcknowledgedcount INT

	SELECT @AccountHierarchy = AccountHierarchy
		,@IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @ParticipantLimit = ParticipantLimit
	FROM RSVPEvent
	WHERE IdRSVPEvent = @IdRSVPEvent

	SELECT @AgentsAcknowledgedcount = COUNT(*)
	FROM CalendarEvent
	WHERE IdRSVPEvent = @IdRSVPEvent
		AND IdEventStatus >= 0

	IF @AgentsAcknowledgedcount < @ParticipantLimit
	BEGIN
		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM dbo.CalendarEvent
				WHERE IdAppUser = @IdAppUser
					AND IdEventStatus >= 0
					AND IdRSVPEvent = @IdRSVPEvent
				)
			INSERT INTO dbo.CalendarEvent (
				IdAppUser
				,Title
				,Description
				,IsPrivate
				,IsAllDay
				,StartDate
				,EndDate
				,DateCreated
				,IdRSVPEvent
				,DateModified
				,AccountHierarchy
				)
			SELECT @IdAppUser
				,-- IdAgent - varchar(200)
				Name
				,-- Title - varchar(500)
				Description
				,-- Description - varchar(max)
				'Y'
				,-- IsPrivate - char(1)
				IsAllDay
				,-- IsAllDay - char(1)
				StartDate
				,-- StartDate - datetime
				EndDate
				,-- EndDate - datetime
				GETDATE()
				,-- DateCreated - datetime
				@IdRSVPEvent
				,GETDATE()
				,-- DateModified - datetime
				@AccountHierarchy
			FROM dbo.RSVPEvent
			WHERE IdRSVPEvent = @IdRSVPEvent
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_AcknowledgeRSVPEvent
	TO [crm]