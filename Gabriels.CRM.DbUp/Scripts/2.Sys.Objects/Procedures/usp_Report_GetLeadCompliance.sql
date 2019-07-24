SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Report_GetLeadCompliance') IS NOT NULL
	DROP PROCEDURE usp_Report_GetLeadCompliance
GO

CREATE PROCEDURE [dbo].[usp_Report_GetLeadCompliance] --10,1145,''
	@IdAccountGroup INT,
	@IdAccount INT,
	@IdUser INT
AS
BEGIN
	
	SELECT DISTINCT 
	'<a href="/LeadDetail/'+CONVERT(VARCHAR(20),ISNULL(c.IdLead,''))+'">'+ISNULL(d.Firstname+' '+d.LastName,'')+'</a>' AS LeadName,
	ce.Email AS LeadEmail, 
	E.AgentNameFirst+' '+E.AgentNameLast AS Agentname
	FROM
	Log_LeadCompliance A WITH(NOLOCK)
	INNER JOIN LeadActivity B WITH(NOLOCK)
	ON A.IdLead = B.IdLead
	INNER JOIN Lead C WITH(NOLOCK)
	ON B.IdLead = C.IdLead
	INNER JOIN Contact D WITH(NOLOCK)
	ON C.IdContact = D.IdContact
	LEFT JOIN ContactEmails ce
     ON D.IdContact=ce.IdContact and ce.[Primary] =1
	LEFT JOIN Cache_Agent E WITH(NOLOCK)
	ON E.IdAgent = D.IdAgent
	WHERE IdLeadComplianceRule = 11
	AND NOT EXISTS (SELECT *
					  FROM dbo.LeadActivity
					  WHERE IdLead = B.IdLead AND IdLeadActivity > B.IdLeadActivity)
	AND Comments like '%24 Hour Inactivity Compliance Rule Triggered.%'				  
	AND B.ActivityType = 1140
	AND D.IdAccountGroup = @IdAccountGroup
	AND D.IdAccount = @IdAccount
	
END	

GO

GRANT EXEC
	ON [dbo].usp_Report_GetLeadCompliance
	TO [crm]

