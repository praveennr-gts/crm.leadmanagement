UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMyRamseyPortal', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 0
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableMyRamseyPortal', 'true')
FROM Appuser A
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount = 82513
	AND A.Active = 'Y'
	AND AF.Features NOT LIKE '%enableMyRamseyPortal%'
GO

INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT A.IdAppUser
	,'{"enableMyRamseyPortal":true}'
FROM Appuser A
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount = 82513 
	AND A.Active = 'Y'
	AND AF.IdAppUser IS NULL
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableMyHobokenPortal', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 0
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableMyHobokenPortal', 'true')
FROM Appuser A
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount = 83663
	AND A.Active = 'Y'
	AND AF.Features NOT LIKE '%enableMyHobokenPortal%'
GO

INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT A.IdAppUser
	,'{"enableMyHobokenPortal":true}'
FROM Appuser A
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount = 83663 
	AND A.Active = 'Y'
	AND AF.IdAppUser IS NULL
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableNNJDashboard', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 0
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableNNJDashboard', 'true')
FROM Appuser A
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 607)
	AND A.Active = 'Y'
	AND AF.Features NOT LIKE '%enableNNJDashboard%'
GO

INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT A.IdAppUser
	,'{"enableNNJDashboard":true}'
FROM Appuser A
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 607)
	AND A.Active = 'Y'
	AND AF.IdAppUser IS NULL
GO

UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableWHVDashboard', 'false')
WHERE IdAccountGroup = 170
	AND IdAccount = 0
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableWHVDashboard', 'true')
FROM Appuser A
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 600)
	AND A.Active = 'Y'
	AND AF.Features NOT LIKE '%enableWHVDashboard%'
GO

INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT A.IdAppUser
	,'{"enableWHVDashboard":true}'
FROM Appuser A
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 170
	AND A.IdAccount IN (SELECT IdAccount FROM Cache_ParentAccounts where ClientIdWebSite = 600)
	AND A.Active = 'Y'
	AND AF.IdAppUser IS NULL
GO
