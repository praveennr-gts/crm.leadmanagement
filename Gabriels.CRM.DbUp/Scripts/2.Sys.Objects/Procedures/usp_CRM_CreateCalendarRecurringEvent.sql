SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateCalendarRecurringEvent] @IdAgent VARCHAR(200)
	,@IdEventType INT = 10
	,@Title VARCHAR(500)
	,@Description VARCHAR(MAX)
	,@IsPrivate CHAR(1) = 'N'
	,@IsAllDay CHAR(1) = 'N'
	,@IsRepeating CHAR(1) = 'N'
	,@RepeatType VARCHAR(100)
	,@RepeatDays VARCHAR(MAX)
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@StartTime DATETIME
	,@EndTime DATETIME
	,@IdLead INT = NULL
	,@IdAppUserContext INT = NULL
	,@IdListing VARCHAR(50) = NULL
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = IdAccount
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	---------------------------------------------------------------------------------------
	-- To add entries into CalendarRecurringEvent Table
	---------------------------------------------------------------------------------------
	INSERT INTO dbo.CalendarRecurringEvent (
		IdAccountGroup
		,IdAccount
		,IdAgent
		,IdEventType
		,Title
		,Description
		,IsPrivate
		,IsAllDay
		,IsRepeating
		,RepeatType
		,RepeatDays
		,StartDate
		,EndDate
		,StartTime
		,EndTime
		,IdLead
		,DateCreated
		,RecurringEventStatus
		,Active
		)
	VALUES (
		@IdAccountGroup
		,@IdAccount
		,ISNULL(@IdAgent, '')
		,@IdEventType
		,@Title
		,@Description
		,@IsPrivate
		,@IsAllDay
		,@IsRepeating
		,@RepeatType
		,@RepeatDays
		,@StartDate
		,@EndDate
		,@StartTime
		,@EndTime
		,@IdLead
		,GETDATE()
		,'CREATED'
		,'Y'
		)

	DECLARE @TempStartDate DATETIME
		,@TempEndDate DATETIME
		,@TempIdRecurringEvent INT
		,@TempIdAgent VARCHAR(200)

	---------------------------------------------------------------------------------------
	-- RETURN new IdRecurringEvent
	---------------------------------------------------------------------------------------
	SELECT SCOPE_IDENTITY() AS IdRecurringEvent

	SET @TempIdRecurringEvent = (
			SELECT MAX(IdRecurringEvent)
			FROM CalendarRecurringEvent WITH (NOLOCK)
			)
	SET @TempIdAgent = ISNULL(@IdAgent, '')

	---------------------------------------------------------------------------------------
	-- For Daily recurrence
	---------------------------------------------------------------------------------------
	IF @RepeatType = 'Daily'
	BEGIN
		--DECLARE @DailyStartDate DATETIME,
		--@DailyEndDate DATETIME,
		--DECLARE @DailyIdAgent VARCHAR(200)
		--@DailyIdRecurringEvent INT
		SET @TempStartDate = (
				SELECT CONVERT(CHAR(10), @StartDate, 126)
				) + @StartTime
		SET @TempEndDate = (
				SELECT CONVERT(CHAR(10), @StartDate, 126)
				) + @EndTime

		--SET @DailyIdAgent=ISNULL(@IdAgent, '')
		--SET @DailyIdRecurringEvent=(SELECT MAX(IdRecurringEvent) FROM CalendarRecurringEvent WITH (NOLOCK))
		WHILE (datediff(dd, @TempStartDate, @EndDate) >= 0)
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
				,@RecurringEventStatus = 'CREATED'
				,@IdAppUserContext = @IdAppUserContext
				,@IdListing = @IdListing

			SET @TempStartDate = DATEADD(day, 1, @TempStartDate)
			SET @TempEndDate = DATEADD(day, 1, @TempEndDate)
		END
	END

	---------------------------------------------------------------------------------------
	-- For Weekly recurrence
	---------------------------------------------------------------------------------------
	IF @RepeatType = 'Weekly'
	BEGIN
		--DECLARE @WeeklyStartDate DATETIME,
		--@WeeklyEndDate DATETIME,
		--DECLARE @WeeklyIdAgent VARCHAR(200)
		--@WeeklyIdRecurringEvent INT
		SET @TempStartDate = (
				SELECT CONVERT(CHAR(10), @StartDate, 126)
				) + @StartTime
		SET @TempEndDate = (
				SELECT CONVERT(CHAR(10), @StartDate, 126)
				) + @EndTime

		--SET @TempIdAgent=ISNULL(@IdAgent, '')
		--SET @WeeklyIdRecurringEvent=(SELECT MAX(IdRecurringEvent) FROM CalendarRecurringEvent WITH(NOLOCK))
		WHILE (datediff(dd, CONVERT(CHAR(10), @TempStartDate, 126), CONVERT(CHAR(10), @EndDate, 126)) >= 0)
		BEGIN
			IF @RepeatDays LIKE '%' + DATENAME(dw, CONVERT(CHAR(10), @TempStartDate, 126)) + '%'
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
					,@RecurringEventStatus = 'CREATED'
					,@IdAppUserContext = @IdAppUserContext
					,@IdListing = @IdListing
			END

			SET @TempStartDate = DATEADD(day, 1, @TempStartDate)
			SET @TempEndDate = DATEADD(day, 1, @TempEndDate)
		END
	END

	---------------------------------------------------------------------------------------
	-- For Monthly Recurrence
	---------------------------------------------------------------------------------------
	IF @RepeatType = 'Monthly'
	BEGIN
		--DECLARE @MonthlyStartDate DATETIME,
		--@MonthlyEndDate DATETIME,
		--DECLARE@MonthlyIdAgent VARCHAR(200),
		--@MonthlyIdRecurringEvent INT
		SET @TempStartDate = (
				SELECT CONVERT(CHAR(10), @StartDate, 126)
				) + @StartTime
		SET @TempEndDate = (
				SELECT CONVERT(CHAR(10), @StartDate, 126)
				) + @EndTime

		--SET @MonthlyIdAgent=ISNULL(@IdAgent, '')
		--SET @MonthlyIdRecurringEvent=(SELECT MAX(IdRecurringEvent) FROM CalendarRecurringEvent WITH(NOLOCK))
		WHILE (datediff(dd, @TempStartDate, @EndDate) >= 0)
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
				,@RecurringEventStatus = 'CREATED'
				,@IdAppUserContext = @IdAppUserContext
				,@IdListing = @IdListing

			SET @TempStartDate = DATEADD(month, 1, @TempStartDate)
			SET @TempEndDate = DATEADD(month, 1, @TempEndDate)
		END
	END

	---------------------------------------------------------------------------------------
	-- For Yearly Recurrence
	---------------------------------------------------------------------------------------
	IF @RepeatType = 'Yearly'
	BEGIN
		--DECLARE @YearlyStartDate DATETIME,
		--@YearlyEndDate DATETIME,
		--@YearlyIdAgent VARCHAR(200),
		---@YearlyIdRecurringEvent INT
		SET @TempStartDate = (
				SELECT CONVERT(CHAR(10), @StartDate, 126)
				) + @StartTime
		SET @TempEndDate = (
				SELECT CONVERT(CHAR(10), @StartDate, 126)
				) + @EndTime

		--SET @YearlyIdAgent=ISNULL(@IdAgent, '')
		--SET @YearlyIdRecurringEvent=(SELECT MAX(IdRecurringEvent) FROM CalendarRecurringEvent WITH(NOLOCK))
		WHILE (datediff(dd, @TempStartDate, @EndDate) >= 0)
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
				,@RecurringEventStatus = 'CREATED'
				,@IdAppUserContext = @IdAppUserContext
				,@IdListing = @IdListing

			SET @TempStartDate = DATEADD(year, 1, @TempStartDate)
			SET @TempEndDate = DATEADD(year, 1, @TempEndDate)
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateCalendarRecurringEvent
	TO [crm]