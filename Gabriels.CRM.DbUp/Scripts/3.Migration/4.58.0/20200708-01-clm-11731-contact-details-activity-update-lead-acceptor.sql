UPDATE LA
SET LA.IdAppUser = A.IdAppUser
FROM LeadActivity LA
INNER JOIN Contact C ON LA.IdContact = C.IdContact
INNER JOIN AppUser A ON LA.IdAgent = A.IdRecord
INNER JOIN ActivityType T ON LA.ActivityType = T.ActivityType
WHERE C.IdAccountGroup = 526
	AND C.Active = 1
	AND A.IdAccountGroup = 526
	AND A.Active = 'Y'
	AND ISNULL(LA.IdAppUser, '') = ''
	AND ISNULL(LA.IdAgent, '') <> ''
	AND T.[Description] = 'Lead Routing Completed - Agent Acknowledged'
GO
