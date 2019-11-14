UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableAdminV4SSO', 'false')
WHERE IdAccountGroup = 526
GO

INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT A.IdAppUser
	,'{"enableAdminV4SSO":true}'
FROM AppUser A
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.Email = 'will.kwan@elliman.com'
	AND AF.IdAppUser IS NULL
GO
