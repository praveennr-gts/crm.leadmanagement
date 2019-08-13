IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'has-consultant-behavior'
		)
	INSERT INTO dbo.[Permissions] (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'has-consultant-behavior'
		,'Has Consultant Behavior'
		,'Contacts'

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM dbo.[Permissions]
		WHERE [Key] = 'has-manager-behavior'
		)
	INSERT INTO dbo.[Permissions] (
		[Key]
		,PermissionName
		,Category
		)
	SELECT 'has-manager-behavior'
		,'Has Manager Behavior'
		,'Contacts'

