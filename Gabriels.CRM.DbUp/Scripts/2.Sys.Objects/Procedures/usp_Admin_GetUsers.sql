SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Admin_GetUsers') IS NOT NULL
	DROP PROCEDURE usp_Admin_GetUsers
GO

CREATE PROCEDURE [dbo].[usp_Admin_GetUsers] @IdAppUserContext INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IsPrimaryAccount BIT = 0
		,@IsManager BIT = 0
		,@ViewNonTeamUsers BIT = 1
		,@AccountHierarchy NVARCHAR(200)
	DECLARE @LoginRoles TABLE (IdPermission INT)

	IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-clearing-center-manager-behavior') = 1)
	BEGIN
		SET @IsManager = 1

		INSERT INTO @LoginRoles (IdPermission)
		SELECT IdPermission
		FROM [Permissions]
		WHERE [Key] IN (
				'has-clearing-center-manager-behavior'
				,'has-clearing-center-consultant-behavior'
				,'has-city-realty-manager-behavior'
				,'has-city-realty-consultant-behavior'
				)
	END
	ELSE IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'has-city-realty-manager-behavior') = 1)
	BEGIN
		SET @IsManager = 1

		INSERT INTO @LoginRoles (IdPermission)
		SELECT IdPermission
		FROM [Permissions]
		WHERE [Key] IN (
				'has-city-realty-manager-behavior'
				,'has-city-realty-consultant-behavior'
				)
	END

	SELECT @ViewNonTeamUsers = dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'view-non-team-users')

	SELECT @IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](AUC.IdAccountGroup, AUC.IdAccount)
		,@IdAccountGroup = AUC.IdAccountGroup
		,@IdWebsite = CP.ClientIdWebsite
		,@AccountHierarchy = CP.AccountHierarchy
	FROM AppUser_Contexts AUC WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON AUC.IdAccount = CP.IdAccount
		AND AUC.IdAccountGroup = CP.IdAccountGroup
	WHERE AUC.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_WebsitePrimaryAccount
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SET @IsPrimaryAccount = 1
	END

	SELECT DISTINCT AU.IdAppUser
		,AU.Email
		,AU.FirstName
		,AU.LastName
		,AU.IdRecord
		,AU.RecordType
		,AU.ReplyToEmail
		,AU.Active
		,AU.LeadRoutingEnabled
		,AUC.[Name] AS ContextName
		,CP.IdWebsite
	FROM dbo.AppUser AU WITH (NOLOCK)
	INNER JOIN AppUser_Contexts AUC WITH (NOLOCK) ON AUC.IdAppUser = AU.IdAppUser
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON AUC.IdAccount = CP.IdAccount
		AND AUC.IdAccountGroup = CP.IdAccountGroup
	LEFT JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON ACR.IdAppUserContext = AUC.IdAppUserContext
		AND @IsManager = 1
	LEFT JOIN RolePermissions RP WITH (NOLOCK) ON ACR.IdRole = RP.IdRole
		AND @IsManager = 1
	LEFT JOIN @LoginRoles L ON L.IdPermission = RP.IdPermission
		AND @IsManager = 1
	WHERE AU.Active = 'Y'
		AND (
			(CP.IdWebsite = @IdWebsite OR CP.ClientIdWebsite = @IdWebsite)
			AND (
				(
					@IsPrimaryAccount = 1
					AND @ViewNonTeamUsers = 1
					)
				OR @IdAccount = 0
				OR [dbo].[udf_CRM_GetPrimaryAccount](AUC.IdAccountGroup, AUC.IdAccount) = @IdAccount
				OR AU.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			)
		AND (
			@IsManager = 0
			OR L.IdPermission IS NOT NULL
			)
	---To return Not Registered users
	
	UNION ALL
	
	SELECT 0
		,LOWER(CA.AgentEmail)
		,CA.AgentNameFirst
		,CA.AgentNameLast
		,CA.IdAgent
		,2
		,''
		,'N'
		,'N'
		,''
		,CA.IdWebsite
	FROM dbo.AppUser AU WITH (NOLOCK)
	RIGHT JOIN dbo.Cache_Agent CA WITH (NOLOCK) ON AU.IdRecord = CA.Idagent
		AND AU.IdAccountGroup = CA.IdAccountGroup
	WHERE AU.IdRecord IS NULL
		AND (
			CA.IdWebsite = @IdWebsite
			AND (
				(
					@IsPrimaryAccount = 1
					AND @ViewNonTeamUsers = 1
					)
				OR @IdAccount = 0
				OR CA.IdAccount = @IdAccount
				OR CA.AccountHierarchy LIKE @AccountHierarchy + '%'
				)
			)
		AND @IsManager = 0
END

GO

GRANT EXEC
	ON [dbo].usp_Admin_GetUsers
	TO [crm]
