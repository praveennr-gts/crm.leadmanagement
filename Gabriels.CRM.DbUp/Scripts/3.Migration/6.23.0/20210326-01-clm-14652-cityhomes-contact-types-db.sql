IF NOT EXISTS (
		SELECT 1
		FROM Configuration_Website_ContactTypes
		WHERE IdWebsite = 618
		)
BEGIN
	INSERT INTO Configuration_Website_ContactTypes (
		IdWebsite
		,IdContactType
		,[Name]
		,[Enabled]
		)
	SELECT 618
		,IdContactType
		,Name
		,0
	FROM Configuration_Website_ContactTypes
	WHERE Idwebsite = 0
		AND name NOT IN (
			'Residential Buyer'
			,'Commercial Buyer'
			,'Renter'
			,'Seller'
			,'Landlord'
			,'Agent/Broker'
			,'Services'
			,'Other'
			)
	
	UNION
	
	SELECT 618
		,IdContactType
		,Name
		,1
	FROM Configuration_Website_ContactTypes
	WHERE Idwebsite = 0
		AND name IN (
			'Residential Buyer'
			,'Commercial Buyer'
			,'Renter'
			,'Seller'
			,'Landlord'
			,'Agent/Broker'
			,'Services'
			,'Other'
			)
END
GO

DECLARE @IdContactType INT
	

SET @IdContactType = (
		SELECT IdContactType
		FROM Contact_ContactTypes
		WHERE Name = 'Agent/Broker'
		)

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_Website_ContactTypes
		WHERE IdWebsite = 618
			AND IdContactType = @IdContactType
		)
BEGIN
	INSERT INTO Configuration_Website_ContactTypes (
		IdWebsite
		,IdContactType
		,[Name]
		,[Enabled]
		)
	SELECT 618
		,@IdContactType
		,'Agent/Broker'
		,1
	
END
GO

DECLARE @IdContactType1 INT
	,@NewContactType INT

SET @IdContactType1 = (
		SELECT IdContactType
		FROM Contact_ContactTypes
		WHERE Name = 'Services'
		)

IF (ISNULL(@IdContactType1, '') = '')
BEGIN
	INSERT INTO Contact_ContactTypes (
		[Name]
		,[LeadType]
		,[Key]
		)
	SELECT 'Services'
		,NULL
		,'services'

	SET @NewContactType = SCOPE_IDENTITY()

	IF NOT EXISTS (
			SELECT 1
			FROM Configuration_Website_ContactTypes
			WHERE IdWebsite = 618
				AND IdContactType = @NewContactType
			)
	BEGIN
		INSERT INTO Configuration_Website_ContactTypes (
			IdWebsite
			,IdContactType
			,Name
			,Enabled
			)
		SELECT 618
			,@NewContactType
			,'Services'
			,1
	END
END