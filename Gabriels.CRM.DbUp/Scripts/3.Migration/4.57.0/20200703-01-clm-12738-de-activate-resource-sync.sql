UPDATE C
SET C.Features = dbo.fn_UpdateConfiguration([Features], 'enableSyncWithResource', 'true')
FROM ResourceSyncUser_CLM_12738 A
INNER JOIN AppUser B ON A.Email = B.Email
INNER JOIN AppUser_Features C ON B.IdAppUser = c.IdAppUser
WHERE B.IdAccountGroup = 526
	AND B.Active = 'Y'
GO

INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT B.IdAppUser
	,'{"enableSyncWithResource":true}'
FROM ResourceSyncUser_CLM_12738 A
INNER JOIN AppUser B ON A.Email = B.Email
LEFT JOIN AppUser_Features C ON B.IdAppUser = c.IdAppUser
WHERE C.IdAppUser IS NULL
	AND B.IdAccountGroup = 526
	AND B.Active = 'Y'
GO

IF OBJECT_ID(N'ResourceSyncUser_CLM_12738', N'U') IS NOT NULL
BEGIN
	DROP TABLE ResourceSyncUser_CLM_12738
END
GO