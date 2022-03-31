IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Tags
		WHERE [Name] = 'All DE Agents'
		)
BEGIN
	DECLARE @IdTag INT
		,@Key VARCHAR(200)

	INSERT INTO Configuration_Tags (
		[NAME]
		,IsPredefined
		,IdAccountGroup
		,IdAccount
		,IdAppUser
		,IsRestricted
		,IsCompany
		,IsCompanySendOnly
		,AccountHierarchy
		,IsRoleTag
		)
	SELECT 'All DE Agents'
		,0
		,526
		,1
		,4727
		,0
		,0
		,1
		,'526/526/1'
		,1

	SET @IdTag = SCOPE_IDENTITY()

	SELECT TOP 1 @Key = Lower(dbo.[fn_GenerateSlug](NAME) + '-' + convert(VARCHAR, IdTag))
	FROM Configuration_Tags
	WHERE IdTag = @IdTag

	UPDATE Configuration_Tags
	SET [key] = @Key
	WHERE IdTag = @IdTag

	INSERT INTO Configuration_TagRole (
		IdTag
		,IdRole
		)
	SELECT @IdTag
		,IdRole
	FROM Roles
	WHERE IdWebsite = 526
		AND RoleName IN (
			'City Realty Consultant'
			,'City Realty Manager'
			,'Clearing Center Manager'
			,'Clearing Center Consultant'
			)
END
GO