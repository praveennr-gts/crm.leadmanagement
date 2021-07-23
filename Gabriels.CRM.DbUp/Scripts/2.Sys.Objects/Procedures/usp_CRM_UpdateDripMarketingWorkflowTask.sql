SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateDripMarketingWorkflowTask] --36,303,602,10,'Test update Description','Test update Subject','Test update Body',NULL,NULL,'fromupdate@gabriels.net','bccupdate@gabriels.net',NULL,NULL,NULL
	 @IdAppUserContext INT
	,@IdDripMarketingWorkflow INT
	,@IdDripMarketingWorkflowTask INT
	,@TaskType INT
	,@Description VARCHAR(500) = NULL
	,
	--@DelayInDays INT,
	@Email_Subject VARCHAR(500) = NULL
	,@Email_Body VARCHAR(MAX) = NULL
	,@CalendarEvent_Title VARCHAR(500) = NULL
	,@CalendarEvent_Description VARCHAR(MAX) = NULL
	,@Email_From VARCHAR(500) = NULL
	,@Email_BCC VARCHAR(500) = NULL
	,@DelayUnit INT = NULL
	,@DelayValue INT = NULL
	,@ScheduledDate DATETIME = NULL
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
	FROM dbo.[vw_AppUser_AppUserContexts]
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
		IF @TaskType = 10
			UPDATE dbo.DripMarketingWorkflowTask
			SET TaskType = @TaskType
				,DelayInDays = CASE 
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
				,-- DelayInDays - int,
				Email_Subject = @Email_Subject
				,Email_Body = @Email_Body
				,[Description] = @Description
				,CalendarEvent_Title = NULL
				,CalendarEvent_Description = NULL
				,Email_From = ISNULL(@Email_From, Email_From)
				,Email_BCC = ISNULL(@Email_BCC, Email_BCC)
				,DelayUnit = ISNULL(@DelayUnit, DelayUnit)
				,DelayValue = ISNULL(@DelayValue, DelayValue)
				,ScheduledDate = ISNULL(@ScheduledDate, ScheduledDate)
			WHERE IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
				AND IdDripMarketingWorkflow = @IdDripMarketingWorkflow
		ELSE
			UPDATE dbo.DripMarketingWorkflowTask
			SET TaskType = @TaskType
				,DelayInDays = CASE 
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
				,-- DelayInDays - int,
				[Description] = @Description
				,Email_Subject = NULL
				,Email_Body = NULL
				,CalendarEvent_Title = @CalendarEvent_Title
				,CalendarEvent_Description = @CalendarEvent_Description
				,Email_From = NULL
				,Email_BCC = NULL
				,DelayUnit = ISNULL(@DelayUnit, DelayUnit)
				,DelayValue = ISNULL(@DelayValue, DelayValue)
				,ScheduledDate = ISNULL(@ScheduledDate, ScheduledDate)
			WHERE IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
				AND IdDripMarketingWorkflow = @IdDripMarketingWorkflow

		-- ReOrder All Tasks Based on Delays
		UPDATE a
		SET Sequence = b.Seq
		FROM dbo.DripMarketingWorkflowTask a
		INNER JOIN (
			SELECT IdDripMarketingWorkflowTask
				,ROW_NUMBER() OVER (
					ORDER BY DelayInDays
					) AS Seq
			FROM dbo.DripMarketingWorkflowTask
			WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
			) b ON a.IdDripMarketingWorkflowTask = b.IdDripMarketingWorkflowTask

		EXEC [usp_CRM_DeleteEmailPrintTemplateDrafts] @IdAppUserContext = @IdAppUserContext
			,@IdTemplate = @IdDripMarketingWorkflowTask
			,@TemplateType = 5
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateDripMarketingWorkflowTask
	TO [crm]