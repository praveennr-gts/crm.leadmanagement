SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_CreateCampaign_DripMarketing] @IdContact INT
	,@IdDripMarketingWorkflow INT
	,@CreatedBy VARCHAR(50)
	,@DripIncludeChildrenContactsOnly CHAR(1) = 'N'
	,@StartDate DATE = NULL
	,@IdListing VARCHAR(100) = NULL
	,@IdCampaignType INT = 50
	,@BCCAddress VARCHAR(4000) = NULL
	,@IdAppUserContext INT
	,@IdAgent VARCHAR(50) = ''
AS
BEGIN
	BEGIN TRAN

	-------------------------------------------------------------------------------------------------------
	-- Temporary Variables
	-------------------------------------------------------------------------------------------------------
	DECLARE @IdLead INT
		,@ContactName VARCHAR(500)
		,@DripIdCampaign INT
		,@DripSequenceNo INT = 0
		,@DripIdContacts VARCHAR(MAX)
		,@DripIdStatusGroups VARCHAR(MAX)
		,@DripIdTagGroups VARCHAR(MAX)
		,@DripIdLeadTypeGroups VARCHAR(MAX)
		,@DripAuthenticationToken VARCHAR(500)
		,@DripActivityComments VARCHAR(MAX)
		,@DripSubject VARCHAR(200)
		,@DripBody VARCHAR(MAX)
		,@DripFromAddress VARCHAR(500)
		,@DripCCAddress VARCHAR(4000)
		,@DripBCCAddress VARCHAR(4000)
		,@DripReplyToAddress VARCHAR(4000)
		,@DripIdRecords VARCHAR(MAX)
		,@DripScheduledDateTime DATETIME = NULL
		,@DripIdDripMarketingWorkflowTask INT
		,@CalSequenceNo INT
		,@CalIdAccountGroup INT
		,@CalIdAccount INT
		,@CalIdAgent VARCHAR(200)
		,@CalIdEventType INT
		,@CalTitle VARCHAR(500)
		,@CalDescription VARCHAR(MAX)
		,@CalIsAllDay CHAR(1)
		,@CalStartDate DATETIME
		,@CalEndDate DATETIME
		,@CalIsPrivate CHAR(1)
		,@CalIdLead INT = NULL
		,@CalIdContact INT = NULL
		,@CalIdDripMarketingWorkflowTask INT = NULL
		,@ContactPhone VARCHAR(100)
		,@ContactEmail VARCHAR(100)
		,@ValidDripCampaignCheck INT = 1
		,@IdAccountGroup INT = NULL
		,@IdAccount INT = NULL
		,@IdAppUser INT
		,@Comments NVARCHAR(MAX)
		,@IsCityHomePurchaseEvent BIT = 0
		,@CityHomePurchaseDateIsLeafYear BIT = 0

	-------------------------------------------------------------------------------------------------------
	-- Environment Specific Variables
	-------------------------------------------------------------------------------------------------------
	IF dbo.udf_CRM_GetEnvironmentVariable('CRMEnvironment') = 'GTS'
	BEGIN
		SET @DripIncludeChildrenContactsOnly = 'Y'
	END

	SET @DripIncludeChildrenContactsOnly = ISNULL(@DripIncludeChildrenContactsOnly, 'N')

	SELECT @IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = IdAgent
		,@IdAppUser = IdAppUser
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	-------------------------------------------------------------------------------------------------------
	-- Get CityHome Home Purchase or Rent/Lease workflow 
	-------------------------------------------------------------------------------------------------------
	IF @IdAccountGroup = 680
		AND EXISTS (
			SELECT TOP 1 1
			FROM DripMarketingWorkflow
			WHERE NAME = 'Home Purchase or Rent/Lease'
				AND IdAccountGroup = 680
				AND [Status] = 10
				AND IdDripMarketingWorkflow = @IdDripMarketingWorkflow
			)
	BEGIN
		SET @IsCityHomePurchaseEvent = 1
	END

	-------------------------------------------------------------------------------------------------------
	-- Getting Leaf Year Info and Home Purchase or Rent/Lease workflow  Date
	-------------------------------------------------------------------------------------------------------
	IF @IdAccountGroup = 680
		AND @IsCityHomePurchaseEvent = 1
		AND DATEPART(MM, @StartDate) = 2
		AND DATEPART(DD, @StartDate) = 29
	BEGIN
		SET @CityHomePurchaseDateIsLeafYear = 1
	END

	IF @IdAccountGroup = 680
		AND @IsCityHomePurchaseEvent = 1
		AND @CityHomePurchaseDateIsLeafYear = 0
		AND CONVERT(DATE, GETDATE()) > CONVERT(DATE, @StartDate)
	BEGIN
		SET @StartDate = CONVERT(VARCHAR, DATEPART(YY, GETDATE())) + '-' + CONVERT(VARCHAR, DATEPART(MM, @StartDate)) + '-' + CONVERT(VARCHAR, DATEPART(DD, @StartDate))
	END

	-------------------------------------------------------------------------------------------------------
	-- Handle Leaf Year Date, take 28/02 instead of 29/02
	-------------------------------------------------------------------------------------------------------
	IF @IdAccountGroup = 680
		AND @CityHomePurchaseDateIsLeafYear = 1
		AND @IsCityHomePurchaseEvent = 1
	BEGIN
		IF CONVERT(DATE, @StartDate) >= CONVERT(DATE, GETDATE())
		BEGIN
			SET @StartDate = DATEADD(DD, - 1, @StartDate)
		END
		ELSE IF CONVERT(DATE, @StartDate) < CONVERT(DATE, GETDATE())
		BEGIN
			SET @StartDate = CONVERT(VARCHAR, DATEPART(YY, GETDATE())) + '-' + CONVERT(VARCHAR, DATEPART(MM, @StartDate)) + '-' + CONVERT(VARCHAR, DATEPART(DD, DATEADD(DD, - 1, @StartDate)))
		END
	END

	-------------------------------------------------------------------------------------------------------
	-- Clean StartDate
	-------------------------------------------------------------------------------------------------------
	IF @IsCityHomePurchaseEvent = 0
	BEGIN
		IF @StartDate IS NULL
			OR DATEDIFF(D, @StartDate, GETDATE()) > 0
		BEGIN
			SET @StartDate = CONVERT(DATE, GETDATE())
		END
	END

	-------------------------------------------------------------------------------------------------------
	-- Get Basic Details
	-------------------------------------------------------------------------------------------------------
	--Assuming that if @IdContact is provided, we'll override parameters with Lead's info
	IF ISNULL(@IdContact, 0) > 0 
	BEGIN
    IF @IdAccountGroup <> 434
	BEGIN
		SELECT @IdAccountGroup = b.IdAccountGroup
			,@IdAccount = b.IdAccount
			,@IdAgent = ISNULL(b.IdAgent, '')
			,@IdLead = a.IdLead
			,@ContactName = ISNULL(b.FirstName, '') + ' ' + ISNULL(b.LastName, '')
			,@ContactPhone = ISNULL(cp.Phone, '')
			,@ContactEmail = ISNULL(ce.email, '')
		FROM Lead a WITH (NOLOCK)
		INNER JOIN Contact b WITH (NOLOCK) ON a.IdContact = b.IdContact
		LEFT JOIN ContactEmails ce WITH (NOLOCK) ON b.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN ContactPhones cp WITH (NOLOCK) ON b.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		WHERE b.IdContact = @IdContact
	END
	ELSE IF @IdAccountGroup = 434
	BEGIN
		SELECT @IdAccountGroup = b.IdAccountGroup
			,@IdAccount = b.IdAccount
			,@IdAgent = ISNULL(b.IdAgent, '')			
			,@ContactName = ISNULL(b.FirstName, '') + ' ' + ISNULL(b.LastName, '')
			,@ContactPhone = ISNULL(cp.Phone, '')
			,@ContactEmail = ISNULL(ce.email, '')
		FROM  Contact b WITH (NOLOCK) 
		LEFT JOIN ContactEmails ce WITH (NOLOCK) ON b.IdContact = ce.IdContact
			AND ce.[Primary] = 1
		LEFT JOIN ContactPhones cp WITH (NOLOCK) ON b.IdContact = cp.IdContact
			AND cp.[Primary] = 1
		WHERE b.IdContact = @IdContact
	END
	END

	-----------------------------------------------------------------------------------------
	--Valid Fixed Campaign Check
	-----------------------------------------------------------------------------------------
	IF EXISTS (
			SELECT 1
			FROM dbo.DripMarketingWorkflow WITH (NOLOCK)
			WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
				AND ISNULL(FixedDate, 'N') = 'Y'
			)
		IF NOT EXISTS (
				SELECT 1
				FROM dbo.DripMarketingWorkflowTask WITH (NOLOCK)
				WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
					AND CONVERT(DATE, ScheduledDate) >= CONVERT(DATE, Getdate())
					AND Active = 'Y'
				)
			SET @ValidDripCampaignCheck = 0

	-------------------------------------------------------------------------------------------------------
	-- Verify Campaign Type
	-------------------------------------------------------------------------------------------------------
	IF ISNULL(@IdListing, '') <> ''
	BEGIN
		SET @IdCampaignType = 60
	END

	-------------------------------------------------------------------------------------------------------
	-- Insert New Drip Marketing Campaign
	-------------------------------------------------------------------------------------------------------
	IF (
			(
				@IdCampaignType = 50
				AND ISNULL(@IdLead, 0) > 0
				)
			OR (
				@IdCampaignType = 60
				AND ISNULL(@IdListing, '') <> ''
				)
			OR (
				@IdCampaignType = 50
				AND ISNULL(@IdContact, 0) > 0 AND @IdAccountGroup = 434
				)
			)
		AND @ValidDripCampaignCheck = 1
	BEGIN
		INSERT INTO dbo.Campaign (
			IdCampaignType
			,NAME
			,IdLead
			,Active
			,DateCreated
			,CreatedBy
			,IdAccountGroup
			,AccountHierarchy
			,IdAppUserContext
			,IdContact
			)
		SELECT IdCampaignType = @IdCampaignType
			,NAME = ISNULL('[' + CASE @IdCampaignType
					WHEN 60
						THEN @IdListing
					ELSE @ContactName
					END + '] ', '') + NAME
			,IdLead = @IdLead
			,Active = 'Y'
			,DateCreated = GETDATE()
			,CreatedBy = @CreatedBy
			,IdAccountGroup = @IdAccountGroup
			,dbo.udf_CRM_GetAccountHierarchy(@IdAccountGroup, @IdAccount)
			,@IdAppUserContext
			,@IdContact
		FROM dbo.DripMarketingWorkflow WITH (NOLOCK)
		WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow

		SET @DripIdCampaign = SCOPE_IDENTITY()

		INSERT INTO dbo.Campaign_DripMarketing (
			IdCampaign
			,IdDripMarketingWorkflow
			,StartDate
			,Sequence
			)
		VALUES (
			@DripIdCampaign
			,@IdDripMarketingWorkflow
			,-- IdDripMarketingWorkflow - int
			@StartDate
			,-- StartDate - datetime
			0 -- Sequence - int
			)
	END

	IF ISNULL(@DripIdCampaign, 0) > 0
	BEGIN
		IF (ISNULL(@IdLead, 0) <> 0)
		BEGIN
			DECLARE @IdWebsite INT
				,@DefaultConfig BIT = 1
				,@ActivityType INT = NULL

			SELECT @IdWebsite = IdWebsite
			FROM Cache_ParentAccounts WITH (NOLOCK)
			WHERE IdAccountGroup = @IdAccountGroup
				AND IdAccount = @IdAccount

			IF EXISTS (
					SELECT TOP 1 1
					FROM Configuration_LeadActivity
					WHERE IdWebsite = @IdWebsite
					)
				SET @DefaultConfig = 0

			SELECT @ActivityType = ActivityType
				,@Comments = Description
			FROM Configuration_LeadActivity
			WHERE IdWebsite = CASE 
					WHEN @DefaultConfig = 0
						THEN @IdWebsite
					ELSE 0
					END
				AND Description IN (
					'Drip Campaign Added'
					,'Workflow Added'
					)

			IF @ActivityType IS NOT NULL
			BEGIN
				EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
					,@ActivityType = @ActivityType
					,@Comments = @Comments
					,@IdAgent = @IdAgent
					,@IdAppUser = @IdAppUser
			END
		END

		-------------------------------------------------------------------------------------------------------
		-- Add Emails to Queue
		-------------------------------------------------------------------------------------------------------
		SELECT a.FixedDate
			,b.IdDripMarketingWorkflowTask
			,b.Sequence
			,b.DelayInDays
			,b.DelayUnit
			,b.DelayValue
			,b.ScheduledDate
			,b.Email_Subject
			,b.Email_Body
			,b.Email_From
			,b.Email_BCC
			,CONVERT(VARCHAR, DATEPART(YY, DATEADD(D, DelayInDays, CONVERT(DATE, @StartDate)))) + '-' + CONVERT(VARCHAR, DATEPART(MM, @StartDate)) + '-' + CONVERT(VARCHAR, DATEPART(DD, @StartDate)) AS CityHomePurchaseDate
		INTO #EmailEvents
		FROM DripMarketingWorkflow a WITH (NOLOCK)
		INNER JOIN DripMarketingWorkflowTask b WITH (NOLOCK) ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
		WHERE a.IdDripMarketingWorkflow = @IdDripMarketingWorkflow
			AND b.TaskType = 10
			AND b.Active = 'Y'
			AND 1 = CASE 
				WHEN a.FixedDate = 'Y'
					AND b.ScheduledDate > GETDATE()
					THEN 1
				WHEN ISNULL(a.FixedDate, 'N') = 'N'
					THEN 1
				END

		SELECT @DripSequenceNo = MIN(Sequence)
		FROM #EmailEvents

		WHILE ISNULL(@DripSequenceNo, 0) > 0
		BEGIN
			SET @DripIdContacts = CONVERT(VARCHAR, ISNULL(@IdContact, ''))
			SET @DripIdStatusGroups = ''
			SET @DripIdTagGroups = ''
			SET @DripIdLeadTypeGroups = ''
			SET @DripIdRecords = ''

			--First, try to get Authentication Key from AppUser
			IF (
					ISNULL(@DripAuthenticationToken, '') = ''
					AND ISNULL(@CreatedBy, '') <> ''
					)
			BEGIN
				SELECT @DripAuthenticationToken = AuthenticationToken
				FROM dbo.AppUser WITH (NOLOCK)
				WHERE IdAppUser = @IdAppUser
			END

			--Second, try to get Authentication Key from Contact's IdAgent
			IF (
					ISNULL(@DripAuthenticationToken, '') = ''
					AND ISNULL(@IdAgent, '') <> ''
					)
			BEGIN
				SELECT @DripAuthenticationToken = AuthenticationToken
				FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
				WHERE IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
					AND IdAgent = @IdAgent
					AND DefaultContext = 1
			END

			--Finally, try to get Authentication Key from main AppUser
			IF (ISNULL(@DripAuthenticationToken, '') = '')
			BEGIN
				SELECT @DripAuthenticationToken = AuthenticationToken
				FROM dbo.vw_AppUser_AppUserContexts WITH (NOLOCK)
				WHERE IdAccountGroup = @IdAccountGroup
					AND IdAccount = @IdAccount
					AND Email LIKE '%-admin'
					AND DefaultContext = 1
			END

			SELECT @DripActivityComments = 'Template: [' + a.Email_Subject + ']'
				,@DripSubject = a.Email_Subject
				,@DripBody = a.Email_Body
				,@DripFromAddress = CASE 
					WHEN @IdDripMarketingWorkflow = 1001
						THEN 'Susan Magenta <susan.magenta@bhhsnj.com>'
					ELSE ISNULL(A.Email_From, '')
					END
				,-- Special Logic for BHHSNJ eTeam Company Drip
				@DripCCAddress = ''
				,@DripBCCAddress = COALESCE(@BCCAddress, a.Email_BCC, '')
				,@DripReplyToAddress = CASE 
					WHEN @IdDripMarketingWorkflow = 1001
						THEN 'susan.magenta@bhhsnj.com'
					ELSE ''
					END
				,-- Special Logic for BHHSNJ eTeam Company Drip
				@DripScheduledDateTime = CASE 
					WHEN A.FixedDate = 'Y'
						THEN CONVERT(DATETIME, CONVERT(VARCHAR(10), A.ScheduledDate, 126) + ' 09:00:00')
					WHEN @IdAccountGroup = 680
						AND @IsCityHomePurchaseEvent = 1
						THEN CONVERT(DATETIME, CONVERT(VARCHAR, CityHomePurchaseDate) + ' 09:00:00')
					ELSE DATEADD(D, a.DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, @StartDate) + ' 09:00:00'))
					END
				,@DripIdDripMarketingWorkflowTask = a.IdDripMarketingWorkflowTask
			FROM #EmailEvents a
			WHERE a.Sequence = @DripSequenceNo

			EXEC usp_Utility_PushDripCampaignQueue @IdContacts = @DripIdContacts
				,@IdStatusGroups = @DripIdStatusGroups
				,@IdTagGroups = @DripIdTagGroups
				,@IdLeadTypeGroups = @DripIdLeadTypeGroups
				,@IncludeChildrenContactsOnly = @DripIncludeChildrenContactsOnly
				,@AuthenticationToken = @DripAuthenticationToken
				,@IdCampaign = @DripIdCampaign
				,@ActivityComments = @DripActivityComments
				,@Subject = @DripSubject
				,@Body = @DripBody
				,@FromAddress = @DripFromAddress
				,@CCAddress = @DripCCAddress
				,@BCCAddress = @DripBCCAddress
				,@ReplyToAddress = @DripReplyToAddress
				,@IdRecords = @DripIdRecords
				,@ScheduledDateTime = @DripScheduledDateTime
				,@IdDripMarketingWorkflowTask = @DripIdDripMarketingWorkflowTask

			SELECT @DripSequenceNo = MIN(Sequence)
			FROM #EmailEvents
			WHERE Sequence > @DripSequenceNo
		END

		-------------------------------------------------------------------------------------------------------
		-- Add Calendar Events
		-------------------------------------------------------------------------------------------------------
		SELECT a.FixedDate
			,b.IdDripMarketingWorkflowTask
			,b.Sequence
			,b.DelayInDays
			,b.DelayUnit
			,b.DelayValue
			,b.ScheduledDate
			,b.CalendarEvent_Title
			,b.CalendarEvent_Description
			,CONVERT(VARCHAR, DATEPART(YY, DATEADD(D, DelayInDays, CONVERT(DATE, @StartDate)))) + '-' + CONVERT(VARCHAR, DATEPART(MM, @StartDate)) + '-' + CONVERT(VARCHAR, DATEPART(DD, @StartDate)) AS CityHomePurchaseDate
		INTO #CalendarEvents
		FROM DripMarketingWorkflow a WITH (NOLOCK)
		INNER JOIN DripMarketingWorkflowTask b WITH (NOLOCK) ON a.IdDripMarketingWorkflow = b.IdDripMarketingWorkflow
		WHERE a.IdDripMarketingWorkflow = @IdDripMarketingWorkflow
			AND ISNULL(b.CalendarEvent_Title, '') <> ''
			AND b.Active = 'Y'
			AND 1 = CASE 
				WHEN a.FixedDate = 'Y'
					AND b.ScheduledDate > GETDATE()
					THEN 1
				WHEN ISNULL(a.FixedDate, 'N') = 'N'
					THEN 1
				END

		SELECT @CalSequenceNo = MIN(Sequence)
		FROM #CalendarEvents

		WHILE ISNULL(@CalSequenceNo, 0) > 0
		BEGIN
			SET @CalIdAccountGroup = @IdAccountGroup
			SET @CalIdAccount = @IdAccount
			SET @CalIdAgent = @IdAgent
			SET @CalIdLead = @IdLead
			SET @CalIdContact = @IdContact

			SELECT @CalTitle = CalendarEvent_Title
				,@CalDescription = CalendarEvent_Description + ' ' + '[' + @ContactName + ' ' + @ContactPhone + ' ' + @ContactEmail + ']'
				,@CalIdEventType = 10
				,@CalIsAllDay = 'N'
				,@CalStartDate = CASE 
					WHEN FixedDate = 'Y'
						THEN CONVERT(DATETIME, CONVERT(VARCHAR(10), ScheduledDate, 126) + ' 09:00:00')
					WHEN @IsCityHomePurchaseEvent = 1
						AND @IdAccountGroup = 680
						THEN CONVERT(DATETIME, CONVERT(VARCHAR, CityHomePurchaseDate) + ' 09:00:00')
					ELSE DATEADD(D, DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, @StartDate) + ' 09:00:00'))
					END
				,@CalEndDate = CASE 
					WHEN FixedDate = 'Y'
						THEN CONVERT(DATETIME, CONVERT(VARCHAR(10), ScheduledDate, 126) + ' 09:30:00')
					WHEN @IsCityHomePurchaseEvent = 1
						AND @IdAccountGroup = 680
						THEN CONVERT(DATETIME, CONVERT(VARCHAR, CityHomePurchaseDate) + ' 09:30:00')
					ELSE DATEADD(D, DelayInDays, CONVERT(DATETIME, CONVERT(VARCHAR, @StartDate) + ' 09:30:00'))
					END
				,@CalIsPrivate = 'N'
				,@CalIdDripMarketingWorkflowTask = IdDripMarketingWorkflowTask
			FROM #CalendarEvents
			WHERE Sequence = @CalSequenceNo

			EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @CalIdAccountGroup
				,@IdAccount = @CalIdAccount
				,@IdAgent = @CalIdAgent
				,@IdAppUserContext = @IdAppUserContext
				,@IdEventType = @CalIdEventType
				,@Title = @CalTitle
				,@Description = @CalDescription
				,@IsAllDay = @CalIsAllDay
				,@StartDate = @CalStartDate
				,@EndDate = @CalEndDate
				,@IsPrivate = @CalIsPrivate
				,@IdLead = @CalIdLead
				,@IdCampaign = @DripIdCampaign
				,@IdDripMarketingWorkflowTask = @CalIdDripMarketingWorkflowTask
				,@IdListing = @IdListing
				,@Return = 0

			SELECT @CalSequenceNo = MIN(Sequence)
			FROM #CalendarEvents
			WHERE Sequence > @CalSequenceNo
		END
	END

	COMMIT TRAN
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_CreateCampaign_DripMarketing]
	TO [crm]