IF EXISTS (
		SELECT 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Configuration_DealTypesStatuses'
		)
BEGIN
	INSERT INTO Configuration_DealTypesStatuses (
		IdWebsite
		,IdDealType
		,IdDealStatus
		)
	SELECT 526
		,a.IdDealType
		,b.IdDealStatus
	FROM Configuration_DealTypes a
	INNER JOIN Configuration_DealStatuses b ON a.IdWebsite = b.IdWebsite
	WHERE a.[NAME] = 'Sales - Listing Opportunity'
		AND a.IdWebsite = 526
		AND b.[NAME] = 'Offer submitted'
		AND b.IdWebsite = 526

	INSERT INTO Configuration_DealTypesStatuses (
		IdWebsite
		,IdDealType
		,IdDealStatus
		)
	SELECT 526
		,a.IdDealType
		,b.IdDealStatus
	FROM Configuration_DealTypes a
	INNER JOIN Configuration_DealStatuses b ON a.IdWebsite = b.IdWebsite
	WHERE a.[NAME] = 'Sales - Buyer Side'
		AND a.IdWebsite = 526
		AND b.[NAME] = 'Exclusive signed'
		AND b.IdWebsite = 526
END
GO