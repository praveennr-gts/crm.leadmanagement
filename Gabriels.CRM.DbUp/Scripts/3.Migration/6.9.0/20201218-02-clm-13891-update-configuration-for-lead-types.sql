IF (
		EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_Website_LeadTypes'
			)
		)
BEGIN
		;

	WITH CTEE
	AS (
		SELECT DISTINCT a.IdWebsite
			,b.AccountHierarchy
		FROM Configuration_WebsiteLeadTypes a
		INNER JOIN Cache_ParentAccounts b ON a.IdWebsite = b.IdWebsite
		INNER JOIN Configuration_WebsitePrimaryAccount c ON b.Idwebsite = c.IdWebsite
			AND b.IdAccount = c.IdAccountPrimary
		WHERE b.IdWebsite NOT IN (
				526
				,170
				,581
				,533
				,0
				)
		)
	UPDATE Configuration_Website_LeadTypes
	SET AccountHierarchy = b.AccountHierarchy
	FROM Configuration_Website_LeadTypes a
	INNER JOIN CTEE b ON a.IdWebsite = b.IdWebsite;

	WITH CTE
	AS (
		SELECT a.IdWebsite
			,MIN(b.AccountHierarchy) AS AccountHierarchy
		FROM Configuration_WebsiteLeadTypes a
		INNER JOIN Cache_ParentAccounts b ON a.IdWebsite = b.ClientIdWebsite
		WHERE b.IdWebsite IN (
				526
				,170
				,581
				,533
				)
		GROUP BY a.IdWebsite
		)
	UPDATE Configuration_Website_LeadTypes
	SET AccountHierarchy = b.AccountHierarchy
	FROM Configuration_Website_LeadTypes a
	INNER JOIN CTE b ON a.IdWebsite = b.IdWebsite
	WHERE a.AccountHierarchy IS NULL
		AND a.IdWebsite <> 0;

	WITH CTEEE
	AS (
		SELECT a.IdWebsite
			,MIN(b.AccountHierarchy) AS AccountHierarchy
		FROM Configuration_WebsiteLeadTypes a
		INNER JOIN Cache_ParentAccounts b ON a.IdWebsite = b.ClientIdWebsite
		WHERE a.AccountHierarchy IS NULL
		GROUP BY a.IdWebsite
		)
	UPDATE Configuration_Website_LeadTypes
	SET AccountHierarchy = b.AccountHierarchy
	FROM Configuration_Website_LeadTypes a
	INNER JOIN CTEEE b ON a.IdWebsite = b.IdWebsite
	WHERE a.AccountHierarchy IS NULL
		AND a.IdWebsite <> 0

	DECLARE @IdLeadtype INT

	SET @IdLeadtype = (
			SELECT IdLeadType
			FROM LeadType
			WHERE [key] = 'walk-in'
				AND [Name] = 'Walk-in'
			)

	UPDATE Configuration_LeadTypes
	SET [Key] = 'walkin'
	WHERE IdLeadtype = @IdLeadtype
END