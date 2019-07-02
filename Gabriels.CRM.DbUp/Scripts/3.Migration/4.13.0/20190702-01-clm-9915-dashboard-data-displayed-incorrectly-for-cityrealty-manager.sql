IF (
		EXISTS (
			SELECT name
			FROM master.dbo.sysdatabases
			WHERE name = 'CRM_Dev'
			)
		)
BEGIN
UPDATE Appuser
SET IdRecord = '537-admin'
WHERE IdAppUser IN (
		1795
		,1796
		)
END