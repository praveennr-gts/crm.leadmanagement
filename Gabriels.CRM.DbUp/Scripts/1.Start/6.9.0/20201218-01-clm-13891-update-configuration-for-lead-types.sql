
IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_LeadTypes'
			)
		)
BEGIN
	CREATE TABLE Configuration_LeadTypes (
		IdLeadType INT
		, [Key] VARCHAR(300)
		)
	
	INSERT INTO Configuration_LeadTypes(IdLeadType, [Key])
	SELECT IdLeadType, [Key]
	FROM LeadType
	
END


IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_Website_LeadTypes'
			)
		)
BEGIN
	CREATE TABLE Configuration_Website_LeadTypes (
		IdWebsite INT
		,IdLeadType INT
		,[Name] VARCHAR(300)
		,[Enabled] BIT
		,AccountHierarchy NVARCHAR(300)
		)
	
	INSERT INTO Configuration_Website_LeadTypes(IdWebsite,IdLeadType,[Name],[Enabled],AccountHierarchy)
	SELECT IdWebsite,IdLeadType,[Name],1,NULL
	FROM Configuration_WebsiteLeadTypes

END

	




