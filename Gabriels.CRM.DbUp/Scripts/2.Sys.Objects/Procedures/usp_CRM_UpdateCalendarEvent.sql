SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateCalendarEvent] @IdCalendarEvent INT
	,@IdEventType INT = NULL
	,@Title VARCHAR(500) = NULL
	,@Description VARCHAR(MAX) = NULL
	,@IsPrivate CHAR(1) = NULL
	,@IsAllDay CHAR(1) = NULL
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdLead INT = NULL
	,@IdEventStatus INT = NULL
	,@IdAppUserContext INT
	,@ForceUpdate BIT = 0
	,@ExternalSyncId VARCHAR(200) = NULL
	,@DateModified DATETIME = NULL
	,@SyncProviderType INT = 1
	,@IdAgents NVarCharTVP READONLY
AS
BEGIN
	---------------------------------------------------------------------------------------
	-- Temp Variables
	---------------------------------------------------------------------------------------
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@IdAppUser INT
		,@RecordType INT
		,@ListingCalendarEventsSharing BIT = 0
		,@IdContact INT = NULL
		,@IdWebsite INT

	---------------------------------------------------------------------------------------
	-- Get Credentials
	---------------------------------------------------------------------------------------
	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE RecordType
			WHEN 2
				THEN IdAgent
			ELSE NULL
			END
		,@RecordType = RecordType
		,@IdAppUser = IdAppUser
	FROM [vw_AppUser_AppUserContexts] WITH (NOLOCK)
	WHERE IdAppUserContext = @IdAppUserContext
	
	SELECT @IdWebsite = ClientIdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_Feature a
			LEFT JOIN Configuration_WebsitePrimaryAccount b ON b.IdWebsite = @IdWebsite
			WHERE dbo.udf_CRM_GetConfigurationInfoKeyValue(a.Configuration, 'enableListingCalendarEventsSharing') = 'true'
				AND a.IdAccountGroup = @IdAccountGroup
				AND (
					a.IdAccount = @IdAccount
					OR (
						a.IdAccount = 0
						AND b.IdWebsite IS NULL
						)
			)
			)
		AND EXISTS (
			SELECT TOP 1 1
			FROM @IdAgents
			)
	BEGIN
		SET @ListingCalendarEventsSharing = 1
	END

	DECLARE @IdAppUserTable TABLE (IdAppUser INT PRIMARY KEY)

	INSERT INTO @IdAppUserTable
	SELECT IdAppuser
	FROM AppUser_Contexts
	WHERE IdAgent IN (
			SELECT ISNULL(CASE 
						WHEN (VALUE LIKE '%-a-%')
							THEN LTRIM(RTRIM(REPLACE(SUBSTRING(VALUE, CHARINDEX('-a-', VALUE), LEN(VALUE)), '-a-', '')))
						ELSE VALUE
						END, '')
			FROM @IdAgents
			)

	---------------------------------------------------------------------------------------
	-- Update Calendar Event
	---------------------------------------------------------------------------------------
	IF EXISTS (
			SELECT *
			FROM CalendarEvent WITH (NOLOCK)
			WHERE IdCalendarEvent = @IdCalendarEvent
				AND IdAppUser = @IdAppUser
				OR (
					@ListingCalendarEventsSharing = 1
					AND @IdAppUser IN (
						SELECT IdAppUser
						FROM @IdAppUserTable
						)
					)
			)
		OR @ForceUpdate = 1
	BEGIN
		IF (ISNULL(@IdLead, 0) <> 0)
			SELECT @IdContact = IdContact
			FROM dbo.[Lead]
			WHERE IdLead = @IdLead

		UPDATE dbo.CalendarEvent
		SET IdEventType = ISNULL(@IdEventType, IdEventType)
			,Title = ISNULL(@Title, Title)
			,[Description] = ISNULL(@Description, [Description])
			,IsPrivate = ISNULL(@IsPrivate, IsPrivate)
			,IsAllDay = ISNULL(@IsAllDay, IsAllDay)
			,StartDate = ISNULL(@StartDate, StartDate)
			,EndDate = ISNULL(@EndDate, EndDate)
			,IdLead = ISNULL(@IdLead, IdLead)
			,IdContact = ISNULL(@IdContact, IdContact)
			,IdEventStatus = ISNULL(@IdEventStatus, IdEventStatus)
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
	