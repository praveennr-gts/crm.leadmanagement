IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_DealTypes'
		)
BEGIN
	CREATE TABLE Configuration_DealTypes (
		IdDealType INT
		,IdWebsite INT
		,NAME VARCHAR(200)
		,Description VARCHAR(200)
		)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_DealStatuses'
		)
BEGIN
CREATE TABLE Configuration_DealStatuses (
	IdDealStatus INT
	,IdWebsite INT
	,NAME VARCHAR(200)
	,Description VARCHAR(200)
	)
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_DealTypesStatuses'
		)
BEGIN
CREATE TABLE Configuration_DealTypesStatuses (
	IdWebsite INT
	,IdDealType INT
	,IdDealStatus INT
	)
END