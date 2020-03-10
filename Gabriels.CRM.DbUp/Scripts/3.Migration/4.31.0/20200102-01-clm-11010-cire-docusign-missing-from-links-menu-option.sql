UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableDocuSignSSO', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 0
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableDocuSignSSO', 'true')
FROM Appuser A
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount IN (
		78264
		,141
		,170
		,78266
		,78267
		,78269
		,83746
		,83758
		,83734
		,83735
		,83592
		,83595
		,83612
		,83877
		)
	AND A.Active = 'Y'
GO

UPDATE AF
SET AF.Features = REPLACE(AF.Features, '{,', '{')
FROM Appuser A
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount IN (
		78264
		,141
		,170
		,78266
		,78267
		,78269
		,83746
		,83758
		,83734
		,83735
		,83592
		,83595
		,83612
		,83877
		)
	AND A.Active = 'Y'
GO

INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT A.IdAppUser
	,'{"enableDocuSignSSO":true}'
FROM Appuser A
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount IN (
		78264
		,141
		,170
		,78266
		,78267
		,78269
		,83746
		,83758
		,83734
		,83735
		,83592
		,83595
		,83612
		,83877
		)
	AND A.Active = 'Y'
	AND AF.IdAppUser IS NULL
GO
