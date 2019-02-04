DECLARE @LeadAssignDetails TABLE (
	Id INT Identity(1, 1)
	,IdLead INT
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

DECLARE @CNT INT = 0
	,@CNT1 INT = 3000
	,@Max INT

SELECT @Max = Count(*)
FROM @LeadAssignDetails

SET @Max = @Max + 3000

WHILE (@CNT1 <= @Max)
BEGIN
	UPDATE a
	SET a.DateAssigned = b.logdate
	FROM Lead a WITH (NOLOCK)
	INNER JOIN @LeadAssignDetails b ON a.IdLead = b.IdLead
		AND b.Id >= @CNT
		AND b.Id <= @CNT1

	SELECT @CNT1

	SET @CNT = @CNT + 3000
	SET @CNT1 = @CNT1 + 3000
END