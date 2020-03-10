DELETE TA
FROM TeamAgentAssociation TA
INNER JOIN Appuser A ON TA.IdAgent = A.IdRecord
INNER JOIN Team T ON T.IdAccountGroup = 526
	AND T.[Name] = 'The David Rosen Team'
	AND T.Active = 'Y'
	AND T.IdTeam = TA.IdTeam
WHERE A.Email = 'jacob.wood@elliman.com'
GO
