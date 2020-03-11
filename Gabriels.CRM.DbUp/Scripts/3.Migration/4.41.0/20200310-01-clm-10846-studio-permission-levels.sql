UPDATE AF
SET AF.Features = dbo.fn_UpdateConfiguration(Features, 'allowBrokerAccessAgentContacts', 'false')
FROM Appuser A
INNER JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.Email IN (
		'connie.muireilly@elliman.com'
		,'shelby.hodgen@elliman.com'
		,'rose.donato@elliman.com'
		)
	AND A.Active = 'Y'
GO

INSERT INTO AppUser_Features (
	IdAppUser
	,Features
	)
SELECT A.IdAppUser
	,'{"allowBrokerAccessAgentContacts":false}'
FROM Appuser A
LEFT JOIN AppUser_Features AF ON A.IdAppUser = AF.IdAppUser
WHERE A.Email IN (
		'connie.muireilly@elliman.com'
		,'shelby.hodgen@elliman.com'
		,'rose.donato@elliman.com'
		)
	AND A.Active = 'Y'
	AND AF.IdAppUser IS NULL
GO