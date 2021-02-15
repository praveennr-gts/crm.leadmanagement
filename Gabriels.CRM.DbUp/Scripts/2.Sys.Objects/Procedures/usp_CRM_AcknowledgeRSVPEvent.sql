SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AcknowledgeRSVPEvent] @IdAppUserContext INT
	,@IdRSVPEvent INT
AS
BEGIN
	DECLARE @AccountHierarchy NVARCHAR(200)
		,@IdAppUser INT

	SELECT @AccountHierarchy = AccountHierarchy
		,@IdAppUser = IdAppUser
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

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
GO

GRANT EXEC
	ON [dbo].usp_CRM_AcknowledgeRSVPEvent
	TO [crm]