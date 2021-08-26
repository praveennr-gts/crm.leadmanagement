
IF DB_NAME()='CRM'
BEGIN
DECLARE @IdDripMarketingWorkflow INT
	,@IdDripMarketingWorkflowNew INT
	,@MaxNum INT
	,@MinNum INT
	,@Name VARCHAR(200)
DECLARE @TempDripMarketingWorkflow TABLE (
	Id INT IDENTITY
	,IdDripMarketingWorkflow INT
	,[NAME] VARCHAR(200)
	,[Description] VARCHAR(2000)
	,IdAccountGroup INT
	)

INSERT INTO @TempDripMarketingWorkflow (
	IdDripMarketingWorkflow
	,[NAME]
	,[Description]
	,IdAccountGroup
	)
SELECT IdDripMarketingWorkflow
	,[NAME]
	,[Description]
	,IdAccountGroup
FROM [172.20.4.25].CRM_Dev.dbo.DripMarketingWorkflow
WHERE IdAccountGroup = 618
	AND IdDripMarketingWorkflow IN (
		313
		,326
		,327
		,330
		,331
		,332
		,333
		)

SELECT @MaxNum = MAX(Id)
	,@MinNum = MIN(Id)
FROM @TempDripMarketingWorkflow

WHILE @MinNum <= @MaxNum
BEGIN
	SELECT @IdDripMarketingWorkflow = IdDripMarketingWorkflow
		,@Name = NAME
	FROM @TempDripMarketingWorkflow
	WHERE Id = @MinNum

	IF NOT EXISTS (
			SELECT *
			FROM DripMarketingWorkflow
			WHERE IdAccountGroup = 618
				AND Name = @Name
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
		WHERE IDDripMarketingWorkflow = @IdDripMarketingWorkflow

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
		WHERE IDDripMarketingWorkflow = @IdDripMarketingWorkflow
			AND ACTIVE = 'Y'
	END

	SET @MinNum = @MinNum + 1
END
END
GO

IF NOT EXISTS (
		SELECT *
		FROM dbo.Configuration_TemplateFooter
		WHERE AccountHierarchy = '618/618/1'
		AND IdWebsite = 618
		)
BEGIN
	INSERT INTO Configuration_TemplateFooter (
		IdWebSite
		,AccountHierarchy
		,TemplateFooterHtml
		)
	SELECT 618
		,'618/618/1'
		,'<tr>
 <td valign="top" style="padding-top:20px;">
 <table cellpadding="0" cellspacing="0" width="600">
 <tr>
 <td valign="top" style="color:#6E7073; font-family:''Montserrat'',Helvetica,sans-serif; font-size:15px;line-height: 22px;">
 This Email was send By: <br/>
 {{AgentName}} of {{BrokerName}}<br/>
 {{Address}}
 </td>
 <td align="right" valign="top" style="color:#6E7073; font-family:''Montserrat'',Helvetica,sans-serif; font-size:15px;line-height: 22px;">
 CityHomes.com respects your privacy.<br/>
 To opt out of this mailing.<br/>
 Please click to: <span style="color: #000000"><a href="" style="color: #000000; text-decoration:none;" target="_blank">Unsubscribe</a></span>
 </td>
 </tr>
 </table>
 </td>
</tr>'
END