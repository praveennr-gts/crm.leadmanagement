IF NOT EXISTS (
		SELECT TOP 1 1
		FROM LeadType
		WHERE [Name] = 'Golf'
		)
BEGIN
	INSERT INTO LeadType (
		IdLeadType
		,[Name]
		,[Description]
		,[Key]
		)
	SELECT 4608
		,'Golf'
		,'Golf'
		,'golf'
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_LeadTypes
		WHERE IdWebsite = 0
			AND [Name] = 'Golf'
		)
BEGIN
	INSERT INTO Configuration_Website_LeadTypes (
		IdWebsite
		,IdLeadType
		,[Name]
		,[Enabled]
		)
	SELECT 0
		,4608
		,'Golf'
		,1
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_LeadTypes
		WHERE [Key] = 'golf'
		)
BEGIN
	INSERT INTO Configuration_LeadTypes (
		IdLeadType
		,[Key]
		)
	SELECT 4608
		,'golf'
END
GO
