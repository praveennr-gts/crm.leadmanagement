UPDATE FP
SET FP.IdAccount = CA.IdAccount
	,FP.AccountHierarchy = CA.AccountHierarchy
FROM File_Public FP
INNER JOIN Cache_Agent CA ON FP.IdAccountGroup = CA.IdAccountGroup
	AND FP.IdAgent = CA.IdAgent
WHERE FP.IdAccountGroup = 526
	AND FP.Active = 'Y'
	AND FP.IdAccount = 537
	AND ISNULL(FP.IdAgent, '') <> ''

UPDATE File_Public
SET IdAccount = 1
	,AccountHierarchy = '526/526/1'
WHERE IdAccountGroup = 526
	AND IdAccount = 537
	AND ISNULL(IdAgent, '') = ''
	AND Active = 'Y'
GO
