--IF EXISTS (
--		SELECT *
--		FROM INFORMATION_SCHEMA.COLUMNS
--		WHERE TABLE_NAME = 'Listing_CustomFilter'
--			AND COLUMN_NAME = 'IdAccountGroup'
--		)
--BEGIN
--	ALTER TABLE Listing_CustomFilter

--	DROP COLUMN IdAccountGroup
--END
--GO

--IF EXISTS (
--		SELECT *
--		FROM INFORMATION_SCHEMA.COLUMNS
--		WHERE TABLE_NAME = 'Listing_CustomFilter'
--			AND COLUMN_NAME = 'IdAccount'
--		)
--BEGIN
--	ALTER TABLE Listing_CustomFilter

--	DROP COLUMN IdAccount
--END
--GO

IF NOT EXISTS (
		SELECT *
		FROM INFORMATION_SCHEMA.COLUMNS
		WHERE TABLE_NAME = 'Configuration_Website_Listing_CustomFilters'
		)
BEGIN
	CREATE TABLE Configuration_Website_Listing_CustomFilters (
		IdAccountGroup INT
		,IdAccount INT
		,IdFilter INT
		)
END