IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Regions
		WHERE Idwebsite = 680
		)
BEGIN
	INSERT INTO Regions (
		RegionName
		,RegionIdWebsite
		,Idwebsite
		)
	SELECT 'Miami'
		,681
		,680
	
	UNION
	
	SELECT 'Dallas'
		,682
		,680
	
	UNION
	
	SELECT 'Los Angeles'
		,683
		,680
	
	UNION
	
	SELECT 'Chicago'
		,684
		,680
	
	UNION
	
	SELECT 'Houston'
		,685
		,680
	
	UNION
	
	SELECT 'Sanfrancisco'
		,686
		,680
	
	UNION
	
	SELECT 'Austin'
		,687
		,680
	
	UNION
	
	SELECT 'Boston'
		,688
		,680
	
	UNION
	
	SELECT 'Atlanta'
		,689
		,680
	
	UNION
	
	SELECT 'Philadelphia'
		,690
		,680
	
	UNION
	
	SELECT 'NewYorkCity'
		,691
		,680
	
	UNION
	
	SELECT 'Las Vegas'
		,692
		,680
	
	UNION
	
	SELECT 'Washington DC'
		,693
		,680
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM RegionAccountsLink
		WHERE IdAccountGroup = 680
		)
BEGIN
	INSERT INTO RegionAccountsLink (
		IdRegion
		,IdAccountGroup
		,IdAccount
		)
	SELECT IdRegion
		,680
		,2
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 681
	
	UNION
	
	SELECT IdRegion
		,680
		,3
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 682
	
	UNION
	
	SELECT IdRegion
		,680
		,4
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 683
	
	UNION
	
	SELECT IdRegion
		,680
		,5
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 684
	
	UNION
	
	SELECT IdRegion
		,680
		,6
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 685
	
	UNION
	
	SELECT IdRegion
		,680
		,7
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 686
	
	UNION
	
	SELECT IdRegion
		,680
		,8
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 687
	
	UNION
	
	SELECT IdRegion
		,680
		,9
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 688
	
	UNION
	
	SELECT IdRegion
		,680
		,10
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 689
	
	UNION
	
	SELECT IdRegion
		,680
		,11
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 690
	
	UNION
	
	SELECT IdRegion
		,680
		,12
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 691
	
	UNION
	
	SELECT IdRegion
		,680
		,13
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 692
	
	UNION
	
	SELECT IdRegion
		,680
		,14
	FROM Regions
	WHERE IdWebsite = 680
		AND RegionIdWebsite = 693
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Report_Configuration
		WHERE ReportName = 'Agent Profile Inquiries'
		)
BEGIN
	INSERT INTO Report_Configuration (
		ReportName
		,IdAccountGroup
		,IdAccount
		,StoredProcedureName
		,StoredProcedureParams
		,AllowAgentAccess
		,ReportGroupName
		,Active
		)
	SELECT 'Agent Profile Inquiries'
		,680
		,0
		,'usp_Report_GetAgentProfileInquiries'
		,'StartDate,EndDate,IdRegion,SearchTerm'
		,'Y'
		,'Agents'
		,'Y'
END
GO