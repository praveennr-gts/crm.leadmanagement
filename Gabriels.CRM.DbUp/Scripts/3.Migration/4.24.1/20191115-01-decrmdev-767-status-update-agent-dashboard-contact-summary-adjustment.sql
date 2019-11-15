UPDATE Configuration_ContactStatus
SET IsCommon = 0
WHERE IdWebsite = 526
	AND [Name] IN (
		'Closed'
		,'Network'
		,'Business'
		,'Hold'
		)

DELETE CA
FROM Configuration_ContactStatus_AppUser CA
INNER JOIN AppUser A ON CA.IdAppUser = A.IdAppUser
WHERE A.Active = 'N'

DELETE CA
FROM AppUser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON ACR.IdAppUserContext = AC.IdAppUserContext
INNER JOIN Roles R ON R.IdRole = ACR.IdRole
INNER JOIN Configuration_ContactStatus C ON C.IdWebsite = 526
	AND C.[Name] IN (
		'ASSIGNED TO BROKER'
		,'Attempted to Contact'
		,'Bogus'
		,'Cold'
		,'CORPORATE INQUIRY'
		,'Dead'
		,'DEFAULT – PENDING ACTION'
		,'DO NOT CONTACT (NO CALL LIST)'
		,'Engaged'
		,'Hot'
		,'INCUBATE – LONG TERM'
		,'LISTING OPPORTUNITY'
		,'New'
		,'NON-REFERABLE (INELIGIBLE)'
		,'UNASSIGNED'
		,'Unsubscribed'
		,'Warm'
		)
INNER JOIN Configuration_ContactStatus_AppUser CA ON A.IdAppUser = CA.IdAppUser
	AND C.IdContactStatus = CA.IdContactStatus
WHERE A.IdAccountGroup = 526
	AND R.RoleName IN (
		'Default Agent'
		,'AQ Print - Approval Person'
		)

INSERT INTO Configuration_ContactStatus_AppUser (
	IdAppUser
	,IdContactStatus
	)
SELECT A.IdAppUser
	,C.IdContactStatus
FROM AppUser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON ACR.IdAppUserContext = AC.IdAppUserContext
INNER JOIN Roles R ON R.IdRole = ACR.IdRole
INNER JOIN Configuration_ContactStatus C ON C.IdWebsite = 526
	AND C.[Name] IN (
		'New'
		,'Engaged'
		,'Hot'
		,'Warm'
		,'Cold'
		,'Closed'
		,'Dead'
		,'Network'
		,'Business'
		,'Hold'
		)
LEFT JOIN Configuration_ContactStatus_AppUser CA ON A.IdAppUser = CA.IdAppUser
	AND C.IdContactStatus = CA.IdContactStatus
WHERE A.IdAccountGroup = 526
	AND A.Active = 'Y'
	AND R.RoleName = 'Default Agent'
	AND CA.IdAppUser IS NULL

INSERT INTO Configuration_ContactStatus_AppUser (
	IdAppUser
	,IdContactStatus
	)
SELECT A.IdAppUser
	,C.IdContactStatus
FROM AppUser A
INNER JOIN AppUser_Contexts AC ON A.IdAppUser = AC.IdAppUser
INNER JOIN AppUser_Context_Roles ACR ON ACR.IdAppUserContext = AC.IdAppUserContext
INNER JOIN Roles R ON R.IdRole = ACR.IdRole
INNER JOIN Configuration_ContactStatus C ON C.IdWebsite = 526
	AND C.[Name] IN (
		'ASSIGNED TO BROKER'
		,'Attempted to Contact'
		,'Bogus'
		,'Cold'
		,'CORPORATE INQUIRY'
		,'Dead'
		,'DEFAULT – PENDING ACTION'
		,'DO NOT CONTACT (NO CALL LIST)'
		,'Engaged'
		,'Hot'
		,'INCUBATE – LONG TERM'
		,'LISTING OPPORTUNITY'
		,'New'
		,'NON-REFERABLE (INELIGIBLE)'
		,'UNASSIGNED'
		,'Unsubscribed'
		,'Warm'
		)
LEFT JOIN Configuration_ContactStatus_AppUser CA ON A.IdAppUser = CA.IdAppUser
	AND C.IdContactStatus = CA.IdContactStatus
WHERE A.IdAccountGroup = 526
	AND A.Active = 'Y'
	AND R.RoleName IN (
		'City Realty Consultant'
		,'City Realty Manager'
		,'Clearing Center Consultant'
		,'Clearing Center Manager'
		,'Master Admin'
		)
	AND CA.IdContactStatus IS NULL
GO
