DECLARE @IdTeam INT = NULL

SELECT @IdTeam = IdTeam
FROM Team
WHERE IdAccountGroup = 526
	AND [Name] = 'The Austad Team'

IF @IdTeam IS NOT NULL
BEGIN
	DELETE
	FROM Team
	WHERE IdTeam = @IdTeam

	DELETE
	FROM TeamAgentAssociation
	WHERE IdTeam = @IdTeam
END

SELECT @IdTeam = IdTeam
FROM Team
WHERE IdAccountGroup = 526
	AND [Name] = 'Anders Austad Team'

IF @IdTeam IS NOT NULL
BEGIN
	DELETE
	FROM Team
	WHERE IdTeam = @IdTeam

	DELETE
	FROM TeamAgentAssociation
	WHERE IdTeam = @IdTeam
END

INSERT INTO Team (
	IdAccount
	,IdAccountGroup
	,Name
	,DateCreated
	,Active
	)
SELECT 537
	,526
	,'Anders Austad Team'
	,GETDATE()
	,'Y'

SET @IdTeam = SCOPE_IDENTITY()

INSERT INTO TeamAgentAssociation (
	IdTeam
	,IdAgent
	,IsTeamLeader
	)
SELECT @IdTeam
	,IdRecord
	,1
FROM AppUser
WHERE Email = 'caustad@elliman.com'

UNION

SELECT @IdTeam
	,IdRecord
	,1
FROM AppUser
WHERE Email = 'sanders@elliman.com'

UNION

SELECT @IdTeam
	,IdRecord
	,0
FROM AppUser
WHERE Email = 'lauren.nichols@elliman.com'

UNION

SELECT @IdTeam
	,IdRecord
	,0
FROM AppUser
WHERE Email = 'andrew.hatch@elliman.com'

UNION

SELECT @IdTeam
	,IdRecord
	,0
FROM AppUser
WHERE Email = 'emily.margolin@elliman.com'

UNION

SELECT @IdTeam
	,IdRecord
	,0
FROM AppUser
WHERE Email = 'jill.ji@elliman.com'

UNION

SELECT @IdTeam
	,IdRecord
	,0
FROM AppUser
WHERE Email = 'andrew.fishkind@elliman.com'
GO
