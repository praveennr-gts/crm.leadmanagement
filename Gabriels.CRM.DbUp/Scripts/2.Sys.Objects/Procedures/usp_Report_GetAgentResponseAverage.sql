SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Report_GetAgentResponseAverage] 
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdAppUserContext INT,
	@StartDate DATETIME,
	@EndDate DATETIME
AS
BEGIN
	SET NOCOUNT ON;

	IF @StartDate = @EndDate
		BEGIN
			SET @EndDate = DATEADD(D, 1, @StartDate)
		END


	--Get All Leads
	SELECT
		b.IdAccountGroup,
		a.IdWebsite,
		b.IdAccount,
		a.IdLead,
		b.IdContact
	INTO #Leads
	FROM Lead a WITH (NOLOCK)
		INNER JOIN Contact b WITH (NOLOCK)
			ON a.IdContact = b.IdContact
	WHERE b.IdAccountGroup = @IdAccountGroup
		AND (b.IdAccount = @IdAccount OR @IdAccount = 0 )
		AND EXISTS (SELECT 1 FROM LeadActivity WHERE ActivityType = 1 AND IdLead = a.IdLead)
		AND EXISTS (SELECT 1 FROM LeadActivity WHERE ActivityType IN (10, 20, 30) AND IdLead = a.IdLead)
		AND b.DateCreated >= @StartDate
		AND b.DateCreated < @EndDate


	--Get Final Assignment Before First Lead Reponse
	SELECT
		a.IdLead,
		IdLeadActivity = MAX(b.IdLeadActivity)
	INTO #LeadsAssignments
	FROM #Leads a
		INNER JOIN LeadActivity b WITH (NOLOCK)
			ON a.IdLead = b.IdLead
	WHERE b.ActivityType = 1											--Lead Assignment
		AND ISNULL(b.IdAgent,'') NOT IN ('','-1')
		AND NOT EXISTS(SELECT 1
					   FROM LeadActivity WITH (NOLOCK)
					   WHERE ActivityType IN (10, 20, 30)				--Email Sent, Called, Note Added
							AND IdLead = a.IdLead
							AND DateCreated < b.DateCreated) 
	GROUP BY a.IdLead
	
	
	--Get First Lead Response
	SELECT
		a.IdLead,
		IdLeadActivity	 = MIN(b.IdLeadActivity)
	INTO #LeadsFirstReponses
	FROM #Leads a
		INNER JOIN LeadActivity b WITH (NOLOCK)
			ON a.IdLead = b.IdLead
	WHERE b.ActivityType IN (10, 20, 30)								--Email Sent, Called, Note Added
	GROUP BY a.IdLead


	--Get Lead Summary
	SELECT
		a.IdLead,
		c.IdAgent,
		AssignDate		= c.DateCreated,
		Activity		= f.[Description],
		ResponseDate	= e.DateCreated
	INTO #LeadSummary
	FROM #Leads a
		INNER JOIN #LeadsAssignments b
			ON a.IdLead = b.IdLead
		INNER JOIN LeadActivity c WITH (NOLOCK)
			ON b.IdLeadActivity = c.IdLeadActivity
		INNER JOIN #LeadsFirstReponses d
			ON a.IdLead = d.IdLead
		INNER JOIN LeadActivity e WITH (NOLOCK)
			ON d.IdLeadActivity = e.IdLeadActivity
		INNER JOIN ActivityType f WITH (NOLOCK)
			ON e.ActivityType = f.ActivityType


	--Get Agent Activity
	SELECT
		IdAgent,
		Activity,
		Num = SUM(1)
	INTO #AgentActivities
	FROM #LeadSummary
	GROUP BY IdAgent, Activity


	--Get Average Response Times
	SELECT
		IdAgent				= a.IdAgent,
		AgentName			= LTRIM(RTRIM(ISNULL(b.AgentNameFirst,'') + ISNULL(' ' + b.AgentNameLast,''))),
		TotalLeads			= SUM(1),
		AvgResponseTime		= AVG(DATEDIFF(MINUTE,a.AssignDate,a.ResponseDate))
	INTO #ResponseTimes
	FROM #LeadSummary a
		LEFT JOIN (	SELECT DISTINCT IdAgent, AgentNameFirst, AgentNameLast
					FROM dbo.Cache_Agent WITH (NOLOCK) ) b									--Temporary for Demo:
			ON a.IdAgent = b.IdAgent											--Replace with IdAccountGroup, IdWebsite, IdAgent later
	GROUP BY a.IdAgent, b.AgentNameFirst, b.AgentNameLast
	ORDER BY a.IdAgent, b.AgentNameFirst, b.AgentNameLast
	

	--Return Report
	SELECT
		[Agent Name]			= AgentName,
		[Total Leads]			= TotalLeads,
		[Average Reponse Time]	= CASE WHEN (AvgResponseTime/1440) = 1 THEN '1 Day ' ELSE '' END
									+ CASE WHEN (AvgResponseTime/1440) > 1 THEN CONVERT(VARCHAR,(AvgResponseTime/1440)) + ' Days ' ELSE '' END
									+ CASE WHEN ((AvgResponseTime%1440)/60) = 1 THEN '1 Hour ' ELSE '' END
									+ CASE WHEN ((AvgResponseTime%1440)/60) > 1 THEN CONVERT(VARCHAR,((AvgResponseTime%1440)/60)) + ' Hours ' ELSE '' END
									+ CASE WHEN ((AvgResponseTime%1440)%60) = 1 THEN '1 Minute' ELSE '' END
									+ CASE WHEN ((AvgResponseTime%1440)%60) > 1 THEN CONVERT(VARCHAR,((AvgResponseTime%1440)%60)) + ' Minutes' ELSE '' END,
		[Activities]			= STUFF((SELECT ', ' + Activity + ' - ' + CONVERT(VARCHAR,Num)
										 FROM #AgentActivities
										 WHERE IdAgent = a.IdAgent
										 ORDER BY Activity
										 FOR XML PATH('')), 1, 2, '')
	FROM #ResponseTimes a
	ORDER BY AgentName


	SET NOCOUNT OFF;
END
GO

GRANT EXEC
	ON [dbo].usp_Report_GetAgentResponseAverage
	TO [crm]


