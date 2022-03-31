SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_DeleteDripMarketingWorkflowTask') IS NOT NULL
	DROP PROCEDURE usp_CRM_DeleteDripMarketingWorkflowTask
GO

CREATE PROCEDURE [dbo].[usp_CRM_DeleteDripMarketingWorkflowTask]
	@IdAppUserContext INT,
	@IdDripMarketingWorkflow INT,
	@IdDripMarketingWorkflowTask INT
AS
BEGIN
	DECLARE @IdAccount INT
	        ,@IdAccountGroup INT
	        ,@IdAgent VARCHAR(50)
			,@AccountHierarchy NVARCHAR(200)
			,@ID INT
			,@DateModified DATETIME =GETDATE()

	SELECT @IdAccount = IdAccount, @IdAccountGroup = IdAccountGroup,
	@IdAgent = CASE WHEN RecordType = 2 THEN IdAgent ELSE NULL END
	FROM dbo.vw_AppUser_AppUserContexts WHERE IdAppuserContext = @IdAppUserContext
	
	SET	@IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount) 
	
	SELECT @AccountHierarchy = AccountHierarchy
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF EXISTS (SELECT * FROM dbo.DripMarketingWorkflow
	WHERE IdDripMarketingWorkflow = @IdDripMarketingWorkflow
	AND IdAccountGroup = @IdAccountGroup
	AND (IdAccount = @IdAccount OR @IdAccount = 0 OR AccountHierarchy LIKE @AccountHierarchy + '%')
	AND IdAgent = ISNULL(@IdAgent, IdAgent))
	BEGIN    
		UPDATE dbo.DripMarketingWorkflowTask
		SET Active = 'N'
		WHERE IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask AND IdDripMarketingWorkflow = @IdDripMarketingWorkflow		
	END    

	IF EXISTS (
		SELECT TOP 1 1
		FROM dbo.Queue_DripEmail
		WHERE IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
			AND ProcessStatus = 10
		)
	BEGIN
		UPDATE dbo.Queue_DripEmail
		SET ProcessStatus = - 10
		WHERE ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'Scheduled'
				)
			AND IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
	END

	IF EXISTS (
		SELECT TOP 1 1
		FROM dbo.CalendarEvent
		WHERE IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
			AND IdEventStatus = 10
		)
	SELECT IdCalendarEvent
	INTO #ActiveDripEvents
	FROM dbo.CalendarEvent
	WHERE IdDripMarketingWorkflowTask = @IdDripMarketingWorkflowTask
		AND IdEventStatus = 10 --Active  

	SELECT @ID = MIN(IdCalendarEvent)
	FROM #ActiveDripEvents

	WHILE @ID IS NOT NULL
	BEGIN
		EXEC usp_CRM_DeleteCalendarEvent @IdCalendarEvent = @ID
			,@IdAppUserContext = @IdAppUserContext
			,@ForceUpdate = 'Y' --Force the deletion without authentication 
			,@DateModified = @DateModified

		SELECT @ID = MIN(IdCalendarEvent)
		FROM #ActiveDripEvents
		WHERE IdCalendarEvent > @ID
	END 
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteDripMarketingWorkflowTask
	TO [crm]