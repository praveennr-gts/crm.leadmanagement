IF NOT EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_TYPE = 'BASE TABLE'
			AND TABLE_NAME = 'Configuration_WebsiteLeadTypes'
		)
BEGIN
	CREATE TABLE Configuration_WebsiteLeadTypes (
		IdWebsite INT
		,IdLeadType INT
		,Name VARCHAR(50)
		,[Key] VARCHAR(50)
		,Enabled BIT
		)

	;WITH CTE(Name, NumOfName) AS (
			SELECT Name
				,COUNT(*)
			FROM Leadtype
			GROUP BY Name
			HAVING COUNT(*) > 1
			)
			
	INSERT INTO Configuration_WebsiteLeadTypes (
		IdWebsite
		,IdLeadType
		,Name
		,Enabled
		)		
	SELECT 0
		,IdLeadType
		,Name
		,1
	FROM Leadtype
	WHERE Name NOT IN (
			SELECT Name
			FROM CTE
			)
	
	UNION ALL
	
	SELECT 0
		,MIN(Idleadtype)
		,Name
		,1
	FROM Leadtype
	WHERE Name IN (
			SELECT Name
			FROM CTE
			)
	GROUP BY Name

	INSERT INTO Configuration_WebsiteLeadTypes (
		IdWebsite
		,IdLeadType
		,Name
		,Enabled
		)
	SELECT 434
		,IdLeadType
		,Name
		,1
	FROM LeadType
	
	UNION ALL
	
	SELECT 295
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType > 2000
		AND IdLeadType < 2100
		OR IdLeadType = 10
	
	UNION ALL
	
	SELECT 328
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 1600
			AND IdLeadType < 1700
			)
	
	UNION ALL
	
	SELECT 333
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 1100
			AND IdLeadType < 1200
			)
	
	UNION ALL
	
	SELECT 352
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType = 10
		OR (
			IdLeadType >= 1700
			AND IdLeadType < 1800
			)
	
	UNION ALL
	
	SELECT 449
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType = 36
		OR (
			IdLeadType > 1000
			AND IdLeadType < 1100
			)
	
	UNION ALL
	
	SELECT 452
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 3510
			AND IdLeadType < 3600
			)
	
	UNION ALL
	
	SELECT 479
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 1800
			AND IdLeadType < 1900
			)
	
	UNION ALL
	
	SELECT 483
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE (
			IdLeadType < 100
			AND IdLeadType NOT IN (
				20
				,23
				,27
				)
			) --Ticket CLM-1079
		OR (
			IdLeadType > 1410
			AND IdLeadType < 1500
			)
	
	UNION ALL
	
	SELECT 487
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 1200
			AND IdLeadType < 1400
			)
	
	UNION ALL
	
	SELECT 499
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 1900
			AND IdLeadType < 2000
			)
	
	UNION ALL
	
	SELECT 503
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE (
			IdLeadType < 100
			AND IdLeadType NOT IN (
				15
				,20
				,23
				,25
				,27
				,30
				,35
				,40
				)
			) --Ticket CLM-1352
		OR (
			IdLeadType <> 1510
			AND IdLeadType >= 1500
			AND IdLeadType < 1600
			)
	
	UNION ALL
	
	SELECT 504
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 2100
			AND IdLeadType < 2200
			)
	
	UNION ALL
	
	SELECT 506
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType IN (
			15
			,20
			,25
			,30
			,35
			,40
			)
		OR (
			IdLeadType >= 2300
			AND IdLeadType < 2400
			)
	
	UNION ALL
	
	SELECT 513
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType IN (
			15
			,25
			,30
			,35
			,40
			)
		OR (
			IdLeadType >= 2200
			AND IdLeadType < 2300
			)
	
	UNION ALL
	
	SELECT 514
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 2400
			AND IdLeadType < 2500
			)
	
	UNION ALL
	
	SELECT 525
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType IN (
			10
			,25
			)
		OR (
			IdLeadType >= 2500
			AND IdLeadType < 2600
			)
	
	UNION ALL
	
	SELECT 530
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType IN (
			10
			,25
			,30
			,35
			,40
			)
		OR (
			IdLeadType >= 2600
			AND IdLeadType < 2700
			)
		OR IdLeadType = 2420
	
	UNION ALL
	
	SELECT 533
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 2700
			AND IdLeadType < 2800
			)
	
	UNION ALL
	
	SELECT 453
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 2800
			AND IdLeadType < 2900
			)
	
	UNION ALL
	
	SELECT 493
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 2900
			AND IdLeadType < 3000
			)
		OR IdLeadType = 2515
	
	UNION ALL
	
	SELECT 556
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 3000
			AND IdLeadType < 3100
			)
	
	UNION ALL
	
	SELECT 567
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 3100
			AND IdLeadType < 3200
			)
		OR IdLeadType IN (
			1650
			,1610
			)
	
	UNION ALL
	
	SELECT 258
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 3200
			AND IdLeadType < 3300
			)
		OR IdLeadType = 2530
	
	UNION ALL
	
	SELECT 572
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE (
			IdLeadType > = 3410
			AND IdLeadType < 3500
			)
		OR IdLeadType IN (
			10
			,40
			,50
			,55
			,60
			)
	
	UNION ALL
	
	SELECT 526
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType IN (
			10
			,23
			,25
			,27
			,30
			,35
			,3310
			,4100
			,4101
			,4102
			,4103
			,4104
			,4105
			,4106
			,4107
			,4108
			,2210
			,4325
			,4320
			)
	
	UNION ALL
	
	SELECT 577
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE (
			IdLeadType > = 3610
			AND IdLeadType < = 3800
			)
		OR IdLeadType = 2210
	
	UNION ALL
	
	SELECT 569
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR IdLeadType = 3810
	
	UNION ALL
	
	SELECT 198
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE (
			IdLeadType > = 3910
			AND IdLeadType < = 4070
			)
		OR IdLeadType < 100
	
	UNION ALL
	
	SELECT 584
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR IdLeadType = 3920
	
	UNION ALL
	
	SELECT 581
		,IdLeadType
		,Name
		,1
	FROM LeadType
	WHERE IdLeadType < 100
		OR (
			IdLeadType >= 4210
			AND IdLeadType <= 4315
			)
	
	UPDATE C
	SET [Key] = L.[Key]
	FROM Configuration_WebsiteLeadTypes C INNER JOIN LeadType L ON C.Name = L.Name
END