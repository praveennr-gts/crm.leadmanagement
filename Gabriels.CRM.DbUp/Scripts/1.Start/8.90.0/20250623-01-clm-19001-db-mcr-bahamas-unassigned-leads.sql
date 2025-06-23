IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'view-unassigned-lead-option'
		)
BEGIN
	INSERT INTO [Permissions] (
		[PermissionName]
		,[Key]
		,[Category]
		,[IsRoleSpecific]
		)
	SELECT 'View Unassigned Lead Option'
		,'view-unassigned-lead-option'
		,'Leads'
		,0
END
GO

DECLARE @IdRole INT
	,@MasterAdminRole INT
	,@NewPermission INT

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE RoleName = 'Lead Manager'
			AND IdWebsite = 585
		)
BEGIN
	INSERT INTO Roles (
		RoleName
		,IdWebsite
		,RoleLevel
		)
	SELECT 'Lead Manager'
		,585
		,NULL

	SET @IdRole = SCOPE_IDENTITY()
	SET @MasterAdminRole = (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 0
				AND [RoleName] = 'Master Admin'
			)
	SET @NewPermission = (
			SELECT IdPermission
			FROM [Permissions]
			WHERE [Key] = 'view-unassigned-lead-option'
			)

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM RolePermissions
			WHERE IdRole = @IdRole
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @IdRole
			,IdPermission
		FROM RolePermissions
		WHERE IdRole = @MasterAdminRole
		
		UNION ALL
		
		SELECT @IdRole
			,@NewPermission
	END
END
GO

DECLARE @IdAppuser INT
	,@IdAppuserContext INT
	,@LeadManagerRole INT

SET @IdAppuser = (
		SELECT TOP 1 IdAppuser
		FROM AppUser_Contexts
		WHERE IdAgent = 'me327243'
			AND Idaccountgroup = 585
		)

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM AppUser_Contexts
		WHERE IdAppuser = @IdAppuser
			AND [Name] = 'Lead Manager'
		)
BEGIN
	INSERT INTO AppUser_Contexts (
		IdAppUser
		,IdAccountGroup
		,IdAccount
		,IdAgent
		,Name
		,RecordType
		,AccountHierarchy
		,IsDefault
		,IsActive
		)
	SELECT @IdAppuser
		,585
		,586
		,''
		,'Lead Manager'
		,3
		,'585/585/1/586'
		,1
		,1

	SET @IdAppuserContext = SCOPE_IDENTITY()
	SET @LeadManagerRole = (
			SELECT IdRole
			FROM Roles
			WHERE IdWebsite = 585
				AND [RoleName] = 'Lead Manager'
			)

	INSERT INTO AppUser_Context_Roles (
		IdAppUserContext
		,IdRole
		)
	SELECT @IdAppuserContext
		,@LeadManagerRole
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Contact_ContactTypes
		WHERE [Name] = 'Unassigned Lead'
		)
BEGIN
	INSERT INTO Contact_ContactTypes (
		[Name]
		,[LeadType]
		,[Key]
		)
	SELECT 'Unassigned Lead'
		,'Unassigned Lead'
		,'unassigned-lead'
END
GO

DECLARE @IdContactType INT

SET @IdContactType = (
		SELECT IdContactType
		FROM Contact_ContactTypes
		WHERE [Name] = 'Unassigned Lead'
		)

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Configuration_Website_ContactTypes
		WHERE IdWebsite = 585
			AND [Name] = 'Unassigned Lead'
		)
BEGIN
	INSERT INTO Configuration_Website_ContactTypes (
		IdWebsite
		,IdContactType
		,[Name]
		,[Enabled]
		)
	SELECT 585
		,@IdContactType
		,'Unassigned Lead'
		,1
END