IF OBJECT_ID('Configuration_EmailTemplates') IS NULL
BEGIN
	CREATE TABLE Configuration_EmailTemplates (
		IdWebsite INT NOT NULL
		,IdEmailTemplateType INT NOT NULL
		,ShowDefaultTemplates BIT
		,ShowDefaultTemplatesForAgents BIT
		)

	ALTER TABLE Configuration_EmailTemplates ADD CONSTRAINT PK_Configuration_EmailTemplates PRIMARY KEY (
		IdWebsite
		,IdEmailTemplateType
		)
END
GO

INSERT INTO Configuration_EmailTemplates (
	IdWebsite
	,IdEmailTemplateType
	,ShowDefaultTemplates
	,ShowDefaultTemplatesForAgents
	)
SELECT A.IdWebsite
	,A.IdEmailTemplateType
	,A.ShowDefaultTemplates
	,A.ShowDefaultTemplatesForAgents
FROM (
	SELECT 0 IdWebsite
		,10 IdEmailTemplateType
		,1 ShowDefaultTemplates
		,1 ShowDefaultTemplatesForAgents
	
	UNION ALL
	
	SELECT 533
		,10
		,0
		,0
	
	UNION ALL
	
	SELECT 562
		,10
		,0
		,0
	
	UNION ALL
	
	SELECT 558
		,10
		,0
		,0
	
	UNION ALL
	
	SELECT 279
		,10
		,0
		,0
	
	UNION ALL
	
	SELECT 529
		,10
		,0
		,0
	
	UNION ALL
	
	SELECT 561
		,10
		,0
		,0
	
	UNION ALL
	
	SELECT 470
		,10
		,0
		,0
		
	UNION ALL
	
	SELECT 526
		,10
		,1
		,0
	) A
LEFT JOIN Configuration_EmailTemplates B ON A.IdWebsite = B.IdWebsite
	AND A.IdEmailTemplateType = B.IdEmailTemplateType
WHERE B.IdWebsite IS NULL
GO
