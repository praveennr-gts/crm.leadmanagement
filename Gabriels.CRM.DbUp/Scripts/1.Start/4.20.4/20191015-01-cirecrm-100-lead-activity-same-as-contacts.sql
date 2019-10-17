DECLARE @IdActivity INT

SELECT @IdActivity = MAX(Activitytype)
FROM Configuration_LeadActivity

INSERT INTO Configuration_LeadActivity (
	IdWebsite
	,Activitytype
	,[Description]
	,AllowLogActivity
	)
SELECT A.IdWebsite
	,A.Activitytype
	,A.[Description]
	,A.AllowLogActivity
FROM (
	SELECT 170 IdWebsite
		,@IdActivity + 1 Activitytype
		,'Listing Alert Added' [Description]
		,'Y' AllowLogActivity
	
	UNION ALL
	
	SELECT 170
		,@IdActivity + 2
		,'Workflow Added'
		,'Y'
	) A
LEFT JOIN Configuration_LeadActivity C ON C.[Description] IN (
		'Listing Alert Added'
		,'Workflow Added'
		)
	AND A.IdWebsite = C.IdWebsite
WHERE C.IdWebsite IS NULL
GO
