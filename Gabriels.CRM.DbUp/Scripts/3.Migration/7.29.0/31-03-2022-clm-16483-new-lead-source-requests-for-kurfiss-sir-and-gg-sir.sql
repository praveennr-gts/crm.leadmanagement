IF NOT EXISTS (
		SELECT TOP 1 1 
		FROM LeadType
		WHERE NAME = 'SIR Website'
		)
BEGIN
	DECLARE @IdLeadType INT

	SELECT @IdLeadType = MAX(IdLeadType)
	FROM LeadType

	SET @IdLeadType = @IdLeadType + 1

	INSERT INTO LeadType (
		IdLeadType
		,[Name]
		,[Description]
		,[KEY]
		)
	SELECT @IdLeadType
		,'SIR Website'
		,'SIR Website'
		,'sir-website'

	INSERT INTO Configuration_LeadTypes (
		IdLeadType
		,[key]
		)
	SELECT @IdLeadType
		,'SIR Website'

	INSERT INTO Configuration_Website_LeadTypes (
		IdWebsite
		,IdLeadType
		,Name
		,Enabled
		,AccountHierarchy
		)
	SELECT 561
		,@IdLeadType
		,'SIR Website'
		,1
		,'10/10/11/2144/2190/83246'
	
	UNION ALL
	
	SELECT 616
		,@IdLeadType
		,'SIR Website'
		,1
		,'10/10/11/2144/2190/73'
	
	UNION ALL
	
	SELECT 0
		,@IdLeadType
		,'SIR Website'
		,1
		,NULL
END
GO

