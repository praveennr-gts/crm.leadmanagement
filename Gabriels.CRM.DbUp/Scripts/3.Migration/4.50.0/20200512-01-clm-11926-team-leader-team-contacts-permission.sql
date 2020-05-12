SELECT DISTINCT c.IdAppUser
INTO #DETeamLeaders
FROM Team a
INNER JOIN TeamAgentAssociation b ON a.IdTeam = b.IdTeam
INNER JOIN Appuser c ON b.IdAgent = c.IdRecord
WHERE a.IdAccountGroup = 526
	AND a.active = 'Y'
	AND b.IsTeamLeader = 'Y'
	AND a.Idteam <> 'df181109112152670430'
	

INSERT INTO AppUser_Features
SELECT a.IdAppuser
	,'{"enableTeamLeadToViewTeamContacts":true}'
FROM #DETeamLeaders a
LEFT JOIN AppUser_Features b ON a.IdAppUser = b.IdAppUser
WHERE b.IdAppUser IS NULL

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableTeamLeadToViewTeamContacts', 'true')
FROM #DETeamLeaders A
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE AF.Features LIKE '%enableTeamLeadToViewTeamContacts%'

UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(AF.Features, 'enableTeamLeadToViewTeamContacts', 'true')
FROM #DETeamLeaders A
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE AF.Features NOT LIKE '%enableTeamLeadToViewTeamContacts%'


