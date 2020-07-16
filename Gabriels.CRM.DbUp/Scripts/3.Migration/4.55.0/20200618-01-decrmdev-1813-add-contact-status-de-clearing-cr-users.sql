DECLARE @Idcontactstatus INT

SET @Idcontactstatus = (
		SELECT MAX(IdContactStatus) + 1
		FROM Configuration_ContactStatus
		)

IF NOT EXISTS (
		SELECT 1
		FROM Configuration_ContactStatus
		WHERE IdWebsite = 526
			AND Name = 'Vacation Rental'
		)
BEGIN
	INSERT INTO Configuration_ContactStatus
	SELECT 526
		,@Idcontactstatus
		,'Vacation Rental'
		,'Vacation Rental'
		,1
		,'vacation-rental-' + CAST(@Idcontactstatus AS VARCHAR)

	INSERT INTO Configuration_ContactStatus_Role
	SELECT @Idcontactstatus
		,IdRole
	FROM Roles
	WHERE IdWebsite = 526
		AND (
			RoleName LIKE '%Clearing%'
			OR RoleName LIKE '%City%'
			)
END