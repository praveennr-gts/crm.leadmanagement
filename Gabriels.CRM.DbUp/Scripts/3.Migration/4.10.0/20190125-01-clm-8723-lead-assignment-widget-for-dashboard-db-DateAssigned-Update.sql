DECLARE @LeadAssignDetails TABLE (
	IdLead INT
	,logdate DATETIME
	)

INSERT INTO @LeadAssignDetails (
	IdLead
	,logdate
	)
SELECT IdLead
	,max(DateCreated) AS 'logdate'
FROM LeadActivity WITH (NOLOCK)
WHERE ActivityType = 1
GROUP BY IdLead

UPDATE a
SET a.DateAssigned = b.logdate
FROM Lead a
INNER JOIN @LeadAssignDetails b ON a.IdLead = b.IdLead