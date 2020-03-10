IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DealStatuses
		WHERE IdWebsite = 526 AND IdDealStatus = 95
		)
BEGIN
	INSERT INTO Configuration_DealStatuses (
		IdDealStatus
		,IdWebsite
		,NAME
		)
	SELECT 95
		,526
		,'Lease signed'
END

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_DealTypesStatuses
		WHERE IdWebsite = 526 AND IdDealStatus = 95 AND IdDealType = 20
		)
BEGIN
	INSERT INTO Configuration_DealTypesStatuses (		
		IdWebsite
		,IdDealStatus
		,IdDealType
		)
	SELECT 
		526
		,95
		,20
END