IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'configuration_tags'
			AND COLUMN_NAME = 'IsCompany'
		)
BEGIN
	ALTER TABLE configuration_tags ADD IsCompany  Bit Default(0)

END

GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'configuration_tags'
			AND COLUMN_NAME = 'IsRestricted'
		)
BEGIN
	ALTER TABLE configuration_tags ADD IsRestricted  Bit Default(0)

END

GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'ContactGroup'
			AND COLUMN_NAME = 'IsRestricted'
		)
BEGIN
	ALTER TABLE ContactGroup ADD IsRestricted  Bit Default(0)

END