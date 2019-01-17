SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_UpdateCalendarEvent') IS NOT NULL
	DROP PROCEDURE usp_CRM_UpdateCalendarEvent
GO

CREATE PROCEDURE [dbo].[usp_CRM_UpdateCalendarEvent] @IdCalendarEvent INT
	,@IdEventType INT = NULL
	,@Title VARCHAR(500) = NULL
	,@Description VARCHAR(MAX) = NULL
	,@IsPrivate CHAR(1) = NULL
	,@IsAllDay CHAR(1) = NULL
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdLead INT = NULL
	,@IdEventStatus INT = NULL
	,@AuthenticationToken VARCHAR(500)
	,@ForceUpdate CHAR(1) = 'N'
	,@ExternalSyncId VARCHAR(200) = NULL
	,@DateModified DATETIME = NULL
	,@SyncProviderType INT = 1
AS
BEGIN
	---------------------------------------------------------------------------------------
	-- Temp Variables
	---------------------------------------------------------------------------------------
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@IdAppUser INT
		,@UpdateAnyPublicEvent CHAR(1) = 'N'
		,@RecordType INT

	---------------------------------------------------------------------------------------
	-- Get Credentials
	---------------------------------------------------------------------------------------
	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE RecordType
			WHEN 2
				THEN IdRecord
			ELSE NULL
			END
		,@RecordType = RecordType
		,@IdAppUser = IdAppUser
	FROM dbo.AppUser WITH (NOLOCK)
	WHERE AuthenticationToken = @AuthenticationToken

	---------------------------------------------------------------------------------------
	-- Update Calendar Event
	---------------------------------------------------------------------------------------
	IF EXISTS (
			SELECT *
			FROM CalendarEvent WITH (NOLOCK)
			WHERE IdCalendarEvent = @IdCalendarEvent
				AND IdAppUser = @IdAppUser
			)
		OR @ForceUpdate = 'Y'
	BEGIN
		UPDATE dbo.CalendarEvent
		SET IdEventType = ISNULL(@IdEventType, IdEventType)
			,Title = ISNULL(@Title, Title)
			,[Description] = ISNULL(@Description, [Description])
			,IsPrivate = ISNULL(@IsPrivate, IsPrivate)
			,IsAllDay = ISNULL(@IsAllDay, IsAllDay)
			,StartDate = ISNULL(@StartDate, StartDate)
			,EndDate = ISNULL(@EndDate, EndDate)
			,IdLead = ISNULL(@IdLead, IdLead)
			,
			--IdContact			= ISNULL(@IdContact,IdContact),
			IdEventStatus = ISNULL(@IdEventStatus, IdEventStatus)
			,DateModified = ISNULL(@DateModified, GETDATE())
		WHERE IdCalendarEvent = @IdCalendarEvent

		UPDATE Calendar_ExternalSync
		SET ExternalSyncId = ISNULL(@ExternalSyncId, ExternalSyncId)
		WHERE IdCalendar = @IdCalendarEvent
			AND SyncProviderType = @SyncProviderType

		--Drip Workflow Calendar Event Completed
		IF (@IdEventStatus = 100)
			AND EXISTS (
				SELECT *
				FROM dbo.CalendarEvent WITH (NOLOCK)
				WHERE IdCalendarEvent = @IdCalendarEvent
					AND ISNULL(IdCampaign, 0) > 0
					AND ISNULL(IdDripMarketingWorkflowTask, 0) > 0
				)
		BEGIN
			UPDATE a
			SET Sequence = c.Sequence
			FROM dbo.Campaign_DripMarketing a
			INNER JOIN dbo.CalendarEvent b ON a.IdCampaign = b.IdCampaign
			INNER JOIN dbo.DripMarketingWorkflowTask c ON b.IdDripMarketingWorkflowTask = c.IdDripMarketingWorkflowTask
			WHERE b.IdCalendarEvent = @IdCalendarEvent
				AND c.Sequence > a.Sequence
		END
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateCalendarEvent
	TO [crm]