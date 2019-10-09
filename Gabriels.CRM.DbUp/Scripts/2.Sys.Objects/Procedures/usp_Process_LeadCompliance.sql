SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Process_LeadCompliance') IS NOT NULL
	DROP PROCEDURE usp_Process_LeadCompliance
GO

CREATE PROCEDURE [dbo].[usp_Process_LeadCompliance]
AS
BEGIN
	----------------------------------------------------------
	-- Temporary Variables
	----------------------------------------------------------
	DECLARE @SQLQueryRouteLeads NVARCHAR(MAX)
		,@SQLQueryReassignLeads NVARCHAR(MAX)

	----------------------------------------------------------
	-- Temporary Tables
	----------------------------------------------------------
	CREATE TABLE #FlaggedLeads (
		IdAccountGroup INT
		,IdAccount INT
		,IdLead INT
		,IdLeadComplianceRule INT
		,RuleName NVARCHAR(200)
		,DateLastActive DATETIME
		,FlagRouteLead INT
		,IdAgentPrevious NVARCHAR(50)
		,AgentEmailPrevious NVARCHAR(150)
		,IdEmailTemplateAgentPrevious INT
		,IdAgentReassign NVARCHAR(50)
		,AgentEmailReassign NVARCHAR(150)
		,IdEmailTemplateAgentReassign INT
		,LeadURL NVARCHAR(1000)
		)
		----------------------------------------------------------
		-- Get Non-Compliant Leads
		----------------------------------------------------------
		;

	WITH #FullFlaggedLeadsList
	AS (
		SELECT IdAccountGroup = b.IdAccountGroup
			,IdAccount = b.IdAccount
			,IdLead = a.IdLead
			,IdLeadComplianceRule = c.IdLeadComplianceRule
			,RuleName = c.RuleName
			,DateLastActive = a.DateLastActive
			,FlagRouteLead = c.FlagRouteLead
			,IdAgentPrevious = b.IdAgent
			,IdEmailTemplateAgentPrevious = c.IdEmailTemplateAgentPrevious
			,IdAgentReassign = c.IdAgentReassign
			,IdEmailTemplateAgentReassign = c.IdEmailTemplateAgentReassign
			,PriorityOrder = ROW_NUMBER() OVER (
				PARTITION BY a.IdLead ORDER BY c.PriorityOrder
				)
		FROM Lead a
		INNER JOIN dbo.Contact b ON a.IdContact = b.IdContact
		INNER JOIN dbo.Configuration_LeadComplianceRules c ON b.IdAccountGroup = c.IdAccountGroup
			AND b.IdAccount = c.IdAccount
		INNER JOIN dbo.IntervalType d ON c.IdIntervalType = d.IdIntervalType
		LEFT JOIN vw_CRM_LeadLastActivity e ON a.IdLead = e.IdLead
		WHERE b.IdContactStatus > 0
			AND b.Active = 'Y'
			AND c.Active = 'Y'
			AND ISNULL(b.IdAgent, '') NOT IN (
				''
				,ISNULL(c.IdAgentReassign, '')
				)
			AND 1 = (
				CASE 
					WHEN c.CheckInactivity = 0
						THEN 1
					WHEN c.CheckInactivity = 1
						AND DATEDIFF(SECOND, a.DateLastActive, GETDATE()) >= ISNULL(c.MinInterval * d.SecondsPerUnit, 0)
						AND DATEDIFF(SECOND, a.DateLastActive, GETDATE()) < ISNULL(c.MaxInterval * d.SecondsPerUnit, 999999999)
						THEN 1
					ELSE 0
					END
				)
			AND 1 = (
				CASE 
					WHEN c.CheckIsRouted = 0
						THEN 1
					WHEN c.CheckIsRouted = 1
						AND e.ActivityType = 1115
						AND EXISTS (
							SELECT *
							FROM dbo.Configuration_LeadRouting
							WHERE IdAccountGroup = b.IdAccountGroup
								AND IdAccount = b.IdAccount
								AND Active = 'Y'
							)
						THEN 1
					ELSE 0
					END
				)
		)
	INSERT INTO #FlaggedLeads (
		IdAccountGroup
		,IdAccount
		,IdLead
		,IdLeadComplianceRule
		,RuleName
		,DateLastActive
		,FlagRouteLead
		,IdAgentPrevious
		,IdEmailTemplateAgentPrevious
		,IdAgentReassign
		,IdEmailTemplateAgentReassign
		)
	SELECT IdAccountGroup
		,IdAccount
		,IdLead
		,IdLeadComplianceRule
		,RuleName
		,DateLastActive
		,FlagRouteLead
		,IdAgentPrevious
		,IdEmailTemplateAgentPrevious
		,IdAgentReassign
		,IdEmailTemplateAgentReassign
	FROM #FullFlaggedLeadsList x
	WHERE PriorityOrder = 1
		AND NOT EXISTS (
			SELECT *
			FROM Log_LeadCompliance
			WHERE IdLead = x.IdLead
				AND DATEDIFF(D, LogDateTime, GETDATE()) = 0
				AND IdLeadComplianceRule = x.IdLeadComplianceRule
			)

	UPDATE a
	SET AgentEmailPrevious = c.AgentEmail
	FROM #FlaggedLeads a
	INNER JOIN dbo.Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	INNER JOIN dbo.Cache_Agent c ON b.IdWebsite = c.IdWebsite
		AND a.IdAgentPrevious = c.IdAgent
	WHERE a.IdAgentPrevious IS NOT NULL

	UPDATE a
	SET AgentEmailReassign = c.AgentEmail
	FROM #FlaggedLeads a
	INNER JOIN dbo.Cache_ParentAccounts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	INNER JOIN dbo.Cache_Agent c ON b.IdWebsite = c.IdWebsite
		AND a.IdAgentReassign = c.IdAgent
	WHERE a.IdAgentReassign IS NOT NULL

	UPDATE a
	SET LeadURL = 'http://' + ISNULL(b.WebsiteUrl, dbo.udf_CRM_GetEnvironmentVariable('DefaultCRMUrl')) + '/LeadDetail/' + CONVERT(NVARCHAR, IdLead)
	FROM #FlaggedLeads a
	LEFT JOIN dbo.Configuration_AccountGroupCRMUrlAssociation b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
		----------------------------------------------------------
		-- Send Notification to Previous Agent
		----------------------------------------------------------
		;

	WITH #AgentPreviousEmails
	AS (
		SELECT DISTINCT AgentEmailPrevious
			,IdEmailTemplateAgentPrevious
		FROM #FlaggedLeads
		WHERE ISNULL(AgentEmailPrevious, '') <> ''
			AND IdEmailTemplateAgentPrevious > 0
		)
	INSERT INTO dbo.Queue_Email (
		FromAddress
		,ReplyToAddress
		,ToAddress
		,CCAddress
		,BCCAddress
		,[Subject]
		,Body
		,Headers
		,Attachments
		,DateCreated
		,IdSMTPConfig
		,IdCampaignEmail
		)
	SELECT FromAddress = ISNULL(NULLIF(b.DefaultFrom, ''), 'crm@gabriels.net')
		,ReplyToAddress = ''
		,ToAddress = a.AgentEmailPrevious
		,CCAddress = ISNULL(b.DefaultCC, '')
		,BCCAddress = ISNULL(b.DefaultBCC, '')
		,[Subject] = b.[Subject]
		,Body = b.Body + N'<br/>' + (
			SELECT N'<br/>' + LeadURL
			FROM #FlaggedLeads
			WHERE AgentEmailPrevious = a.AgentEmailPrevious
				AND IdEmailTemplateAgentPrevious = a.IdEmailTemplateAgentPrevious
			FOR XML PATH('')
				,TYPE
			).value('.[1]', 'NVARCHAR(MAX)')
		,Headers = ''
		,Attachments = ''
		,DateCreated = GETDATE()
		,IdSMTPConfig = dbo.udf_CRM_GetEnvironmentVariable('NotificationIdSMTPConfig')
		,IdCampaignEmail = 0
	FROM #AgentPreviousEmails a
	INNER JOIN dbo.EmailTemplate b ON a.IdEmailTemplateAgentPrevious = b.IdEmailTemplate
		----------------------------------------------------------
		-- Send Notification to Reassigned Agent
		----------------------------------------------------------
		;

	WITH #AgentReassignEmails
	AS (
		SELECT DISTINCT AgentEmailReassign
			,IdEmailTemplateAgentReassign
		FROM #FlaggedLeads
		WHERE ISNULL(AgentEmailReassign, '') <> ''
			AND IdEmailTemplateAgentReassign > 0
		)
	INSERT INTO dbo.Queue_Email (
		FromAddress
		,ReplyToAddress
		,ToAddress
		,CCAddress
		,BCCAddress
		,[Subject]
		,Body
		,Headers
		,Attachments
		,DateCreated
		,IdSMTPConfig
		,IdCampaignEmail
		)
	SELECT FromAddress = ISNULL(NULLIF(b.DefaultFrom, ''), 'crm@gabriels.net')
		,ReplyToAddress = ''
		,ToAddress = a.AgentEmailReassign
		,CCAddress = ISNULL(b.DefaultCC, '')
		,BCCAddress = ISNULL(b.DefaultBCC, '')
		,[Subject] = b.[Subject]
		,Body = b.Body + N'<br/>' + (
			SELECT N'<br/>' + LeadURL
			FROM #FlaggedLeads
			WHERE AgentEmailReassign = a.AgentEmailReassign
				AND IdEmailTemplateAgentReassign = a.IdEmailTemplateAgentReassign
			FOR XML PATH('')
				,TYPE
			).value('.[1]', 'NVARCHAR(MAX)')
		,Headers = ''
		,Attachments = ''
		,DateCreated = GETDATE()
		,IdSMTPConfig = dbo.udf_CRM_GetEnvironmentVariable('NotificationIdSMTPConfig')
		,IdCampaignEmail = 0
	FROM #AgentReassignEmails a
	INNER JOIN dbo.EmailTemplate b ON a.IdEmailTemplateAgentReassign = b.IdEmailTemplate

	----------------------------------------------------------
	-- Push Leads to Routing Queue
	----------------------------------------------------------
	SET @SQLQueryRouteLeads = STUFF((
				SELECT NCHAR(10) + N'EXEC usp_Utility_StartLeadRouting ' + CONVERT(NVARCHAR, IdLead) + N';'
				FROM #FlaggedLeads
				WHERE FlagRouteLead = 1
				FOR XML PATH('')
					,TYPE
				).value('.[1]', 'NVARCHAR(MAX)'), 1, 1, '')

	EXEC dbo.sp_executesql @SQLQueryRouteLeads

	----------------------------------------------------------
	-- Reassign Leads
	----------------------------------------------------------
	SET @SQLQueryReassignLeads = STUFF((
				SELECT NCHAR(10) + N'EXEC usp_CRM_ReassignLead' + NCHAR(10) + N'@IdLead = ' + CONVERT(NVARCHAR, IdLead) + ',' + NCHAR(10) + N'@IdAgent = ''' + IdAgentReassign + N''',' + NCHAR(10) + N'@Comments = ''Agent is reassigned by the Lead Compliance process'';' + NCHAR(10)
				FROM #FlaggedLeads
				WHERE ISNULL(IdAgentReassign, '') <> ''
				FOR XML PATH('')
					,TYPE
				).value('.[1]', 'NVARCHAR(MAX)'), 1, 1, '')

	EXEC dbo.sp_executesql @SQLQueryReassignLeads

	----------------------------------------------------------
	-- Log Compliance Activity
	----------------------------------------------------------
	INSERT INTO dbo.Log_LeadCompliance (
		LogDateTime
		,IdLead
		,IdLeadComplianceRule
		,IdAgentPrevious
		,IdAgentReassign
		)
	SELECT LogDateTime = GETDATE()
		,IdLead
		,IdLeadComplianceRule
		,IdAgentPrevious
		,IdAgentReassign
	FROM #FlaggedLeads
		------------------------------------------------------------
		---- Return Non-Compliant Leads
		------------------------------------------------------------
		--SELECT *
		--FROM #FlaggedLeads
		--ORDER BY IdLeadComplianceRule, IdLead
END
GO

GRANT EXEC
	ON [dbo].usp_Process_LeadCompliance
	TO [crm]