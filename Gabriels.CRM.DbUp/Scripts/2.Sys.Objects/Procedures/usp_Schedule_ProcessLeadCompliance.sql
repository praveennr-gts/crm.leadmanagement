SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Schedule_ProcessLeadCompliance]
AS
BEGIN
	SET NOCOUNT ON
	----------------------------------------------------------
	-- Temporary Variables
	----------------------------------------------------------
	
	DECLARE @SQLQueryRouteLeads NVARCHAR(MAX),
			@SQLQueryReassignLeads NVARCHAR(MAX),
			@SQLQueryAppendActivity NVARCHAR(MAX),
			@SQLQueryBHHSNJCampaign NVARCHAR(MAX)
	
	
	----------------------------------------------------------
	-- Temporary Tables
	----------------------------------------------------------

	CREATE TABLE #FlaggedLeads
	(
		IdAccountGroup INT,
		IdAccount INT,
		IdLead INT,
		IdLeadComplianceRule INT,
		RuleName NVARCHAR(200),
		DateLastActive DATETIME,
		FlagRouteLead INT,
		IdAgentPrevious NVARCHAR(50),
		AgentEmailPrevious NVARCHAR(150),
		IdEmailTemplateAgentPrevious INT,
		IdAgentReassign NVARCHAR(50),
		AgentEmailReassign NVARCHAR(150),
		IdEmailTemplateAgentReassign INT,
		LeadURL NVARCHAR(1000),
		ContactName NVARCHAR(100),
		LeadDateLastActive DATETIME
	)


	----------------------------------------------------------
	-- Get Non-Compliant Leads
	----------------------------------------------------------

	;WITH #FullFlaggedLeadsList AS
	(
		SELECT
			IdAccountGroup					= b.IdAccountGroup,
			IdAccount						= b.IdAccount,
			IdLead							= a.IdLead,
			IdLeadComplianceRule			= c.IdLeadComplianceRule,
			ContactName						= ISNULL(b.Firstname,'')+' '+ISNULL(b.LastName,''),
			LeadDateLastActive				= a.DateLastActive,
			RuleName						= c.RuleName,
			DateLastActive					= a.DateLastActive,
			FlagRouteLead					= c.FlagRouteLead,
			IdAgentPrevious					= b.IdAgent,
			IdEmailTemplateAgentPrevious	= c.IdEmailTemplateAgentPrevious,
			IdAgentReassign					= c.IdAgentReassign,
			IdEmailTemplateAgentReassign	= c.IdEmailTemplateAgentReassign,
			PriorityOrder					= ROW_NUMBER() OVER (PARTITION BY a.IdLead ORDER BY c.PriorityOrder)
		FROM Lead a WITH(NOLOCK)
			INNER JOIN dbo.Contact b WITH(NOLOCK)
				ON a.IdContact = b.IdContact
			INNER JOIN dbo.Configuration_LeadComplianceRules c WITH(NOLOCK)
				ON b.IdAccountGroup = c.IdAccountGroup AND (b.IdAccount = c.IdAccount OR c.IdAccount=0)
			INNER JOIN dbo.IntervalType d WITH(NOLOCK)
				ON c.IdIntervalType = d.IdIntervalType
			LEFT JOIN vw_CRM_LeadLastActivity e WITH(NOLOCK)
				ON a.IdLead = e.IdLead
		WHERE b.IdContactStatus > 0
			AND b.Active = 1
			AND c.Active = 'Y'
			AND ISNULL(b.IdAgent,'') NOT IN ('',ISNULL(c.IdAgentReassign,''))
			AND 1 = (CASE
						WHEN c.CheckInactivity = 0
							THEN 1
						WHEN c.CheckInactivity = 1
								AND DATEDIFF(SECOND,a.DateLastActive,GETDATE()) >= ISNULL(c.MinInterval * d.SecondsPerUnit, 0)
								AND DATEDIFF(SECOND,a.DateLastActive,GETDATE()) < ISNULL(c.MaxInterval * d.SecondsPerUnit, 999999999)
								AND e.ActivityType IN(1,1115) -- Last Action is Reassign or Lead Routing Completed - Agent Acknowledged 
							THEN 1
						ELSE 0 END)
			AND 1 = (CASE
						WHEN c.CheckIsRouted = 0
							THEN 1
						WHEN c.CheckIsRouted = 1
								AND e.ActivityType = 1115
								AND EXISTS (SELECT *
											FROM dbo.Configuration_LeadRouting WITH(NOLOCK)
											WHERE IdAccountGroup = b.IdAccountGroup AND (IdAccount = b.IdAccount OR IdAccount=0) AND Active = 'Y')
							THEN 1
						ELSE 0 END)
			--Special Logic for J.J. Elek - Only apply rules to New and Engaged Leads
			AND 1 = (CASE
						WHEN c.IdAccountGroup = 504 AND c.IdAccount = 3 AND b.IdContactStatus NOT IN (10,20)
							THEN 0
						ELSE 1 END)

			---Special Logic for BHHSNJ- Company Lead only applicable
			AND 1 = (CASE
						WHEN c.IdAccountGroup=514 AND ISNULL(a.LeadFlag,'')<>'Company Lead'
							THEN 0
						ELSE 1 END)
			---For Kuper to check whether the lead has entered routing queue for reassign activity
			AND 1 = (CASE
						WHEN b.IdAccountGroup=10 AND b.IdAccount=874 
							AND EXISTS(SELECT 1 FROM dbo.LeadActivity WITH(NOLOCK) WHERE Idlead=a.IdLead AND ActivityType=1115)
							AND NOT EXISTS(SELECT 1 FROM dbo.LeadActivity WITH(NOLOCK) WHERE Idlead=a.IdLead AND ActivityType=1 AND ISNULL(IdAppUser,0)>0)
						THEN 1
						WHEN b.IdAccount<>874 
						THEN 1
						ELSE 0 END)
			AND 1 = (CASE
						WHEN b.IdAccountGroup=10  AND b.IdAccount=1145  AND (b.DateCreated<'2018-05-11 09:00:00.000' or b.IdAgent='1145-AUX0000003')
							THEN 0
						ELSE 1 END)
	)	
	INSERT INTO #FlaggedLeads
	(
		IdAccountGroup, IdAccount, IdLead, IdLeadComplianceRule, RuleName, DateLastActive, FlagRouteLead,
		IdAgentPrevious, IdEmailTemplateAgentPrevious, IdAgentReassign, IdEmailTemplateAgentReassign, 
		ContactName,LeadDateLastActive
	)
	SELECT
		IdAccountGroup, IdAccount, IdLead, IdLeadComplianceRule, RuleName, DateLastActive, FlagRouteLead,
		IdAgentPrevious, IdEmailTemplateAgentPrevious, IdAgentReassign, IdEmailTemplateAgentReassign,
		ContactName, LeadDateLastActive
	FROM #FullFlaggedLeadsList x
	WHERE PriorityOrder = 1
		--Below script commented to trigger lead compliance rule more than once in a day for a lead if it is assigned to more than one agent
		AND NOT EXISTS (SELECT *
								FROM Log_LeadCompliance WITH(NOLOCK)
						WHERE IdLead = x.IdLead
								AND IdLeadComplianceRule = x.IdLeadComplianceRule
								AND IdAgentPrevious=x.IdAgentPrevious
								AND IdLogLeadCompliance in(SELECT MAX(IdLogLeadCompliance)
																FROM Log_LeadCompliance WITH(NOLOCK)
															WHERE IdLead=x.IdLead ))


	UPDATE a
	SET AgentEmailPrevious = c.AgentEmail
	FROM #FlaggedLeads a
		INNER JOIN dbo.Cache_ParentAccounts b 
			ON a.IdAccountGroup = b.IdAccountGroup AND a.IdAccount = b.IdAccount
		INNER JOIN dbo.Cache_Agent c 
			ON b.IdWebsite = c.IdWebsite AND a.IdAgentPrevious = c.IdAgent
	WHERE a.IdAgentPrevious IS NOT NULL


	UPDATE a
	SET AgentEmailReassign = c.AgentEmail
	FROM #FlaggedLeads a
		INNER JOIN dbo.Cache_ParentAccounts b 
			ON a.IdAccountGroup = b.IdAccountGroup AND a.IdAccount = b.IdAccount
		INNER JOIN dbo.Cache_Agent c 
			ON b.IdWebsite = c.IdWebsite AND a.IdAgentReassign = c.IdAgent
	WHERE a.IdAgentReassign IS NOT NULL


	UPDATE a
	SET LeadURL = 'http://' + ISNULL(b.WebsiteUrl,dbo.udf_CRM_GetEnvironmentVariable('DefaultCRMUrl')) + '/LeadDetail/' + CONVERT(NVARCHAR,IdLead)
	FROM #FlaggedLeads a
		LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation b 
			ON a.IdAccountGroup = b.IdAccountGroup AND (a.IdAccount = b.IdAccount or b.IdAccount=0)


	----------------------------------------------------------
	-- Send Notification to Previous Agent
	----------------------------------------------------------
/*
	--Combine multiple leads in one notification email
	;WITH #AgentPreviousEmails AS
	(
		SELECT DISTINCT
			AgentEmailPrevious, IdEmailTemplateAgentPrevious
		FROM #FlaggedLeads
		WHERE ISNULL(AgentEmailPrevious,'') <> ''
			AND IdEmailTemplateAgentPrevious > 0
	)
	INSERT INTO dbo.Queue_Email
	(
		FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments,
		DateCreated, IdSMTPConfig, IdCampaignEmail
	)
	SELECT
		FromAddress			= ISNULL(NULLIF(b.DefaultFrom,''),'crm@gabriels.net'),
		ReplyToAddress		= '',
		ToAddress			= a.AgentEmailPrevious,
		CCAddress			= ISNULL(b.DefaultCC,''),
		BCCAddress			= 'cyzhang@gabriels.net', --ISNULL(b.DefaultBCC,''), 
		[Subject]			= b.[Subject],
		Body				= b.Body
								+ N'<br/>'
								+ (SELECT N'<br/>' + LeadURL
								   FROM #FlaggedLeads
								   WHERE AgentEmailPrevious = a.AgentEmailPrevious
										AND IdEmailTemplateAgentPrevious = a.IdEmailTemplateAgentPrevious
								   FOR XML PATH(''), TYPE).value('.[1]', 'NVARCHAR(MAX)'),
		Headers				= '',
		Attachments			= '',
		DateCreated			= GETDATE(),
		IdSMTPConfig		= dbo.udf_CRM_GetEnvironmentVariable('NotificationIdSMTPConfig'),
		IdCampaignEmail		= 0
	FROM #AgentPreviousEmails a
		INNER JOIN dbo.EmailTemplate b
			ON a.IdEmailTemplateAgentPrevious = b.IdEmailTemplate
*/

	INSERT INTO dbo.Queue_Email
	(
		FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments,
		DateCreated, IdSMTPConfig, IdCampaignEmail
	)
	SELECT
		FromAddress			= ISNULL(NULLIF(b.DefaultFrom,''),'crm@gabriels.net'),
		ReplyToAddress		= '',
		ToAddress			= a.AgentEmailPrevious,
		CCAddress			= CASE WHEN a.IdaccountGroup=10 AND a.IdAccount=874 THEN 'lynn.hernandez@kupersir.com,'+ISNULL(b.DefaultCC,'') ELSE ISNULL(b.DefaultCC,'') END,
		BCCAddress			= 'praveen@gabriels.net,ragul@gabriels.net,saranraj@gabriels.net,vinoth@gabriels.net', --ISNULL(b.DefaultBCC,''), 
		[Subject]			= b.[Subject],
		Body				= REPLACE(REPLACE(REPLACE(REPLACE(
								b.Body, '{{LeadURL}}', LeadURL
								),
								'{{LeadDateLastActive}}', CONVERT(VARCHAR, LeadDateLastActive, 120)
								),
								'{{ContactName}}', a.ContactName
								),
								'{{TemplateHeaderLogo}}', c.TemplateHeaderLogo
								),
		Headers				= '',
		Attachments			= '',
		DateCreated			= GETDATE(),
		IdSMTPConfig		= ISNULL(cc.IdSMTPConfig,3),
		IdCampaignEmail		= 0
	FROM #FlaggedLeads a
		INNER JOIN dbo.EmailTemplate b WITH(NOLOCK)
			ON a.IdEmailTemplateAgentPrevious = b.IdEmailTemplate
		LEFT JOIN dbo.Configuration_Feature c  WITH(NOLOCK)
			ON a.IdAccountGroup = c.IdAccountGroup AND (c.IdAccount = a.IdAccount OR c.IdAccount=0)
		LEFT JOIN dbo.Cache_ParentAccounts d 
			ON a.IdAccountGroup = d.IdAccountGroup
		LEFT JOIN Configuration_WebsitePrimaryAccount e ON e.IdWebsite = d.ClientIdWebsite
		LEFT JOIN Configuration_CustomSMTP cc
			ON c.IdAccountGroup=cc.IdAccountGroup AND (c.IdAccount = cc.IdAccount OR cc.IdAccount=0) AND cc.Active='Y'
	WHERE ISNULL(AgentEmailPrevious,'') <> '' AND IdEmailTemplateAgentPrevious > 0 
	AND
			(c.IdAccount = a.IdAccount
			OR (
				c.IdAccount = 0
				AND e.IdWebsite IS NULL
				))

	----------------------------------------------------------
	-- Send Notification to Reassigned Agent
	----------------------------------------------------------

	;WITH #AgentReassignEmails AS
	(
		SELECT DISTINCT
			AgentEmailReassign, IdEmailTemplateAgentReassign, IdAccountGroup, IdAccount
		FROM #FlaggedLeads
		WHERE ISNULL(AgentEmailReassign,'') <> ''
			AND IdEmailTemplateAgentReassign > 0
	)
	INSERT INTO dbo.Queue_Email
	(
		FromAddress, ReplyToAddress, ToAddress, CCAddress, BCCAddress, [Subject], Body, Headers, Attachments,
		DateCreated, IdSMTPConfig, IdCampaignEmail
	)
	SELECT
		FromAddress			= ISNULL(NULLIF(b.DefaultFrom,''),'crm@gabriels.net'),
		ReplyToAddress		= '',
		ToAddress			= a.AgentEmailReassign,
		CCAddress			= ISNULL(b.DefaultCC,''),
		BCCAddress			= 'praveen@gabriels.net,ragul@gabriels.net,saranraj@gabriels.net,vinoth@gabriels.net', --ISNULL(b.DefaultBCC,''),
		[Subject]			= b.[Subject],
		Body				= b.Body
								+ N'<br/>'
								+ (SELECT N'<br/>' + LeadURL
								   FROM #FlaggedLeads
								   WHERE AgentEmailReassign = a.AgentEmailReassign
										AND IdEmailTemplateAgentReassign = a.IdEmailTemplateAgentReassign
								   FOR XML PATH(''), TYPE).value('.[1]', 'NVARCHAR(MAX)'),
		Headers				= '',
		Attachments			= '',
		DateCreated			= GETDATE(),
		IdSMTPConfig		= 3,
		IdCampaignEmail		= 0
	FROM #AgentReassignEmails a
		INNER JOIN dbo.EmailTemplate b WITH(NOLOCK)
			ON a.IdEmailTemplateAgentReassign = b.IdEmailTemplate
		LEFT JOIN Configuration_CustomSMTP cc
			ON a.IdAccountGroup=cc.IdAccountGroup AND (a.IdAccount = cc.IdAccount OR cc.IdAccount=0) AND cc.Active='Y'




--	----BHHSNJ Auto Trigger Campaign

--	CREATE TABLE #BHHSNJ_Auto_Trigger_Campaign(Idlead INT,CreatedBy VARCHAR(50), ManagerEmail VARCHAR(500))----To hold the lead details to start the campaign

--	---To identify the leads and insert into #BHHSNJ_Auto_Trigger_Campaign table to start the campaign

--	INSERT INTO #BHHSNJ_Auto_Trigger_Campaign

--	SELECT DISTINCT b.idlead,
--      a.IdAgent,
--      CASE WHEN ISNULL(ba.ManagerEmail,'')='' THEN 'jrastall@homecapitalnetwork.com' ELSE ba.ManagerEmail+',jrastall@homecapitalnetwork.com' END ---Manager and jrastall@homecapitalnetwork.com added
--FROM dbo.Contact a
--      INNER JOIN dbo.Lead b
--            ON a.IdContact=b.IdContact 
--      INNER JOIN dbo.Cache_Agent c
--            ON a.IdAgent=c.IdAgent AND a.IdAccountGroup = c.IdAccountGroup
--      LEFT JOIN dbo.BHHSNJ_Agent_Routing ba------To identify the agent manager email
--            ON a.IdAgent=ba.IdAgent
--WHERE a.IdAccountGroup=514 -- BHHSNJ
--      AND b.LeadFlag='COMPANY LEAD' -- Company Lead
--      AND a.Active='Y' -- Not Deleted
--      AND EXISTS (SELECT * FROM dbo.LeadActivity WHERE (ActivityType<1100 AND ActivityType<>1) AND IdAgent = a.IdAgent AND Idlead=b.IdLead ) ---To confirm last lead activity is not related to routing and lead compliance and reassign
--      AND NOT EXISTS (SELECT * FROM dbo.Campaign e --------To Check the campaign is not already tirggered
--                        INNER JOIN dbo.Campaign_DripMarketing f
--                                    ON e.idcampaign=f.idcampaign
--                  WHERE f.IdDripMarketingWorkflow=1001
--                              and e.IdLead=b.IdLead)


--	IF EXISTS (SELECT 1 FROM #BHHSNJ_Auto_Trigger_Campaign)
--	BEGIN

--	SET @SQLQueryBHHSNJCampaign  = STUFF((SELECT
--				NCHAR(10) + N'EXEC usp_CRM_CreateCampaign_DripMarketing' + NCHAR(10)
--					  + N'@IdLead = ' + CONVERT(NVARCHAR,IdLead) + ',' + NCHAR(10)
--					  + N'@IdDripMarketingWorkflow =1001,' + NCHAR(10)
--					  + N'@CreatedBy =''CRM Auto Create'',' + NCHAR(10)------------The campaign will be created by assigned agent
--					  + N'@DripBCCAddress = ''' + ManagerEmail+ N''';'+ NCHAR(10)-----New parameter need to added in the SP usp_CRM_CreateCampaign_DripMarketing to receive the BCC address
--				FROM #BHHSNJ_Auto_Trigger_Campaign
--				FOR XML PATH(''), TYPE).value('.[1]', 'NVARCHAR(MAX)'), 1, 1, '')
				
--	EXEC dbo.sp_executesql @SQLQueryBHHSNJCampaign
	
--	END


	----------------------------------------------------------
	-- Log Lead Activity
	----------------------------------------------------------

	SET @SQLQueryAppendActivity = STUFF((SELECT
											NCHAR(10) + N'EXEC usp_CRM_AppendLeadActivity' + NCHAR(10)
												+ N'@IdLead = ' + CONVERT(NVARCHAR,IdLead) + ',' + NCHAR(10)
												+ N'@ActivityType=1140,'+ NCHAR(10)
												+ N'@IdAgent='''','+ NCHAR(10)
												+ N'@Comments=''' +RuleName+N' Compliance Rule Triggered.'';' + NCHAR(10)
										FROM #FlaggedLeads
										FOR XML PATH(''), TYPE).value('.[1]', 'NVARCHAR(MAX)'), 1, 1, '')


	EXEC dbo.sp_executesql @SQLQueryAppendActivity


	----------------------------------------------------------
	-- Push Leads to Routing Queue
	----------------------------------------------------------

	SET @SQLQueryRouteLeads = STUFF((SELECT
										NCHAR(10) + N'EXEC usp_Utility_StartLeadRouting' + NCHAR(10)	
											+ N'@IdLead='+CONVERT(NVARCHAR,IdLead) + N';'
										FROM #FlaggedLeads
										WHERE FlagRouteLead = 1
										FOR XML PATH(''), TYPE).value('.[1]', 'NVARCHAR(MAX)'), 1, 1, '')


	EXEC dbo.sp_executesql @SQLQueryRouteLeads


	----------------------------------------------------------
	-- Reassign Leads
	----------------------------------------------------------
	
	SET @SQLQueryReassignLeads = STUFF((SELECT
											NCHAR(10) + N'EXEC usp_CRM_ReassignLead' + NCHAR(10)
												+ N'@IdLead = ' + CONVERT(NVARCHAR,IdLead) + ',' + NCHAR(10)
												+ N'@IdAgent = ''' + ISNULL(IdAgentReassign,'') + N''',' + NCHAR(10)
												+ N'@Comments = ''Agent is reassigned by the Lead Compliance process'';' + NCHAR(10)
										FROM #FlaggedLeads
										WHERE 1= CASE WHEN IdAccountGroup=10 AND IdAccount=874 AND ISNULL(IdAgentReassign,'')='' AND IdLeadComplianceRule=10 THEN 1
										            WHEN ISNULL(IdAgentReassign,'') <> '' THEN 1
													ELSE 0 END
										FOR XML PATH(''), TYPE).value('.[1]', 'NVARCHAR(MAX)'), 1, 1, '')


	EXEC dbo.sp_executesql @SQLQueryReassignLeads



	

	----------------------------------------------------------
	-- Log Compliance Activity
	----------------------------------------------------------

	INSERT INTO dbo.Log_LeadCompliance
	(
		LogDateTime, IdLead, IdLeadComplianceRule, IdAgentPrevious, IdAgentReassign
	)
	SELECT
		LogDateTime	= GETDATE(),
		IdLead,
		IdLeadComplianceRule,
		IdAgentPrevious,
		IdAgentReassign
	FROM #FlaggedLeads


	------------------------------------------------------------
	---- Return Non-Compliant Leads
	------------------------------------------------------------

	SELECT *
	FROM #FlaggedLeads
	ORDER BY IdLeadComplianceRule, IdLead

END
GO
GRANT EXEC
	ON [dbo].usp_Schedule_ProcessLeadCompliance
	TO [crm]