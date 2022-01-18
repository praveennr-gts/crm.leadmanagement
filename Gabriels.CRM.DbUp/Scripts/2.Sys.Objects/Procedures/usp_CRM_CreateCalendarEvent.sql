SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateCalendarEvent] @IdAccountGroup INT
	,@IdAccount INT
	,@IdAgent VARCHAR(200)
	,@IdAppUserContext INT
	,@IdEventType INT
	,@Title VARCHAR(500)
	,@Description VARCHAR(MAX)
	,@IsAllDay CHAR(1)
	,@StartDate DATETIME
	,@EndDate DATETIME
	,@IsPrivate CHAR(1)
	,@IdLead INT = NULL
	,
	--@IdContact INT = NULL,
	@IdCampaign INT = NULL
	,@IdDripMarketingWorkflowTask INT = NULL
	,@IdListing VARCHAR(50) = NULL
	,@IdRecurringEvent INT = NULL
	,@RecurringEventStatus VARCHAR(200) = NULL
	,@ExternalSyncId VARCHAR(200) = NULL
	,@DateModified DATETIME = NULL
	,@Return BIT = 1
	,@IdContact INT = NULL
	,@SyncProviderType INT = NULL
AS
BEGIN
	DECLARE @Name VARCHAR(300)
		,@Email VARCHAR(300)
		,@Phone VARCHAR(100)
		,@IdAccount1 INT
		,@IdAccountGroup1 INT
		,@IdCalendarEvent INT
		,@AccountHierarchy NVARCHAR(200)
		,@IdAppuser INT

	SET @IdAppuser = (SELECT IdAppuser FROM AppUser_Contexts WHERE IdAppUserContext = @IdAppUserContext)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM AppUser_Contexts
	WHERE IdAppUserContext  = @IdAppUserContext
	
	IF ISNULL(@ExternalSyncId, '') <> ''
	BEGIN
		SET @IsPrivate = 'Y'
	END

	-------------------------------------------------------------------------------------------		
	IF @IdContact IS NULL
		SELECT @IdContact = IdContact
		FROM Lead WITH (NOLOCK)
		WHERE IdLead = @IdLead

	SELECT @Name = FirstName+' '+LastName
		,@Email = ce.Email
		,@Phone = cp.Phone
	FROM Contact a WITH (NOLOCK)
	LEFT JOIN ContactEmails ce WITH (NOLOCK) ON a.IdContact = ce.IdContact
		AND ce.[Primary] = 1
	LEFT JOIN ContactPhones cp WITH (NOLOCK) ON a.IdContact = cp.IdContact
		AND cp.[Primary] = 1
	WHERE a.IdContact = @IdContact

	---------------------------------------------------------------------------------------------
	CREATE TABLE #TEMP (
		Id INT Identity
		,IdAccount INT
		,IdAccountGroup INT
		,[COUNT] INT
		)

	INSERT INTO #TEMP (
		IdAccount
		,IdAccountGroup
		,[COUNT]
		)
	SELECT B.IdAccount
		,B.IdAccountGroup
		,COUNT(*)
	FROM [AppUser_ExchangeSync] A WITH (NOLOCK)
	INNER JOIN AppUser_Contexts  B WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE IdAppUserContext = @IdAppUserContext
	GROUP BY B.IdAccount
		,B.IdAccountGroup

	----------------------------------------------------------------------------------------------
	SELECT @IdAccount1 = ISNULL(IdAccount, '')
		,@IdAccountGroup1 = ISNULL(IdAccountGroup, '')
	FROM #TEMP
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	-------------------------------------------------------------------------------------------------
	INSERT INTO dbo.CalendarEvent (
		IdAppUser
		,IdEventType
		,Title
		,Description
		,IsPrivate
		,IsAllDay
		,StartDate
		,EndDate
		,IdLead
		,
		--IdContact,
		DateCreated
		,IdCampaign
		,IdDripMarketingWorkflowTask
		,IdRecurringEvent
		,RecurringEventStatus
		,IdListing
		,DateModified
		,IdContact
		,AccountHierarchy
		)
	VALUES (
		@IdAppuser
		,@IdEventType
		,@Title
		,CASE 
			WHEN (
					@IdDripMarketingWorkflowTask IS NULL
					AND @IdAccountGroup1 IS NOT NULL
					AND @IdContact IS NOT NULL
					)
				THEN ISNULL(@Description, '') + ' ' + '[ContactInfo]:' + ' ' + 'Name:' + ISNULL(@Name, '') + ';' + ' ' + 'Email:' + ISNULL(@Email, '') + ';' + ' ' + 'Phone:' + ISNULL(@Phone, '')
			ELSE ISNULL(@Description, '')
			END
		,CASE 
			WHEN @IdAccountGroup = 530
				AND ISNULL(@IdAgent, '') <> ''
				THEN 'Y'
			ELSE @IsPrivate
			END
		,@IsAllDay
		,@StartDate
		,@EndDate
		,@IdLead
		,
		--@IdContact,
		GETDATE()
		,@IdCampaign
		,@IdDripMarketingWorkflowTask
		,ISNULL(@IdRecurringEvent, '0')
		,@RecurringEventStatus
		,@IdListing
		,ISNULL(@DateModified, GETDATE())
		,@IdContact
		,@AccountHierarchy
		)

	SET @IdCalendarEvent = SCOPE_IDENTITY()

	IF ISNULL(@SyncProviderType, '') = ''
	BEGIN
		INSERT INTO Calendar_ExternalSync (
			IdCalendar
			,ExternalSyncId
			,SyncProviderType
			)
		SELECT @IdCalendarEvent
			,@ExternalSyncId
			,1
		
		UNION
		
		SELECT @IdCalendarEvent
			,@ExternalSyncId
			,2
		
UNION
		
		SELECT @IdCalendarEvent
			,@ExternalSyncId
			,3
	END
	ELSE
		INSERT INTO Calendar_ExternalSync (
			IdCalendar
			,ExternalSyncId
			,SyncProviderType
			)
		SELECT @IdCalendarEvent
			,@ExternalSyncId
			,@SyncProviderType

	IF @Return = 1
		SELECT @IdCalendarEvent AS IdCalendarEvent
END
GO
GRANT EXECUTE ON [dbo].[usp_CRM_CreateCalendarEvent] TO [crm]