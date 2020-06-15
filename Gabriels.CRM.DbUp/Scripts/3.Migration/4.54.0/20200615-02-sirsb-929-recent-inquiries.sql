IF EXISTS (
		SELECT 1
		FROM Configuration_StopLeadIncoming
		WHERE IdWebsite = 412
		)
BEGIN
	UPDATE Configuration_StopLeadIncoming
	SET IdAccount = 3336
		,IdAccountgroup = 10
		,FromIdWebsite = 180
	WHERE IdWebsite = 412
END
ELSE
BEGIN
	INSERT INTO Configuration_StopLeadIncoming (
		IdWebsite
		,AllLeads
		,IdAccount
		,IdAccountGroup
		,FromIdWebsite
		,IdLeadType
		)
	SELECT 412
		,1
		,3336
		,10
		,180
		,NULL
END
GO
IF EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_StopLeadIncoming'
			AND COLUMN_NAME = 'PortfolioLeads'
		)
BEGIN

	IF EXISTS(SELECT 1 FROM Configuration_StopLeadIncoming WHERE IdWebsite = 412)
	BEGIN
	UPDATE Configuration_StopLeadIncoming
	SET PortfolioLeads = 1
	WHERE IdWebsite = 412
	END
	
END