IF NOT EXISTS (
		SELECT *
		FROM Configuration_ContactStatus
		WHERE IdContactStatus = 927
			AND IdWebsite = 526
		)
	INSERT INTO Configuration_ContactStatus (
		IdWebsite
		,IdContactStatus
		,Name
		,Description
		,IsCommon
		,[Key]
		)
	SELECT 526
		,927
		,'Duplicate'
		,'Duplicate'
		,0
		,'duplicate-927'
GO

INSERT INTO Configuration_ContactStatus_AppUser (
	IdContactStatus
	,IdAppUser
	)
SELECT 927
	,a.IdAppUser
FROM Roles r
INNER JOIN AppUser_Context_Roles acr ON r.IdRole = acr.IdRole
INNER JOIN AppUser_Contexts ac ON ac.IdAppUserContext = acr.IdAppUserContext
INNER JOIN AppUser a ON a.IdAppUser = ac.IdAppUser
LEFT JOIN Configuration_ContactStatus_AppUser cca ON cca.IdAppUser = a.IdAppUser
	AND cca.IdContactStatus = 927
WHERE r.IdWebsite = 526
	AND r.RoleName IN (
		'City Realty Consultant'
		,'City Realty Manager'
		,'Clearing Center Manager'
		,'Clearing Center Consultant'
		)
	AND a.Active = 'Y'
	AND cca.IdAppUser IS NULL