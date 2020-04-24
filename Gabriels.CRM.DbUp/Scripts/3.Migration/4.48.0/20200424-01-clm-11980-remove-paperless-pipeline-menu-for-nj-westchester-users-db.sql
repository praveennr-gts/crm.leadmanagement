UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enablePaperlessPipeline', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 0

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enablePaperlessPipeline', 'true')
FROM Appuser A
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount IN (
		SELECT IdAccount
		FROM Cache_ParentAccounts
		WHERE IdWebsite = 170
		)
	AND A.Active = 'Y'
	AND AF.Features NOT LIKE '%enablePaperlessPipeline%'

INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT A.IdAppUser
	,'{"enablePaperlessPipeline":true}'
FROM Appuser A
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount IN (
		SELECT IdAccount
		FROM Cache_ParentAccounts
		WHERE IdWebsite = 170
		)
	AND A.Active = 'Y'
	AND AF.IdAppUser IS NULL