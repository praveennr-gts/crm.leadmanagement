UPDATE C
SET C.IdWebsite = CA.IdWebsite
FROM Configuration_UnsubscribedEmails C
INNER JOIN Cache_Agent CA ON C.IdAgent = CA.IdAgent
	AND C.IdWebsite != CA.IdWebsite
INNER JOIN Cache_ParentAccounts CP ON C.IdWebsite = CP.IdWebsite
	AND CA.IdAccountGroup = CP.IdAccountGroup
	AND CA.IdAccount = CP.IdAccount
	AND CP.IdWebsite != CP.ClientIdWebSite

UPDATE Report_Configuration
SET Active = 'N'
WHERE IdAccountGroup = 0
	AND IdAccount = 0
	AND ReportName = 'Agent Unsubscription Report'

UPDATE Report_Configuration
SET AllowAgentAccess = 'Y'
	,StoredProcedureParams = 'IdAgent,StartDate,EndDate'
WHERE IdAccountGroup = 0
	AND IdAccount = 0
	AND ReportName = 'Unsubscription Report'
GO
