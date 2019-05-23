SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('CRM_Utility_ProcessGoogleCalendarEvents') IS NOT NULL
	DROP PROCEDURE CRM_Utility_ProcessGoogleCalendarEvents
GO

CREATE PROCEDURE [dbo].[CRM_Utility_ProcessGoogleCalendarEvents] @SyncCalendarEvents [SyncCalendarEventDataTVP] READONLY
	,@NextSyncToken VARCHAR(MAX)
	,@IdAppUser INT
AS
BEGIN
	DECLARE @Message VARCHAR(MAX)
		,@MinId INT
		,@MaxId INT
		,@TempAction VARCHAR(20)
		,@TempExternalSyncId VARCHAR(200)
		,@TempIdCalendarEvent INT
		,@TempDateModified DATETIME
		,@TempTitle VARCHAR(500)
		,@TempDescription VARCHAR(MAX)
		,@TempIsAllDay BIT
		,@TempISPrivate BIT
		,@TempStartDate DATETIME
		,@TempEndDate DATETIME

	SET NOCOUNT ON;

	BEGIN TRANSACTION ProcessGoogleCalendarEvents;

	BEGIN TRY
		CREATE TABLE #SyncCalendarEventData (
			IdNo INT IDENTITY(1, 1)
			,[Action] VARCHAR(20)
			,ExternalSyncId VARCHAR(200)
			,IdCalendarEvent INT
			,DateModified DATETIME
			,Title VARCHAR(500)
			,[Description] VARCHAR(MAX)
			,IsAllDay BIT
			,ISPrivate BIT
			,StartDate DATETIME
			,EndDate DATETIME
			,IdEventType INT
			)

		INSERT INTO #SyncCalendarEventData (
			[Action]
			,ExternalSyncId
			,IdCalendarEvent
			,DateModified
			,Title
			,[Description]
			,IsAllDay
			,ISPrivate
			,StartDate
			,EndDate
			,IdEventType
			)
		SELECT [Action]
			,ExternalSyncId
			,IdCalendarEvent
			,DateModified
			,Title
			,[Description]
			,IsAllDay
			,ISPrivate
			,StartDate
			,EndDate
			,IdEventType
		FROM @SyncCalendarEvents

		SELECT @MinId = Min(IdNo)
			,@MaxId = Max(IdNo)
		FROM #SyncCalendarEventData

		WHILE @MinId <= @MaxId
		BEGIN
			SELECT @TempAction = [Action]
				,@TempExternalSyncId = ExternalSyncId
				,@TempIdCalendarEvent = IdCalendarEvent
				,@TempDateModified = DateModified
				,@TempTitle = Title
				,@TempDescription = [Description]
				,@TempIsAllDay = IsAllDay
				,@TempISPrivate = ISPrivate
				,@TempStartDate = StartDate
				,@TempEndDate = EndDate
			FROM #SyncCalendarEventData
			WHERE IdNo = @MinId

			IF @TempAction = 'Delete'
				UPDATE a
				SET a.IdEventStatus = - 10
					,a.DateModified = ISNULL(c.DateModified, Getdate())
				FROM dbo.CalendarEvent a
				INNER JOIN Calendar_ExternalSync b ON a.IdCalendarEvent = b.IdCalendar
				INNER JOIN #SyncCalendarEventData c ON b.ExternalSyncId = c.ExternalSyncId
					OR b.IdCalendar = c.IdCalendarEvent
				WHERE c.IdNo = @MinId
					AND a.IdEventStatus <> - 10
					AND b.SyncProviderType = 2
			ELSE IF @TempAction = 'AddUpdate'
			BEGIN
				IF EXISTS (
						SELECT 1
						FROM dbo.CalendarEvent a
						INNER JOIN Calendar_ExternalSync b ON a.IdCalendarEvent = b.IdCalendar
						INNER JOIN #SyncCalendarEventData c ON b.IdCalendar = c.IdCalendarEvent
							OR b.ExternalSyncId = c.ExternalSyncId
						WHERE c.IdNo = @MinId
							AND b.SyncProviderType = 2
						)
				BEGIN
					UPDATE a
					SET a.Title = @TempTitle
						,a.Description = @TempDescription
						,a.IsAllDay = CASE 
							WHEN @TempIsAllDay = 1
								THEN 'Y'
							ELSE 'N'
							END
						,a.ISPrivate = CASE 
							WHEN @TempISPrivate = 1
								THEN 'Y'
							ELSE 'N'
							END
						,a.StartDate = @TempStartDate
						,a.EndDate = @TempEndDate
						,a.DateModified = ISNULL(c.DateModified, Getdate())
					FROM dbo.CalendarEvent a
					INNER JOIN Calendar_ExternalSync b ON a.IdCalendarEvent = b.IdCalendar
					INNER JOIN #SyncCalendarEventData c ON b.IdCalendar = c.IdCalendarEvent
						OR b.ExternalSyncId = c.ExternalSyncId
					WHERE c.IdNo = @MinId
						AND b.SyncProviderType = 2
						AND c.DateModified > a.DateModified

					UPDATE b
					SET b.ExternalSyncId = ISNULL(@TempExternalSyncId, b.ExternalSyncId)
					FROM dbo.CalendarEvent a
					INNER JOIN Calendar_ExternalSync b ON a.IdCalendarEvent = b.IdCalendar
					INNER JOIN #SyncCalendarEventData c ON b.IdCalendar = c.IdCalendarEvent
						OR b.ExternalSyncId = c.ExternalSyncId
					WHERE c.IdNo = @MinId
						AND b.SyncProviderType = 2
				END
				ELSE
				BEGIN
					INSERT INTO CalendarEvent (
						IdEventStatus
						,IdEventType
						,Title
						,Description
						,IsPrivate
						,IsAllDay
						,StartDate
						,EndDate
						,DateCreated
						,DateModified
						,IdAppUser
						)
					SELECT 10
						,10
						,@TempTitle
						,@TempDescription
						,CASE 
							WHEN @TempIsPrivate = 1
								THEN 'Y'
							ELSE 'N'
							END
						,CASE 
							WHEN @TempIsAllDay = 1
								THEN 'Y'
							ELSE 'N'
							END
						,@TempStartDate
						,@TempEndDate
						,Getdate()
						,getdate()
						,@IdAppUser

					SET @TempIdCalendarEvent = SCOPE_IDENTITY()

					INSERT INTO Calendar_ExternalSync (
						IdCalendar
						,ExternalSyncId
						,SyncProviderType
						)
					SELECT @TempIdCalendarEvent
						,@TempExternalSyncId
						,2
				END
			END

			SET @MinId = @MinId + 1

			UPDATE AppUser_GoogleSync
			SET GoogleSyncCalendarLastModifiedToken = @NextSyncToken
			WHERE IdAppUser = @IdAppUser
		END

		COMMIT TRANSACTION ProcessGoogleCalendarEvents
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION ProcessGoogleCalendarEvents

		SELECT @Message = Error_message();

		RAISERROR (
				@Message
				,16
				,1
				);

		SELECT - 1 AS Result;
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].CRM_Utility_ProcessGoogleCalendarEvents
	TO [crm]