IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME = 'Configuration_LeadActivity'
		)
BEGIN
	CREATE TABLE Configuration_LeadActivity (
		IdWebsite INT
		,Activitytype INT
		,Description VARCHAR(500)
		,AllowLogActivity CHAR(1)
		,Idcategory INT
		,IsleadActivitytype INT
		,IsCustomerActivitytype INT
		,SortOrder INT
		)

	INSERT INTO Configuration_LeadActivity (
		IdWebsite
		,Activitytype
		,Description
		,AllowLogActivity
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
		)
	SELECT 434
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType >= 3000
		OR ActivityType IN (
			1
			,30
			,40
			,1000
			,1010
			)
	
	UNION ALL
	
	SELECT 449
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType < 100
		OR (
			ActivityType >= 1000
			AND ActivityType < 3000
			)
		OR (
			ActivityType BETWEEN 130
				AND 137
			)
	
	UNION ALL
	
	SELECT 479
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType < 100
		OR (
			ActivityType >= 1000
			AND ActivityType < 3000
			)
		OR (
			ActivityType BETWEEN 138
				AND 141
			)
	
	UNION ALL
	
	SELECT 487
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType < 100
		OR (
			ActivityType >= 1000
			AND ActivityType < 3000
			)
		OR ActivityType = 142
	
	UNION ALL
	
	SELECT 561
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType < 100
		OR (
			ActivityType >= 1000
			AND ActivityType < 3000
			)
		OR ActivityType IN (
			138
			,143
			,144
			,145
			,146
			,147
			,148
			,149
			)
	
	UNION ALL
	
	SELECT 483
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType < 100
		OR (
			ActivityType >= 1000
			AND ActivityType < 3000
			)
		OR (
			ActivityType BETWEEN 150
				AND 155
			)
	
	UNION ALL
	
	SELECT 391
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType < 100
		OR (
			ActivityType >= 1000
			AND ActivityType < 3000
			)
		OR ActivityType = 155
	
	UNION ALL
	
	SELECT 526
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType IN (
			23
			,144
			,156
			,157
			,158
			,1
			,30
			,163
			,40
			)
		OR (
			ActivityType >= 1000
			AND ActivityType < 3000
			)
	
	UNION ALL
	
	SELECT 577
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType IN (
			159
			,160
			,161
			,162
			)
		OR (
			ActivityType >= 1000
			AND ActivityType < 3000
			)
	
	UNION ALL
	
	SELECT 280
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType < 100
		OR (
			ActivityType >= 1000
			AND ActivityType < 3000
			)
		OR ActivityType = 164
	
	UNION ALL
	
	SELECT 170
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType IN (
			160
			,159
			,132
			,133
			,23
			,165
			,1
			,40
			,1000
			,1010
			)
	
	UNION ALL
	
	SELECT 0
		,Activitytype
		,Description
		,'Y'
		,Idcategory
		,IsleadActivitytype
		,IsCustomerActivitytype
	FROM ActivityType
	WHERE ActivityType < 100
		OR (
			ActivityType >= 1000
			AND ActivityType < 3000
			)

	CREATE TABLE #TEMP (
		ActivityType INT
		,SortOrder INT IDENTITY (1,1)
		)

	INSERT INTO #TEMP (ActivityType)
	SELECT ActivityType
	FROM dbo.ActivityType WITH (NOLOCK)
	WHERE ActivityType IN (
			23
			,144
			,156
			,157
			,158
			,1
			,30
			,163
			,40
			)
		OR (
			ActivityType >= 1000
			AND ActivityType < 3000
			)
	ORDER BY CASE ActivityType
			WHEN 23
				THEN 157
			WHEN 144
				THEN 156
			WHEN 156
				THEN 23
			WHEN 157
				THEN 144
			ELSE ActivityType
			END

	UPDATE Configuration_LeadActivity
	SET SortOrder = b.SortOrder
	FROM Configuration_LeadActivity a
	INNER JOIN #TEMP b ON a.ActivityType = b.ActivityType
	WHERE a.Idwebsite = 526

	UPDATE Configuration_LeadActivity
	SET IdCategory = 0
	WHERE Idwebsite = 434
		AND IdCategory IS NULL

	UPDATE Configuration_LeadActivity
	SET IsleadActivitytype = 1
	WHERE Idwebsite = 434
		AND IsleadActivitytype IS NULL

	UPDATE Configuration_LeadActivity
	SET IsCustomerActivitytype = 1
	WHERE Idwebsite = 434
		AND IsCustomerActivitytype IS NULL
END