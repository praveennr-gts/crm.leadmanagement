SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteCalendarEvent') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteCalendarEvent
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteCalendarEvent] @IdCalendarEvent INT
	,@IdAppUserContext VARCHAR(500)
	,@ForceUpdate CHAR(1) = 'N'
	,@DateModified DATETIME = NULL
AS
BEGIN
	---------------------------------------------------------------------------------------
	-- Temp Variables
	---------------------------------------------------------------------------------------
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@UpdateAnyPublicEvent CHAR(1) = 'N'
		,@RecordType INT
		,@IdAppUser INT

	---------------------------------------------------------------------------------------
	-- Get Credentials
	---------------------------------------------------------------------------------------
	SELECT @IdAppUser = IdAppUser
		,@IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
		,@IdAgent = CASE RecordType
			WHEN 2
				THEN IdAgent
			ELSE ''
			END
		,@RecordType = RecordType
	FROM dbo.[vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext

	---------------------------------------------------------------------------------------
	-- Delete Calendar Event
	---------------------------------------------------------------------------------------
	UPDATE dbo.CalendarEvent
	SET IdEventStatus = - 10
		,Datemodified = ISNULL(@DateModified, GETDATE())
	WHERE IdCalendarEvent = @IdCalendarEvent
		AND (
			(
				IdAppUser = @IdAppUser
				OR (
					@UpdateAnyPublicEvent = 'Y'
					AND IsPrivate = 'N'
					)
				)
			OR @ForceUpdate = 'Y'
			)
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_DeleteCalendarEvent]
	TO [crm]