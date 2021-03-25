IF NOT EXISTS (
		SELECT 1
		FROM Contact_ContactTypes
		WHERE [Name] = 'Services'
		)
BEGIN
	INSERT INTO Contact_ContactTypes (
		[Name]
		,[LeadType]
		,[Key]
		)
	SELECT 'Services'
		,NULL
		,'services'
END
GO

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_Website_ContactTypes
		WHERE idwebsite = 618
		)
BEGIN
	CREATE TABLE #TEMP (
		Id INT Identity(1, 1)
		,[Name] VARCHAR(500)
		)

	INSERT INTO #TEMP ([Name])
	SELECT 'Residential Buyer'
	
	UNION ALL
	
	SELECT 'Commercial Buyer'
	
	UNION ALL
	
	SELECT 'Renter'
	
	UNION ALL
	
	SELECT 'Seller'
	
	UNION ALL
	
	SELECT 'Landlord'
	
	UNION ALL
	
	SELECT 'Agent/Broker'
	
	UNION ALL
	
	SELECT 'Services'
	
	UNION ALL
	
	SELECT 'Other'

	DECLARE @MinId INT
		,@MaxId INT
		,@IdContacttype INT
		,@ContacttypeName VARCHAR(500)

	SET @MinId = 1
	SET @MaxId = (
			SELECT MAX(Id)
			FROM #TEMP
			)

	WHILE (@MinId <= @MaxId)
	BEGIN
		SET @ContacttypeName = (
				SELECT [Name]
				FROM #Temp
				WHERE Id = @MinId
				)
		SET @IdContacttype = (
				SELECT IdContacttype
				FROM Contact_ContactTypes
				WHERE [Name] = @ContacttypeName
				)

		INSERT INTO Configuration_Website_ContactTypes (
			IdWebsite
			,IdContactType
			,[Name]
			,[Enabled]
			,AccountHierarchy
			,IsClientSpecific
			)
		SELECT 618
			,@IdContacttype
			,@ContacttypeName
			,1
			,NULL
			,1

		SET @MinId = @MinId + 1
	END
END
GO