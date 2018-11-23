IF NOT EXISTS (
		SELECT *
		FROM Appuser
		WHERE IdAccountGroup = 524
			AND FirstName LIKE '%Steve%'
			AND LastName LIKE '%Glick%'
			AND RecordType = 3
		)
BEGIN
	DECLARE @IdRole INT
		,@IdAppuser INT
		,@PMPRole INT

	SET @PMPRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = N'PMP – Designer'
				AND IdWebsite = 258
			)

	INSERT INTO Roles (
		RoleName
		,Idwebsite
		)
	SELECT N'PMP – Designer'
		,524

	SET @IdRole = SCOPE_IDENTITY()

	INSERT INTO RolePermissions
	SELECT @IdRole
		,Idpermission
	FROM RolePermissions
	WHERE IdRole = @PMPRole

	INSERT INTO Appuser (
		Email
		,Firstname
		,Lastname
		,Password
		,IdAccountgroup
		,IdAccount
		,Idrecord
		,Recordtype
		,Datecreated
		,AuthenticationToken
		,Active
		,LeadRoutingEnabled
		,IdNotificationPreference
		,Dateupdated
		)
	SELECT 'sglick@saunders.com'
		,'Steve'
		,'Glick'
		,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'steve@123'), 2))
		,524
		,525
		,'525-admin'
		,3
		,GETDATE()
		,NEWID()
		,'Y'
		,'N'
		,1
		,GETDATE()

	SET @IdAppuser = SCOPE_IDENTITY()

	INSERT INTO AppUser_Contexts (
		Idappuser
		,IdAccountgroup
		,IdAccount
		,IdAgent
		,NAME
		,IsDefault
		)
	SELECT IdAppuser
		,IdAccountgroup
		,IdAccount
		,NULL
		,N'PMP – Designer'
		,1
	FROM Appuser
	WHERE IdAppUser = @IdAppuser

	INSERT INTO AppUser_Context_Roles
	SELECT Idappusercontext
		,@IdRole
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppuser
END