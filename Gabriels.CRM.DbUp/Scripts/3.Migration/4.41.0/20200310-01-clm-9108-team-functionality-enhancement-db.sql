UPDATE Configuration_Feature
SET [Configuration] = dbo.fn_UpdateConfiguration([Configuration], 'enableViewTeamMembersListings', 'false')

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableViewTeamMembersListings', 'true')
FROM AppUser_Features AF
INNER JOIN AppUser A ON A.IdAppUser = AF.IdAppUser
INNER JOIN TeamAgentAssociation TA ON A.IdRecord = TA.IdAgent
INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup
	AND TA.IdTeam = T.IdTeam
WHERE A.Active = 'Y'
	AND T.Active = 'Y'
	AND TA.IsTeamLeader = 'Y'

INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT DISTINCT A.IdAppUser
	,'{"enableViewTeamMembersListings":true}'
FROM AppUser A
INNER JOIN TeamAgentAssociation TA ON A.IdRecord = TA.IdAgent
INNER JOIN Team T ON T.IdAccountGroup = A.IdAccountGroup
	AND TA.IdTeam = T.IdTeam
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.Active = 'Y'
	AND T.Active = 'Y'
	AND TA.IsTeamLeader = 'Y'
	AND AF.IdAppUser IS NULL

UPDATE AppUser_Features
SET Features = REPLACE(Features, '{,', '{')
WHERE Features LIKE '{,%'
GO
