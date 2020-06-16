DECLARE @IdLeadType INT

SET @IdLeadType = (
		SELECT MAX(IdLeadType) + 1
		FROM LeadType
		)

IF NOT EXISTS (
		SELECT 1
		FROM leadtype
		WHERE Name = 'Out East'
		)
BEGIN
	INSERT INTO LeadType (
		[IdLeadType]
		,[Name]
		,[Description]
		,[Key]
		)
	SELECT @IdLeadType
		,'Out East'
		,'Out East'
		,'out-east'

	INSERT INTO Configuration_WebsiteLeadTypes (
		IdWebsite
		,IdLeadType
		,[Name]
		,[Key]
		,[Enabled]
		)
	SELECT 526
		,@IdLeadType
		,'Out East'
		,'out-east'
		,1
END