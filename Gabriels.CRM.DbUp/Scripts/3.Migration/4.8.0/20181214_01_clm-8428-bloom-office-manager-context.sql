DECLARE @IdRole INT

IF NOT EXISTS(SELECT * FROM Roles WHERE RoleName = 'Office Manager' AND IdWebsite = 279)
BEGIN
	INSERT INTO Roles(RoleName,IdWebsite)
	SELECT 'Office Manager',279
	
	SET @IdRole = Scope_Identity()
	
	INSERT INTO RolePermissions(IdRole,IdPermission)
	SELECT @IdRole,IdPermission
	FROM RolePermissions
	WHERE IdRole = 0
	
	CREATE TABLE #TEMP(Id INT Identity, IdAppuser INT)
	
	INSERT INTO #TEMP(IdAppuser)
	SELECT IdAppuser
	FROM Appuser
	WHERE IdAccountGroup = 279 
	AND RecordType = 3 
	AND Active = 'Y'
	
	DECLARE @MinID INT, @MaxID INT, @IdAppuser INT
	
	SET @MinID = 1
	
	SET @MaxID = (SELECT MAX(Id) FROM #TEMP)
	
	WHILE(@MinID <= @MaxID)
	BEGIN
	
		SET @IdAppuser = (SELECT IdAppuser FROM #TEMP WHERE Id = @MinID)
		
		Update AppUser_Contexts
		SET Name = 'Office Manager'
		WHERE IdAppuser = @IdAppuser
		
		SET @MinID = @MinID + 1
		
	END	
END