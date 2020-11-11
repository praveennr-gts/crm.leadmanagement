DECLARE @ActivityType INT

SELECT @ActivityType = MAX(Activitytype)
FROM Activitytype

INSERT INTO ActivityType (
	ActivityType
	,[Description]
	)
SELECT A.ActivityType
	,A.[Description]
FROM (
	SELECT @ActivityType + 1 ActivityType
		,'Call' [Description]
	
	UNION ALL
	
	SELECT @ActivityType + 2
		,'Email'
	
	UNION ALL
	
	SELECT @ActivityType + 3
		,'Event Scheduled'
	
	UNION ALL
	
	SELECT @ActivityType + 4
		,'In Person'
	
	UNION ALL
	
	SELECT @ActivityType + 5
		,'Left Message'
	
	UNION ALL
	
	SELECT @ActivityType + 6
		,'Social Media DM'
	
	UNION ALL
	
	SELECT @ActivityType + 7
		,'Text'
	UNION ALL
	SELECT @ActivityType + 8
		,'Attempted To Contact'
	) A
LEFT JOIN ActivityType B ON A.[Description] = B.[Description]
WHERE B.[Description] IS NULL

INSERT INTO Configuration_LeadActivity (
	IdWebsite
	,Activitytype
	,[Description]
	,AllowLogActivity
	,IsCompanyActivityType
	)
SELECT 526
	,A.ActivityType
	,A.[Description]
	,'Y'
	,1
FROM ActivityType A
LEFT JOIN Configuration_LeadActivity B ON A.Activitytype = B.Activitytype
	AND B.IdWebsite = 526
WHERE B.Activitytype IS NULL
	AND A.[Description] IN (
		'Call'
		,'Email'
		,'Event Scheduled'
		,'In Person'
		,'Left Message'
		,'Social Media DM'
		,'Text'
		,'Attempted To Contact'
		)

DECLARE @Tags TABLE (IdTag INT)

INSERT INTO Configuration_Tags (
	[Name]
	,IdAccountGroup
	,IdAccount
	,AccountHierarchy
	)
OUTPUT inserted.IdTag
INTO @Tags
SELECT A.[Name]
	,A.IdAccountGroup
	,A.IdAccount
	,A.AccountHierarchy
FROM (
	SELECT 'In Communication' [Name]
		,526 IdAccountGroup
		,1 IdAccount
		,'526/526/1' AccountHierarchy
	
	UNION ALL
	
	SELECT 'Attempted To Contact' [Name]
		,526 IdAccountGroup
		,1 IdAccount
		,'526/526/1' AccountHierarchy
	
	UNION ALL
	
	SELECT 'Met With Lead' [Name]
		,526 IdAccountGroup
		,1 IdAccount
		,'526/526/1' AccountHierarchy
	
	UNION ALL
	
	SELECT 'Appointment Set' [Name]
		,526 IdAccountGroup
		,1 IdAccount
		,'526/526/1' AccountHierarchy
	
	UNION ALL
	
	SELECT 'Actively Searching' [Name]
		,526 IdAccountGroup
		,1 IdAccount
		,'526/526/1' AccountHierarchy
	
	UNION ALL
	
	SELECT 'Submitting Offers' [Name]
		,526 IdAccountGroup
		,1 IdAccount
		,'526/526/1' AccountHierarchy
	
	UNION ALL
	
	SELECT 'Offer Accepted' [Name]
		,526 IdAccountGroup
		,1 IdAccount
		,'526/526/1' AccountHierarchy
	
	UNION ALL
	
	SELECT 'Exclusive Agreement Signed' [Name]
		,526 IdAccountGroup
		,1 IdAccount
		,'526/526/1' AccountHierarchy
	
	UNION ALL
	
	SELECT 'Under Contract' [Name]
		,526 IdAccountGroup
		,1 IdAccount
		,'526/526/1' AccountHierarchy
	
	UNION ALL
	
	SELECT 'Unresponsive' [Name]
		,526 IdAccountGroup
		,1 IdAccount
		,'526/526/1' AccountHierarchy
	
	UNION ALL
	
	SELECT 'Closed' [Name]
		,526 IdAccountGroup
		,1 IdAccount
		,'526/526/1' AccountHierarchy
	) A
LEFT JOIN Configuration_Tags B ON A.[Name] = B.[Name]
	AND A.AccountHierarchy = B.AccountHierarchy
WHERE B.IdTag IS NULL

UPDATE CT
SET CT.[Key] = dbo.fn_GenerateSlug(CT.[Name] + CAST(CT.IdTag AS VARCHAR(10)))
FROM Configuration_Tags CT
INNER JOIN @Tags T ON CT.IdTag = T.IdTag

DECLARE @Mapping TABLE (
	ActivityType VARCHAR(400)
	,Tag VARCHAR(400)
	)

INSERT INTO @Mapping
SELECT 'Email'
	,'In Communication'

UNION ALL

SELECT 'Text'
	,'In Communication'

UNION ALL

SELECT 'Call'
	,'In Communication'

UNION ALL

SELECT 'Left Message'
	,'Attempted To Contact'

UNION ALL

SELECT 'Social Media DM'
	,'In Communication'

UNION ALL

SELECT 'In Person'
	,'Met With Lead'

UNION ALL

SELECT 'Event Scheduled'
	,'Appointment Set'

UNION ALL

SELECT 'Attempted To Contact'
	,'Attempted To Contact'

UNION ALL

SELECT 'Appointment Set'
	,'Appointment Set'

UNION ALL

SELECT 'Actively Searching'
	,'Actively Searching'

UNION ALL

SELECT 'Submitting Offers'
	,'Submitting Offers'

UNION ALL

SELECT 'Offer Accepted'
	,'Offer Accepted'

UNION ALL

SELECT 'Exclusive Agreement Signed'
	,'Exclusive Agreement Signed'

UNION ALL

SELECT 'Under Contract'
	,'Under Contract'

UNION ALL

SELECT 'Closed'
	,'Closed'

UNION ALL

SELECT 'Unresponsive'
	,'Unresponsive'

INSERT INTO Configuration_ActivityLogTag_Mapping (
	IdWebsite
	,ActivityType
	,IdTag
	)
SELECT 526
	,CL.ActivityType
	,CT.IdTag
FROM @Mapping M
INNER JOIN Configuration_LeadActivity CL ON M.ActivityType = CL.[Description]
	AND CL.IdWebsite = 526
INNER JOIN Configuration_Tags CT ON CT.[Name] = M.Tag
	AND CT.AccountHierarchy = '526/526/1'
LEFT JOIN Configuration_ActivityLogTag_Mapping CA ON CA.ActivityType = CL.Activitytype
	AND CA.IdTag = CT.IdTag
WHERE CA.IdTag IS NULL
GO
