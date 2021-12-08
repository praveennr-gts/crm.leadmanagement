IF (
		SELECT TOP 1 VariableValue
		FROM Configuration_EnvironmentVariable
		WHERE VariableName = 'CRMEnvironment'
		) = 'Production'
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM DripMarketingWorkflow
			WHERE [Name] = 'Major Holiday'
			)
	BEGIN
		DECLARE @IdDripMarketingWorkflow INT

		INSERT INTO DripMarketingWorkflow (
			Name
			,Description
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,IdCampaignType
			,FixedDate
			,AccountHierarchy
			,IsShared
			,STATUS
			,IsRepeat
			)
		SELECT Name
			,Description
			,IdAgent
			,IdAccount
			,IdAccountGroup
			,IdCampaignType
			,FixedDate
			,AccountHierarchy
			,IsShared
			,STATUS
			,IsRepeat
		FROM [172.20.4.25].[CRM_Dev].dbo.DripMarketingWorkflow
		WHERE IdDripMarketingWorkflow = 372

		SET @IdDripMarketingWorkflow = Scope_identity()

		INSERT INTO DripMarketingWorkflowTask (
			IdDripMarketingWorkflow
			,Description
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
		SELECT @IdDripMarketingWorkflow
			,Description
			,Sequence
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
		FROM [172.20.4.25].[CRM_Dev].dbo.DripMarketingWorkflowTask
		WHERE IdDripMarketingWorkflow = 372
	END
END
GO