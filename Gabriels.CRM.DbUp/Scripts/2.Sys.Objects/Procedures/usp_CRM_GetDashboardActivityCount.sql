SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_GetDashboardActivityCount] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(500)
		,@IdAppUser INT
		,@TotalRecentInquries INT = 0
		,@TotalTodayEvents INT = 0
		,@TotalToDoTasks INT = 0
		,@TotalAmountOfBuyersBudgets DECIMAL(14, 2) = 0.00
		,@TotalHotContacts INT = 0
		,@SelectedDate DATETIME = DATEADD(dd, 0, DATEDIFF(dd, 0, GETDATE()))

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
		,@IdAppUser = IdAppUser
		,@IdAccount = IdAccount
	FROM [vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext

	SELECT @TotalRecentInquries = COUNT(*)
	FROM dbo.LeadRecordAssociation a WITH (NOLOCK)
	INNER JOIN dbo.Lead b WITH (NOLOCK) ON a.IdLead = b.IdLead
	INNER JOIN dbo.Contact ct WITH (NOLOCK) ON b.IdContact = ct.IdContact
	WHERE ct.IdAgent = ISNULL(@IdAgent, '')
		AND ct.IdAccountGroup = @IdAccountGroup
		AND ct.IdContactStatus > 0

	DECLARE @CalendarEvents TABLE (
		IdAgent VARCHAR(200)
		,IdCalendarEvent INT
		,IdEventType INT
		,IdEventStatus INT
		,Title VARCHAR(500)
		,[Description] VARCHAR(MAX)
		,IsPrivate CHAR(1)
		,IsAllDay CHAR(1)
		,StartDate DATETIME
		,EndDate DATETIME
		,IdLead INT
		,LeadName VARCHAR(500)
		,DateCreated DATETIME
		,AllowUpdate CHAR(1)
		,IdRecurringEvent INT
		,IdListing VARCHAR(50)
		,ListingTitle VARCHAR(4000)
		,ExternalSyncId VARCHAR(200)
		,DateModified DATETIME
		,IdContact INT
		,IdAppUser INT
		,CreatedBy VARCHAR(500)
		)

	INSERT INTO @CalendarEvents
	EXEC @TotalTodayEvents = [usp_CRM_GetCalendarEvent] @IdAccountGroup = @IdAccountGroup
		,@IdAccount = @IdAccount
		,@IdAppUserContext = @IdAppUserContext
		,@selectedDate = @SelectedDate

	SELECT @TotalTodayEvents = COUNT(*)
	FROM @CalendarEvents
	WHERE IdEventStatus = 10

	SELECT @TotalToDoTasks = COUNT(*)
	FROM Task
	WHERE IdAppUserContext = @IdAppUserContext
		AND IdTaskStatus = 10

	SELECT @TotalAmountOfBuyersBudgets = TotalAmountOfBuyersBudgets
	FROM Cache_SalesPipelineInfo
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND IdAgent = ISNULL(@IdAgent, '')
		AND StartDate = DATEADD(yy, DATEDIFF(yy, 0, GETDATE()), 0)
		AND EndDate = DATEADD(dd, 0, DATEDIFF(dd, 0, GETDATE()))

	SELECT @TotalHotContacts = COUNT(*)
	FROM contact
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdContactStatus = 30
		AND Active = 1
		AND IdAgent = ISNULL(@IdAgent, IdAgent)

	SELECT @TotalHotContacts AS TotalHotContacts
		,@TotalRecentInquries AS TotalRecentInquries
		,@TotalTodayEvents AS TotalTodayEvents
		,@TotalToDoTasks AS TotalToDoTasks
		,@TotalAmountOfBuyersBudgets AS TotalAmountOfBuyersBudgets
		
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetDashboardActivityCount
	TO [crm]