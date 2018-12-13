IF EXISTS (
		SELECT 1
		FROM Appuser
		WHERE Email = 'davidscanlan@atlantafinehomes.com'
		)
BEGIN
	DECLARE @IdAppuser INT
		,@IdRole INT
		,@IdAppuserContext INT

	SET @IdAppuser = (
			SELECT IdAppuser
			FROM Appuser
			WHERE Email = 'davidscanlan@atlantafinehomes.com'
			)
	SET @IdAppuserContext = (
			SELECT IdAppuserContext
			FROM AppUser_Contexts
			WHERE IdAppUser = @IdAppuser
			)
	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Master Admin'
				AND IdWebsite = 258
			)

	UPDATE Appuser
	SET IdAccount = 948
		,IdRecord = '948-admin'
		,RecordType = 3
	WHERE IdAppUser = @IdAppuser

	UPDATE AppUser_Contexts
	SET Name = 'Master Admin'
	WHERE IdAppUser = @IdAppuser

	UPDATE AppUser_Context_Roles
	SET IdRole = @IdRole
	WHERE IdAppUserContext = @IdAppuserContext
END