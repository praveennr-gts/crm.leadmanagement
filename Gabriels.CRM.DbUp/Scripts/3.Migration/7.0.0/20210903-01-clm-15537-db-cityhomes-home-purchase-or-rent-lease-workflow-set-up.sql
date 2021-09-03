DECLARE @IdDripMarketingWorkflowNew INT

IF DB_NAME()='CRM'
BEGIN

IF NOT EXISTS (
		SELECT *
		FROM DripMarketingWorkflow
		WHERE NAME = 'Home Purchase or Rent/Lease'
			AND IdAccountGroup = 618
			AND [Status] = 10
		)
BEGIN
	INSERT INTO DripMarketingWorkflow (
		[Name]
		,[Description]
		,IdAgent
		,IdAccountGroup
		,IdAccount
		,IdCampaignType
		,FixedDate
		,AccountHierarchy
		,IsShared
		,[STATUS]
		)
	SELECT [Name]
		,[Description]
		,IdAgent
		,IdAccountGroup
		,IdAccount
		,IdCampaignType
		,FixedDate
		,AccountHierarchy
		,IsShared
		,[STATUS]
	FROM [172.20.4.25].CRM_Dev.dbo.DripMarketingWorkflow
	WHERE IDDripMarketingWorkflow = 337

	SET @IdDripMarketingWorkflowNew = SCOPE_IDENTITY()

	INSERT INTO DripMarketingWorkflowTask (
		IDDripMarketingWorkflow
		,[Description]
		,[Sequence]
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
	SELECT @IdDripMarketingWorkflowNew
		,[Description]
		,[Sequence]
		,TaskType
		,DelayInDays
		,Email_Subject
		,Email_Body
		,CalendarEvent_Title
		,CalendarEvent_Description
		,GETDATE()
		,Active
		,Email_From
		,Email_BCC
		,DelayUnit
		,DelayValue
		,ScheduledDate
		,IsTemplateStudio
	FROM [172.20.4.25].CRM_Dev.dbo.DripMarketingWorkflowTask
	WHERE IDDripMarketingWorkflow = 337
		AND ACTIVE = 'Y'
END
END