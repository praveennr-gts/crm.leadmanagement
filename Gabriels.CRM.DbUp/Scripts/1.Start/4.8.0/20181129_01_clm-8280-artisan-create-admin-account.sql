IF NOT EXISTS (
		SELECT *
		FROM AppUser
		WHERE Email = 'greg.cornelius@sothebysrealty.com'
		)
BEGIN
	DECLARE @IdAppuser INT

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
	SELECT 'greg.cornelius@sothebysrealty.com'
		,'Greg'
		,'Cornelius'
		,LOWER(CONVERT(VARCHAR(500), HASHBYTES('MD5', 'greg@123'), 2))
		,10
		,861
		,'861-admin'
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
		,'Master Admin'
		,1
	FROM Appuser
	WHERE IdAppUser = @IdAppuser

	INSERT INTO AppUser_Context_Roles (
		Idappusercontext
		,IdRole
		)
	SELECT Idappusercontext
		,(SELECT TOP 1 IdRole FROM Roles WHERE RoleName = 'Master Admin' AND IdWebsite = 0)
	FROM AppUser_Contexts
	WHERE IdAppUser = @IdAppuser
END
