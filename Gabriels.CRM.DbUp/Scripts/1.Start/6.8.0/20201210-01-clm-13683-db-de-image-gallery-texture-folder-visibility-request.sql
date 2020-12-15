IF (
		NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.TABLES
			WHERE TABLE_NAME = 'Configuration_FileAccess'
			)
		)
BEGIN
	CREATE TABLE Configuration_FileAccess (
		Id INT Identity(1, 1)
		,IdParentFile INT
		,AllowDelete BIT
		)

	INSERT INTO Configuration_FileAccess (
		IdParentFile
		,AllowDelete
		)
	SELECT 64734
		,0
END