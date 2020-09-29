SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GTS_AutoScheduleClientMonthyCall') IS NOT NULL
	DROP PROCEDURE usp_GTS_AutoScheduleClientMonthyCall
GO

CREATE PROCEDURE [dbo].[usp_GTS_AutoScheduleClientMonthyCall]
AS
BEGIN
	DECLARE @IdAccountGroup INT = 434
		,@IdAccount INT = 435
		,@IdAgent VARCHAR(200)
		,@IdAppUser INT
		,@IdEventType INT = 10
		,@Title VARCHAR(500) = 'Client Monthly Call-'
		,@Description VARCHAR(MAX) = 'Auto Scheduled GTS'
		,@IsAllDay CHAR(1) = 0
		,@StartDate DATETIME
		,@EndDate DATETIME
		,@IsPrivate CHAR(1) = 1
		,@IdLead INT = NULL
		,@Return BIT = 0
		,@IdContact INT = NULL
		,@MinId INT
		,@MaxId INT
		,@ClientName VARCHAR(500)
		,@CalendarDay VARCHAR(4)
		,@IdAppUserContext INT

	SELECT @MinId = Min(IdNo)
		,@MaxId = Max(IdNo)
	FROM GTS_ClientFollowUpSchedule WITH (NOLOCK)

	WHILE @MinId <= @MaxId
	BEGIN
		SELECT @IdLead = IdLead
			,@CalendarDay = ScheduledDayOfMonth
		FROM GTS_ClientFollowUpSchedule WITH (NOLOCK)
		WHERE IdNo = @MinId

		SELECT @IdContact = IdContact
		FROM Lead WITH (NOLOCK)
		WHERE IdLead = @IdLead

		SELECT @IdAgent = IdAgent
			,@ClientName = ISNULL(FirstName, '') + ' ' + ISNULL(LastName, '')
		FROM Contact WITH (NOLOCK)
		WHERE IdContact = @IdContact

		SELECT @IdAppUser = IdAppUser
			,@IdAppUserContext = IdAppUserContext
		FROM AppUser_Contexts WITH (NOLOCK)
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAgent = @IdAgent

		SET @Title = @Title + @ClientName
		SET @StartDate = Convert(VARCHAR, year(getdate())) + '-' + convert(VARCHAR, month(getdate())) + '-' + @CalendarDay + ' 09:00:00.000'
		SET @EndDate = Convert(VARCHAR, year(getdate())) + '-' + convert(VARCHAR, month(getdate())) + '-' + @CalendarDay + ' 09:30:00.000'

		IF @IdAppUser > 0
		BEGIN
			EXEC [usp_CRM_CreateCalendarEvent] @IdAccountGroup = @IdAccountGroup
				,@IdAccount = @IdAccount
				,@IdAgent = @IdAgent
				,@IdAppUserContext = @IdAppUserContext
				,@IdEventType = @IdEventType
				,@Title = @Title
				,@Description = @Description
				,@IsAllDay = @IsAllDay
				,@StartDate = @StartDate
				,@EndDate = @EndDate
				,@IsPrivate = @IsPrivate
				,@IdLead = @IdLead
				,@Return = @Return
		END

		SET @IdLead = NULL
		SET @IdContact = NULL
		SET @IdAgent = NULL
		SET @ClientName = NULL
		SET @IdAppUser = NULL
		SET @StartDate = NULL
		SET @EndDate = NULL
		SET @MinId = @MinId + 1
		SET @Title = 'Client Monthly Call-'
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_GTS_AutoScheduleClientMonthyCall]
	TO [crm]