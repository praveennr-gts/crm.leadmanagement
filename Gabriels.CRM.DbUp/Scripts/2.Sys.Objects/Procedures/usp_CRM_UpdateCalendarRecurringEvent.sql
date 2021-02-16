SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateCalendarRecurringEvent] @IdRecurringEvent INT
	,@IdEventType INT = 10
	,@Title VARCHAR(500) = NULL
	,@Description VARCHAR(MAX) = NULL
	,@IsPrivate CHAR(1) = 'N'
	,@IsAllDay CHAR(1) = 'N'
	,@IsRepeating CHAR(1) = 'N'
	,@RepeatType VARCHAR(100) = NULL
	,@RepeatDays VARCHAR(MAX) = NULL
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@StartTime DATETIME = NULL
	,@EndTime DATETIME = NULL
	,@IdLead INT = NULL
	--,@IdContact INT = NULL
	,@ForceUpdate CHAR(1) = 'N'
	,@IdAppUserContext INT = NULL
	,@IdAgent VARCHAR(200)
AS
BEGIN
	---------------------------------------------------------------------------------------
	-- Temporary Variables
	---------------------------------------------------------------------------------------
	DECLARE @UpdateAnyPublicEvent CHAR(1) = 'N'
		,@RecordType INT
		,@IdAccountGroup INT
		,@IdAccount INT

	BEGIN TRANSACTION

	BEGIN TRY
		---------------------------------------------------------------------------------------
		-- Get Credentials
		---------------------------------------------------------------------------------------
		SELECT @IdAgent = CASE RecordType
				WHEN 2
					THEN @IdAgent
				ELSE ''
				END
			,@IdAccountGroup = IdAccountGroup
			,@IdAccount = IdAccount
			,@RecordType = RecordType
		FROM dbo.AppUser_Contexts
		WHERE IdAppUserContext = @IdAppUserContext

		-------------------------------------------------------------------------------------------------------------------
		-- Check Enable Updates On Any Public Event
		-------------------------------------------------------------------------------------------------------------------
		--Enable for Alta Realty Broker-Level Users
		IF @RecordType > 2
			AND EXISTS (
				SELECT *
				FROM dbo.Cache_ParentAccounts
				WHERE IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
					AND IdWebsite = 503
				)
		BEGIN
			SET @UpdateAnyPublicEvent = 'Y'
		END

		---------------------------------------------------------------------------------------
		-- Update Calendar Event
		---------------------------------------------------------------------------------------
		IF EXISTS (
				SELECT *
				FROM CalendarRecurringEvent
				WHERE IdRecurringEvent = @IdRecurringEvent
					AND IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
					AND (
						ISNULL(IdAgent, '') = @IdAgent
						OR (
							@UpdateAnyPublicEvent = 'Y'
							AND IsPrivate = 'N'
							)
						)
				)
			OR @ForceUpdate = 'Y'
		BEGIN
			UPDATE dbo.CalendarRecurringEvent
			SET IdEventType = ISNULL(@IdEventType, IdEventType)
				,Title = ISNULL(@Title, Title)
				,[Description] = ISNULL(@Description, [Description])
				,IsPrivate = ISNULL(@IsPrivate, IsPrivate)
				,IsAllDay = ISNULL(@IsAllDay, IsAllDay)
				,IsRepeating = ISNULL(@IsRepeating, IsRepeating)
				,RepeatType = ISNULL(@RepeatType, RepeatType)
				,RepeatDays = ISNULL(@RepeatDays, RepeatDays)
				,StartDate = ISNULL(@StartDate, StartDate)
				,EndDate = ISNULL(@EndDate, EndDate)
				,StartTime = ISNULL(@StartTime, StartTime)
				,EndTime = ISNULL(@EndTime, EndTime)
				,IdLead = ISNULL(@IdLead, IdLead)
				,
				--Idcontact			= ISNULL(@Idcontact,Idcontact),
				RecurringEventStatus = 'EDITED'
			WHERE IdRecurringEvent = @IdRecurringEvent

			EXEC usp_CRM_DeleteCalendarRecurringEvent @IdRecurringEvent = @IdRecurringEvent
				,@ForceUpdate = @ForceUpdate
				,@RecurringEventStatus = 'EDITED'
				,@IdAppUserContext = @IdAppUserContext

			DECLARE @TempStartDate DATETIME
				,@TempEndDate DATETIME
				,@TempIdAgent VARCHAR(200)
				,@TempIdRecurringEvent INT

			---------------------------------------------------------------------------------------
			-- For Daily Update
			---------------------------------------------------------------------------------------
			IF @RepeatType = 'Daily'
			BEGIN
				--DECLARE @DailyStartDate DATETIME,
				--@DailyEndDate DATETIME,
				--@DailyIdAgent VARCHAR(200),
				--@DailyIdRecurringEvent INT
				SET @TempStartDate = (
						SELECT CONVERT(CHAR(10), @StartDate, 126)
						) + @StartTime
				SET @TempEndDate = (
						SELECT CONVERT(CHAR(10), @StartDate, 126)
						) + @EndTime
				SET @TempIdAgent = ISNULL(@IdAgent, '')
				SET @TempIdRecurringEvent = @IdRecurringEvent

				WHILE (datediff(dd, @TempStartDate, @EndDate) >= 0)
				BEGIN
					IF cast(@TempStartDate AS DATE) >= CAST(getdate() AS DATE)
					BEGIN
						EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
							,@IdAccount = @IdAccount
							,@IdAgent = @TempIdAgent
							,@IdEventType = @IdEventType
							,@Title = @Title
							,@Description = @Description
							,@IsAllDay = @IsAllDay
							,@StartDate = @TempStartDate
							,@EndDate = @TempEndDate
							,@IsPrivate = @IsPrivate
							,@IdLead = @IdLead
							,@IdRecurringEvent = @TempIdRecurringEvent
							,@RecurringEventStatus = 'EDITED'
							,@IdAppUserContext = @IdAppUserContext
							--,@IdContact=@IdContact
					END

					SET @TempStartDate = DATEADD(day, 1, @TempStartDate)
					SET @TempEndDate = DATEADD(day, 1, @TempEndDate)
				END
			END

			---------------------------------------------------------------------------------------
			-- For Weekly Update
			---------------------------------------------------------------------------------------
			IF @RepeatType = 'Weekly'
			BEGIN
				--DECLARE @WeeklyStartDate DATETIME,
				--@WeeklyEndDate DATETIME,
				--@WeeklyIdAgent VARCHAR(200),
				--@WeeklyIdRecurringEvent INT
				SET @TempStartDate = (
						SELECT CONVERT(CHAR(10), @StartDate, 126)
						) + @StartTime
				SET @TempEndDate = (
						SELECT CONVERT(CHAR(10), @StartDate, 126)
						) + @EndTime
				SET @TempIdAgent = ISNULL(@IdAgent, '')
				SET @TempIdRecurringEvent = @IdRecurringEvent

				WHILE (datediff(dd, @TempStartDate, @EndDate) >= 0)
				BEGIN
					IF @RepeatDays LIKE '%' + DATENAME(dw, CONVERT(CHAR(10), @TempStartDate, 126)) + '%'
					BEGIN
						IF CAST(@TempStartDate AS DATE) >= CAST(getdate() AS DATE)
						BEGIN
							EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
								,@IdAccount = @IdAccount
								,@IdAgent = @TempIdAgent
								,@IdEventType = @IdEventType
								,@Title = @Title
								,@Description = @Description
								,@IsAllDay = @IsAllDay
								,@StartDate = @TempStartDate
								,@EndDate = @TempEndDate
								,@IsPrivate = @IsPrivate
								,@IdLead = @IdLead
								,@IdRecurringEvent = @TempIdRecurringEvent
								,@RecurringEventStatus = 'EDITED'
								,@IdAppUserContext = @IdAppUserContext
								--@IdContact=@IdContact
						END
					END

					SET @TempStartDate = DATEADD(day, 1, @TempStartDate)
					SET @TempEndDate = DATEADD(day, 1, @TempEndDate)
				END
			END

			---------------------------------------------------------------------------------------
			-- For Monthly update
			---------------------------------------------------------------------------------------
			IF @RepeatType = 'Monthly'
			BEGIN
				--DECLARE @MonthlyStartDate DATETIME,
				--@MonthlyEndDate DATETIME,
				--@MonthlyIdAgent VARCHAR(200),
				--@MonthlyIdRecurringEvent INT
				SET @TempStartDate = (
						SELECT CONVERT(CHAR(10), @StartDate, 126)
						) + @StartTime
				SET @TempEndDate = (
						SELECT CONVERT(CHAR(10), @StartDate, 126)
						) + @EndTime
				SET @TempIdAgent = ISNULL(@IdAgent, '')
				SET @TempIdRecurringEvent = @IdRecurringEvent

				WHILE (datediff(dd, @TempStartDate, @EndDate) >= 0)
				BEGIN
					IF CAST(@TempStartDate AS DATE) >= CAST(getdate() AS DATE)
					BEGIN
						EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
							,@IdAccount = @IdAccount
							,@IdAgent = @TempIdAgent
							,@IdEventType = @IdEventType
							,@Title = @Title
							,@Description = @Description
							,@IsAllDay = @IsAllDay
							,@StartDate = @TempStartDate
							,@EndDate = @TempEndDate
							,@IsPrivate = @IsPrivate
							,@IdLead = @IdLead
							,@IdRecurringEvent = @TempIdRecurringEvent
							,@RecurringEventStatus = 'EDITED'
							,@IdAppUserContext = @IdAppUserContext
							--@IdContact=@IdContact
					END

					SET @TempStartDate = DATEADD(month, 1, @TempStartDate)
					SET @TempEndDate = DATEADD(month, 1, @TempEndDate)
				END
			END

			---------------------------------------------------------------------------------------
			-- For Yearly Update
			---------------------------------------------------------------------------------------
			IF @RepeatType = 'Yearly'
			BEGIN
				--DECLARE @YearlyStartDate DATETIME,
				--@YearlyEndDate DATETIME,
				--@YearlyIdAgent VARCHAR(200),
				--@YearlyIdRecurringEvent INT
				SET @TempStartDate = (
						SELECT CONVERT(CHAR(10), @StartDate, 126)
						) + @StartTime
				SET @TempEndDate = (
						SELECT CONVERT(CHAR(10), @StartDate, 126)
						) + @EndTime
				SET @TempIdAgent = ISNULL(@IdAgent, '')
				SET @TempIdRecurringEvent = @IdRecurringEvent

				WHILE (datediff(dd, @TempStartDate, @EndDate) >= 0)
				BEGIN
					IF CAST(@TempStartDate AS DATE) >= CAST(getdate() AS DATE)
					BEGIN
						EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
							,@IdAccount = @IdAccount
							,@IdAgent = @TempIdAgent
							,@IdEventType = @IdEventType
							,@Title = @Title
							,@Description = @Description
							,@IsAllDay = @IsAllDay
							,@StartDate = @TempStartDate
							,@EndDate = @TempEndDate
							,@IsPrivate = @IsPrivate
							,@IdLead = @IdLead
							,@IdRecurringEvent = @TempIdRecurringEvent
							,@RecurringEventStatus = 'EDITED'
							,@IdAppUserContext = @IdAppUserContext
							--@IdContact=@IdContact
					END

					SET @TempStartDate = DATEADD(year, 1, @TempStartDate)
					SET @TempEndDate = DATEADD(year, 1, @TempEndDate)
				END
			END
		END

		COMMIT TRANSACTION
	END TRY

	BEGIN CATCH
		ROLLBACK TRANSACTION

		SELECT ERROR_MESSAGE() AS ErrorMessage;
	END CATCH;
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateCalendarRecurringEvent
	TO [crm]