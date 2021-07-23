SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_CreateDripMarketingWorkflowTask] --36,303,10,'Test Description','Test Subject','Test Body',NULL,NULL,'from@gabriels.net','bcc@gabriels.net',NULL,NULL,NULL,0
	@IdAppUserContext INT
	,@IdDripMarketingWorkflow INT
	,@TaskType INT
	,
	--@DelayInDays INT,
	@Description VARCHAR(200) = ''
	,@Email_Subject VARCHAR(500) = NULL
	,@Email_Body VARCHAR(MAX) = NULL
	,@CalendarEvent_Title VARCHAR(500) = NULL
	,@CalendarEvent_Description VARCHAR(MAX) = NULL
	,@Email_From VARCHAR(500) = NULL
	,@Email_BCC VARCHAR(500) = NULL
	,@DelayUnit INT = NULL
	,@DelayValue INT = NULL
	,@ScheduledDate DATETIME = NULL
	,@IsTemplateStudio BIT = 1
AS
BEGIN
	DECLARE @IdAppUser INT
	DECLARE @IdAccount INT
	DECLARE @IdAccountGroup INT
	DECLARE @IdAgent VARCHAR(50)
		,@AccountHierarchy NVARCHAR(200)

	SELECT @IdAppUser = IdAppUser
		,@IdAccount = IdAccount
		,@IdAccountGroup = IdAccountGroup
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAppUserContext = @IdAppUserContext

	SET @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup, @IdAccount)

	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (
			SELECT *
			FROM dbo.DripMarketingWorkflow
			WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
				AND IdAccountGroup = @IdAccountGroup
				AND (
					IdAccount = @IdAccount
					OR @IdAccount = 0
					OR AccountHierarchy LIKE @AccountHierarchy + '%'
					)
				AND IdAgent = ISNULL(@IdAgent, IdAgent)
			)
	BEGIN
		DECLARE @Sequence INT

		SELECT @Sequence = MAX(Sequence) + 1
		FROM dbo.DripMarketingWorkflowTask
		WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow

		SET @Sequence = ISNULL(@Sequence, 1)

		INSERT INTO dbo.DripMarketingWorkflowTask (
			IdDripMarketingWorkflow
			,[Description]
			,Sequence
			,TaskType
			,DelayInDays
			,Email_Subject
			,Email_Body
			,CalendarEvent_Title
			,CalendarEvent_Description
			,DateModified
			,Active
			,Email_From
			,Email_BCC
			,DelayUnit
			,DelayValue
			,ScheduledDate
			,IsTemplateStudio
			)
		VALUES (
			@IdDripMarketingWorkflow
			,-- IdDripMarketingWorkflow - int
			@Description + ' ' + 'Testing'
			,-- Description - varchar(200)
			@Sequence
			,@TaskType
			,-- TaskType - int
			CASE 
				WHEN (@DelayUnit = 10)
					THEN @DelayValue
				WHEN (@DelayUnit = 20)
					THEN @DelayValue * 7
				WHEN (@DelayUnit = 30)
					THEN @DelayValue * 30
				WHEN (@DelayUnit = 40)
					THEN @DelayValue * 365
				WHEN (@DelayUnit = 2)
					THEN @DelayValue
				WHEN (@DelayUnit = 5)
					THEN @DelayValue
				ELSE ''
				END
			,-- DelayInDays - int
			@Email_Subject
			,-- Email_Subject - varchar(500)
			@Email_Body
			,-- Email_Body - varchar(max)
			@CalendarEvent_Title
			,-- CalendarEvent_Title - varchar(500)
			@CalendarEvent_Description
			,-- CalendarEvent_Description - varchar(max)
			GETDATE()
			,-- DateModified - datetime
			'Y'
			,-- Active - char(1)
			ISNULL(@Email_From, '')
			,ISNULL(@Email_BCC, '')
			,ISNULL(@DelayUnit, '')
			,ISNULL(@DelayValue, '')
			,ISNULL(@ScheduledDate, '')
			,@IsTemplateStudio
			)
	END

	EXEC [usp_CRM_DeleteEmailPrintTemplateDrafts] @IdAppUserContext = @IdAppUserContext
		,@IdTemplate = NULL
		,@TemplateType = 5

	SELECT SCOPE_IDENTITY() AS IdDripMarketingWorkflowTask
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_CreateDripMarketingWorkflowTask
	TO [crm]