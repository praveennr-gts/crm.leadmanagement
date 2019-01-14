IF NOT EXISTS (
		SELECT 1
		FROM [Permissions]
		WHERE [Key] = 'view-city-realty-folder'
		)
	INSERT INTO [Permissions] (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'view-city-realty-folder'
		,'View City Realty Folder'
		,'Business Documents'
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'City Realty Consultant'
			AND P.[Key] = 'view-city-realty-folder'
		)
	INSERT INTO RolePermissions (
		IdPermission
		,IdRole
		)
	SELECT P.IdPermission
		,R.IdRole
	FROM Roles R
	INNER JOIN [Permissions] P ON R.IdWebsite = 526
		AND R.RoleName = 'City Realty Consultant'
		AND P.[Key] = 'view-city-realty-folder'
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'City Realty Manager'
			AND P.[Key] = 'view-city-realty-folder'
		)
	INSERT INTO RolePermissions (
		IdPermission
		,IdRole
		)
	SELECT P.IdPermission
		,R.IdRole
	FROM Roles R
	INNER JOIN [Permissions] P ON R.IdWebsite = 526
		AND R.RoleName = 'City Realty Manager'
		AND P.[Key] = 'view-city-realty-folder'
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'E-team member'
			AND P.[Key] = 'view-city-realty-folder'
		)
	INSERT INTO RolePermissions (
		IdPermission
		,IdRole
		)
	SELECT P.IdPermission
		,R.IdRole
	FROM Roles R
	INNER JOIN [Permissions] P ON R.IdWebsite = 526
		AND R.RoleName = 'E-team member'
		AND P.[Key] = 'view-city-realty-folder'
GO

IF NOT EXISTS (
		SELECT 1
		FROM [Permissions]
		WHERE [Key] = 'view-clearing-center-folder'
		)
	INSERT INTO [Permissions] (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'view-clearing-center-folder'
		,'View Clearing Center Folder'
		,'Business Documents'
GO

IF NOT EXISTS (
		SELECT 1
		FROM RolePermissions RP
		INNER JOIN Roles R ON RP.IdRole = R.IdRole
		INNER JOIN [Permissions] P ON RP.IdPermission = P.IdPermission
		WHERE R.IdWebsite = 526
			AND R.RoleName = 'E-team member'
			AND P.[Key] = 'view-clearing-center-folder'
		)
	INSERT INTO RolePermissions (
		IdPermission
		,IdRole
		)
	SELECT P.IdPermission
		,R.IdRole
	FROM Roles R
	INNER JOIN [Permissions] P ON R.IdWebsite = 526
		AND R.RoleName = 'E-team member'
		AND P.[Key] = 'view-clearing-center-folder'
GO

IF NOT EXISTS (
		SELECT 1
		FROM File_Public
		WHERE IdAccountGroup = 526
			AND FileName = 'City Realty'
			AND IdFileType = 11
			AND IdParentFile = 20
			AND Active = 'Y'
		)
	INSERT INTO File_Public (
		IdFileType
		,IdAccount
		,IdAccountGroup
		,FileName
		,Url
		,DateCreated
		,Active
		,IdParentFile
		,IdAgent
		,Tag
		)
	SELECT 11
		,537
		,526
		,'City Realty'
		,''
		,GETDATE()
		,'Y'
		,20
		,''
		,''
GO

IF NOT EXISTS (
		SELECT 1
		FROM File_Public
		WHERE IdAccountGroup = 526
			AND FileName = 'DE Clearing Center'
			AND IdFileType = 11
			AND IdParentFile = 20
			AND Active = 'Y'
		)
	INSERT INTO File_Public (
		IdFileType
		,IdAccount
		,IdAccountGroup
		,FileName
		,Url
		,DateCreated
		,Active
		,IdParentFile
		,IdAgent
		,Tag
		)
	SELECT 11
		,537
		,526
		,'DE Clearing Center'
		,''
		,GETDATE()
		,'Y'
		,20
		,''
		,''
GO

IF OBJECT_ID('File_Public_Permissions') IS NULL
	CREATE TABLE File_Public_Permissions (
		[IdFile] INT NOT NULL
		,[IdPermission] INT NOT NULL
		,CONSTRAINT [PK_File_Public_Permissions_IdFileIdPermission] PRIMARY KEY CLUSTERED (
			[IdFile] ASC
			,[IdPermission] ASC
			) WITH (
			PAD_INDEX = OFF
			,STATISTICS_NORECOMPUTE = OFF
			,IGNORE_DUP_KEY = OFF
			,ALLOW_ROW_LOCKS = ON
			,ALLOW_PAGE_LOCKS = ON
			) ON [PRIMARY]
		) ON [PRIMARY]
GO

IF NOT EXISTS (
		SELECT 1
		FROM File_Public_Permissions FPP
		INNER JOIN File_Public FP ON FPP.IdFile = FP.IdFile
		INNER JOIN [Permissions] P ON FPP.IdPermission = P.IdPermission
		WHERE FP.IdAccountGroup = 526
			AND FP.FileName = 'DE Clearing Center'
			AND FP.IdFileType = 11
			AND FP.IdParentFile = 20
			AND FP.Active = 'Y'
			AND P.[Key] = 'view-clearing-center-folder'
		)
	INSERT INTO File_Public_Permissions (
		IdFile
		,IdPermission
		)
	SELECT FP.IdFile
		,P.IdPermission
	FROM File_Public FP
	INNER JOIN [Permissions] P ON P.[Key] = 'view-clearing-center-folder'
	WHERE FP.IdAccountGroup = 526
		AND FP.FileName = 'DE Clearing Center'
		AND FP.IdFileType = 11
		AND FP.IdParentFile = 20
		AND FP.Active = 'Y'
GO

IF NOT EXISTS (
		SELECT 1
		FROM File_Public_Permissions FPP
		INNER JOIN File_Public FP ON FPP.IdFile = FP.IdFile
		INNER JOIN [Permissions] P ON FPP.IdPermission = P.IdPermission
		WHERE FP.IdAccountGroup = 526
			AND FP.FileName = 'City Realty'
			AND FP.IdFileType = 11
			AND FP.IdParentFile = 20
			AND FP.Active = 'Y'
			AND P.[Key] = 'view-city-realty-folder'
		)
	INSERT INTO File_Public_Permissions (
		IdFile
		,IdPermission
		)
	SELECT FP.IdFile
		,P.IdPermission
	FROM File_Public FP
	INNER JOIN [Permissions] P ON P.[Key] = 'view-city-realty-folder'
	WHERE FP.IdAccountGroup = 526
		AND FP.FileName = 'City Realty'
		AND FP.IdFileType = 11
		AND FP.IdParentFile = 20
		AND FP.Active = 'Y'
GO