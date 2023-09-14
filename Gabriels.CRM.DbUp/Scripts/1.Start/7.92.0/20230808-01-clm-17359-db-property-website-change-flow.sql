IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE RoleName = 'Master Admin'
			AND IdWebsite = 180
		)
BEGIN
	DECLARE @IdRole INT
		,@Default_MasterAdminRole INT

	INSERT INTO Roles (
		[RoleName]
		,[IdWebsite]
		)
	SELECT 'Master Admin'
		,180

	SET @IdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Master Admin'
				AND IdWebsite = 180
			)
	SET @Default_MasterAdminRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Master Admin'
				AND IdWebsite = 0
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
		WHERE IdRole = @Default_MasterAdminRole
	END
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM Roles
		WHERE RoleName = 'Default Agent'
			AND IdWebsite = 180
		)
BEGIN
	DECLARE @AgentIdRole INT
		,@Default_AgentAdminRole INT

	INSERT INTO Roles (
		[RoleName]
		,[IdWebsite]
		)
	SELECT 'Default Agent'
		,180

	SET @AgentIdRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Default Agent'
				AND IdWebsite = 180
			)
	SET @Default_AgentAdminRole = (
			SELECT IdRole
			FROM Roles
			WHERE RoleName = 'Default Agent'
				AND IdWebsite = 0
			)

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM RolePermissions
			WHERE IdRole = @AgentIdRole
			)
	BEGIN
		INSERT INTO RolePermissions (
			IdRole
			,IdPermission
			)
		SELECT @AgentIdRole
			,IdPermission
		FROM RolePermissions
		WHERE IdRole = @Default_AgentAdminRole
	END
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Archive_Cache_AgentsNewListings_SIR'
		)
BEGIN
	CREATE TABLE [dbo].[Archive_Cache_AgentsNewListings_SIR] (
		[Id] [int] IDENTITY(1, 1) NOT NULL
		,[AgentName] [varchar](500) NULL
		,[AgentEmailAddress] [nvarchar](500) NULL
		,[IdAgent] [nvarchar](500) NULL
		,[ListingAddress] [nvarchar](500) NULL
		,[ListingDate] [datetime] NULL
		,[ProcessedDate] [datetime] NULL
		,[TemplateHeaderLogo] [nvarchar](500) NULL
		,[IdListing] [nvarchar](100) NULL
		,[ClientURL] [nvarchar](500) NULL
		,[IdWebsite] [int] NULL
		,[ListingCity] [nvarchar](500) NULL
		,[ListingState] [nvarchar](500) NULL
		,[ListingZip] [nvarchar](500) NULL
		,[ListingCountry] [nvarchar](500) NULL
		,[IdAccountgroup] [int] NULL
		,[IdAccount] [int] NULL
		,[AccountName] [nvarchar](500) NULL
		,[AgentAddress1] [nvarchar](500) NULL
		,[AgentAddress2] [nvarchar](500) NULL
		,[AgentFullName] [nvarchar](500) NULL
		,[IdAppuserContext] [int] NULL
		,[PropertyWebsiteLink_Pre] NVARCHAR(500)
		,[PropertyWebsiteLink_Post] NVARCHAR(500)
		,[Token] NVARCHAR(500)
		,[NotificationSent] BIT
		,[FollowUp] BIT
		)
END
GO

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM INFORMATION_SCHEMA.TABLES
		WHERE TABLE_NAME = 'Cache_AgentsNewListings_SIR'
		)
BEGIN
	CREATE TABLE [dbo].[Cache_AgentsNewListings_SIR] (
		[Id] [int] IDENTITY(1, 1) NOT NULL
		,[AgentName] [varchar](500) NULL
		,[AgentEmailAddress] [nvarchar](500) NULL
		,[IdAgent] [nvarchar](500) NULL
		,[ListingAddress] [nvarchar](500) NULL
		,[ListingDate] [datetime] NULL
		,[ProcessedDate] [datetime] NULL
		,[TemplateHeaderLogo] [nvarchar](500) NULL
		,[IdListing] [nvarchar](100) NULL
		,[ClientURL] [nvarchar](500) NULL
		,[IdWebsite] [int] NULL
		,[ListingCity] [nvarchar](500) NULL
		,[ListingState] [nvarchar](500) NULL
		,[ListingZip] [nvarchar](500) NULL
		,[ListingCountry] [nvarchar](500) NULL
		,[IdAccountgroup] [int] NULL
		,[IdAccount] [int] NULL
		,[AccountName] [nvarchar](500) NULL
		,[AgentAddress1] [nvarchar](500) NULL
		,[AgentAddress2] [nvarchar](500) NULL
		,[AgentFullName] [nvarchar](500) NULL
		,[IdAppuserContext] [int] NULL
		,[PropertyWebsiteLink_Pre] NVARCHAR(500)
		,[PropertyWebsiteLink_Post] NVARCHAR(500)
		,[Token] NVARCHAR(500)
		,[NotificationSent] BIT
		,[FollowUp] BIT
		)
END