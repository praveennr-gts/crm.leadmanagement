IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_DealTypes'
			AND COLUMN_NAME = 'IsAdmin'
		)
BEGIN
	ALTER TABLE Configuration_DealTypes ADD IsAdmin BIT
END
GO

IF EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_DealTypes'
			AND COLUMN_NAME = 'IsAdmin'
		)
BEGIN
	UPDATE Configuration_DealTypes
	SET IsAdmin = 0

	DECLARE @IdDealType INT

	SET @IdDealType = (
			SELECT DISTINCT IdDealType
			FROM Configuration_DealTypes
			WHERE idwebsite = 747
				AND Name = 'Recruiting'
			)

	UPDATE Configuration_DealTypes
	SET IsAdmin = 1
	WHERE idwebsite = 747
		AND IdDealType = @IdDealType
END