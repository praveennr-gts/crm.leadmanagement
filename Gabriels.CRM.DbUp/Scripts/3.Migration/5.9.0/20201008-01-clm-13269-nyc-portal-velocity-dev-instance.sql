IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Settings'
			AND COLUMN_NAME = 'brandingHeight'
		)
BEGIN
	UPDATE Configuration_Website_Settings
	SET brandingHeight = '35'

	CREATE TABLE #Configuration_brandingHeight (
		IdWebsite INT
		,brandingHeight VARCHAR(50)
		)

	INSERT INTO #Configuration_brandingHeight (
		IdWebsite
		,brandingHeight
		)
	SELECT 170
		,'35'
	
	UNION
	
	SELECT 258
		,'false'
	
	UNION
	
	SELECT 279
		,'70'
	
	UNION
	
	SELECT 280
		,'130'
	
	UNION
	
	SELECT 288
		,'35'
	
	UNION
	
	SELECT 412
		,'50'
	
	UNION
	
	SELECT 434
		,'55'
	
	UNION
	
	SELECT 526
		,'60'
	
	UNION
	
	SELECT 528
		,'65'
	
	UNION
	
	SELECT 598
		,'100.5'
	
	UNION
	
	SELECT 603
		,'60'
	
	UNION
	
	SELECT 616
		,'35'
	
	UNION
	
	SELECT 618
		,'80'

	UPDATE A
	SET A.brandingHeight = B.brandingHeight
	FROM Configuration_Website_Settings A
	INNER JOIN #Configuration_brandingHeight B ON A.IdWebsite = B.IdWebsite
END
GO