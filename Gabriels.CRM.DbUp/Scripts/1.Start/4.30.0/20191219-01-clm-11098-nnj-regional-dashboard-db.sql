IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE COLUMN_NAME = 'AccountHierarchy'
			AND TABLE_NAME = 'Cache_SalesPipelineInfo'
		)
BEGIN
	ALTER TABLE Cache_SalesPipelineInfo ADD AccountHierarchy NVARCHAR(400)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE COLUMN_NAME = 'AccountHierarchy'
			AND TABLE_NAME = 'Cache_RentalsPipelineInfo'
		)
BEGIN
	ALTER TABLE Cache_RentalsPipelineInfo ADD AccountHierarchy NVARCHAR(400)
END
GO

