UPDATE Listing_CustomFilter
SET IdAccountGroup = 0
	,IdAccount = 0
WHERE IdAccountGroup IS NULL
	OR IdAccount IS NULL
GO

IF NOT EXISTS (
		SELECT 1
		FROM Listing_CustomFilter
		WHERE NAME = 'Open Houses (+2 days)'
			AND IdAccountGroup = 10
			AND IdAccount = 83246
		)
	INSERT INTO Listing_CustomFilter (
		NAME
		,Description
		,IdAccountGroup
		,IdAccount
		)
	SELECT 'Open Houses (+2 days)'
		,'Open Houses (+2 days)'
		,10
		,83246
GO

IF NOT EXISTS (
		SELECT 1
		FROM Listing_CustomFilter
		WHERE NAME = 'New Listings (last 7 days)'
			AND IdAccountGroup = 10
			AND IdAccount = 83246
		)
	INSERT INTO Listing_CustomFilter (
		NAME
		,Description
		,IdAccountGroup
		,IdAccount
		)
	SELECT 'New Listings (last 7 days)'
		,'New Listings (last 7 days)'
		,10
		,83246
GO

IF NOT EXISTS (
		SELECT 1
		FROM Listing_CustomFilter
		WHERE NAME = 'Price Changes (last 60 days)'
			AND IdAccountGroup = 10
			AND IdAccount = 83246
		)
	INSERT INTO Listing_CustomFilter (
		NAME
		,Description
		,IdAccountGroup
		,IdAccount
		)
	SELECT 'Price Changes (last 60 days)'
		,'Price Changes (last 60 days)'
		,10
		,83246
GO

IF NOT EXISTS (
		SELECT 1
		FROM Listing_CustomFilter
		WHERE NAME = 'Open Houses (Weekend)'
			AND IdAccountGroup = 10
			AND IdAccount = 83246
		)
	INSERT INTO Listing_CustomFilter (
		NAME
		,Description
		,IdAccountGroup
		,IdAccount
		)
	SELECT 'Open Houses (Weekend)'
		,'Open Houses (Weekend)'
		,10
		,83246
GO

IF NOT EXISTS (
		SELECT 1
		FROM Listing_CustomFilter
		WHERE NAME = 'Price Changes(Last 7 Days)'
			AND IdAccountGroup = 10
			AND IdAccount = 83246
		)
	INSERT INTO Listing_CustomFilter (
		NAME
		,Description
		,IdAccountGroup
		,IdAccount
		)
	SELECT 'Price Changes(Last 7 Days)'
		,'Price Changes(Last 7 Days)'
		,10
		,83246