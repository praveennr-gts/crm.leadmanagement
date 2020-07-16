UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableListingDocumentsSharing', 'false')
WHERE IdAccountGroup = 526
GO

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableListingDocumentsSharing', 'true')
FROM Appuser A
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 526
	AND A.Active = 'Y'
GO	

INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT A.IdAppUser
	,'{"enableListingDocumentsSharing":true}'
FROM Appuser A
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.IdAccountGroup = 526
	AND A.Active = 'Y'
	AND AF.IdAppUser IS NULL
	
	