INSERT INTO Configuration_EmailProcessStatus (
	IdEmailProcessStatus
	,[Name]
	)
SELECT A.IdEmailProcessStatus
	,A.[Name]
FROM (
	SELECT - 20 IdEmailProcessStatus
		,'Cancelled' [Name]
	
	UNION ALL
	
	SELECT 6 IdEmailProcessStatus
		,'PartiallySent' [Name]
	) A
LEFT JOIN Configuration_EmailProcessStatus B ON A.IdEmailProcessStatus = B.IdEmailProcessStatus
WHERE B.IdEmailProcessStatus IS NULL
GO
