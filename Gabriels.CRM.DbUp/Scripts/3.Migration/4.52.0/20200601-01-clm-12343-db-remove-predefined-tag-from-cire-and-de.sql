UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePredefinedTags', 'true')

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePredefinedTags', 'false')
WHERE IdAccountGroup IN (
		170
		,526
		)
	AND IdAccount = 0

DELETE RP
FROM Roles R
INNER JOIN [Permissions] P ON P.[Key] IN (
		'manage-predefined-tag'
		,'send-eblast-behalf-multiple-agents'
		)
INNER JOIN RolePermissions RP ON R.IdRole = RP.IdRole
	AND RP.IdPermission = P.IdPermission
WHERE R.IdWebsite IN (
		526
		,170
		,600
		,607
		,617
		)

DELETE CT
FROM Configuration_Tags CT
LEFT JOIN ContactTag C ON CT.IdTag = C.IdTag
LEFT JOIN Contact M ON M.IdContact = C.IdContact
	AND M.Active = 1
INNER JOIN Cache_ParentAccounts CP ON CT.IdAccountGroup = CP.IdAccountGroup
	AND CP.IdAccount = CT.IdAccount
WHERE CP.IdWebsite IN (
		170
		,526
		)
	AND CT.IsPredefined = 1
	AND C.IdContact IS NULL

SELECT CT.IdTag
	,C.IdContact
INTO #ContactTag
FROM Configuration_Tags CT
INNER JOIN ContactTag C ON CT.IdTag = C.IdTag
INNER JOIN Contact M ON M.IdContact = C.IdContact
	AND M.Active = 1
INNER JOIN Cache_ParentAccounts CP ON CT.IdAccountGroup = CP.IdAccountGroup
	AND CP.IdAccount = CT.IdAccount
WHERE CP.IdWebsite IN (
		170
		,526
		)
	AND CT.IsPredefined = 1

UPDATE C
SET C.IsCompany = 1
	,C.IsPredefined = 0
FROM Configuration_Tags C
INNER JOIN #ContactTag CT ON C.IdTag = CT.IdTag

INSERT INTO ContactChangeLogs (
	IdContact
	,Action
	,IsProcessed
	,Source
	)
SELECT IdContact
	,'Update'
	,0
	,'Manual'
FROM #ContactTag
GO
