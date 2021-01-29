IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_SalesPipelineInfo'
			AND COLUMN_NAME = 'TotalSellersWithListings'
		)
BEGIN
	ALTER TABLE Cache_SalesPipelineInfo ADD TotalSellersWithListings INT;
END
GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Cache_RentalsPipelineInfo'
			AND COLUMN_NAME = 'TotalLandlordsWithListings'
		)
BEGIN
	ALTER TABLE Cache_RentalsPipelineInfo ADD TotalLandlordsWithListings INT;
END
GO