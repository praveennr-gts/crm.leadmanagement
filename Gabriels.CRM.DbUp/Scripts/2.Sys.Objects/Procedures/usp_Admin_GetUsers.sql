SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Admin_GetUsers') IS NOT NULL
	DROP PROCEDURE usp_Admin_GetUsers
GO

CREATE PROCEDURE [dbo].[usp_Admin_GetUsers] @IdAppUserContext INT
	,@IdRole INT = NULL
	,@IdUserStatus INT = NULL
	,@SearchTerm VARCHAR(128) = NULL
	,@RecordsFrom INT = 0
	,@RecordsTo INT = 10
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 1
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IsPrimaryAccount BIT = 0
		,@IsManager BIT = 0
		,@ViewNonTeamUsers BIT = 1
		,@AccountHierarchy NVARCHAR(200)
		,@RoleLevel INT = 0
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
		,@RoleLevel = ISNULL(R.RoleLevel, 0)
	FROM AppUser_Contexts AUC WITH (NOLOCK)
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON AUC.IdAccount = CP.IdAccount
		AND AUC.IdAccountGroup = CP.IdAccountGroup
	INNER JOIN AppUser_Context_Roles AUCR WITH (NOLOCK) ON AUC.IdAppUserContext = AUCR.IdAppUserContext
	INNER JOIN Roles R WITH (NOLOCK) ON R.IdRole = AUCR.IdRole
	WHERE AUC.IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM Configuration_WebsitePrimaryAccount
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SET @IsPrimaryAccount = 1
	END

	DECLARE @Results TABLE (
		IdAppUser INT
		,Email VARCHAR(200)
		,FirstName VARCHAR(100)
		,LastName VARCHAR(100)
		,IdRecord VARCHAR(50)
		,RecordType INT
		,ReplyToEmail VARCHAR(200)
		,IdUserStatus INT
		,ContextName VARCHAR(200)
		,IdWebsite INT
		)

	INSERT INTO @Results (
		IdAppUser
		,Email
		,FirstName
		,LastName
		,IdRecord
		,RecordType
		,ReplyToEmail
		,IdUserStatus
		,ContextName
		,IdWebsite
		)
	SELECT DISTINCT AU.IdAppUser
		,AU.Email
		,AU.FirstName
		,AU.LastName
		,AU.IdRecord
		,AU.RecordType
		,AU.ReplyToEmail
		,CASE 
			WHEN AU.Active = 'Y'
				THEN 1
			ELSE 0
			END
		,AUC.[Name] AS ContextName
		,CP.IdWebsite
	FROM dbo.AppUser AU WITH (NOLOCK)
	INNER JOIN AppUser_Contexts AUC WITH (NOLOCK) ON AUC.IdAppUser = AU.IdAppUser
		AND AUC.IsDefault = 1
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON AUC.IdAccount = CP.IdAccount
		AND AUC.IdAccountGroup = CP.IdAccountGroup
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON ACR.IdAppUserContext = AUC.IdAppUserContext
	INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
	LEFT JOIN RolePermissions RP WITH (NOLOCK) ON ACR.IdRole = RP.IdRole
		AND @IsManager = 1
	LEFT JOIN @LoginRoles L ON L.IdPermission = RP.IdPermission
		AND @IsManager = 1
	WHERE AU.Active = CASE 
			WHEN @IdUserStatus = 0
				THEN 'N'
			WHEN @IdUserStatus = 1
				THEN 'Y'
			WHEN @IdUserStatus = 2
				THEN 'U'
			ELSE AU.Active
			END
		AND (
			(
				CP.IdWebsite = @IdWebsite
				OR CP.ClientIdWebsite = @IdWebsite
				)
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
		AND (
			@RoleLevel = 0
			OR R.RoleLevel < @RoleLevel
			OR ISNULL(R.RoleLevel, '') = ''
			)
		AND R.IdRole = ISNULL(@IdRole, R.IdRole)
		AND 1 = CASE 
			WHEN ISNULL(@SearchTerm, '') = ''
				THEN 1
			WHEN AU.FirstName + ' ' + AU.LastName LIKE '%' + @SearchTerm + '%'
				THEN 1
			WHEN AU.Email LIKE '%' + @SearchTerm + '%'
				THEN 1
			WHEN R.RoleName LIKE '%' + @SearchTerm + '%'
				THEN 1
			ELSE 0
			END
		AND AUC.IdAppUserContext <> @IdAppUserContext
	---To return Not Registered users
	
	UNION ALL
	
	SELECT 0
		,LOWER(CA.AgentEmail)
		,CA.AgentNameFirst
		,CA.AgentNameLast
		,CA.IdAgent
		,2
		,''
		,2
		,''
		,CA.IdWebsite
	FROM dbo.AppUser AU WITH (NOLOCK)
	RIGHT JOIN dbo.Cache_Agent CA WITH (NOLOCK) ON AU.IdRecord = CA.Idagent
		AND AU.IdAccountGroup = CA.IdAccountGroup
	LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.RegionIdWebsite = CA.IdWebsite
		AND CCRM.CorpIdWebsite = @IdWebsite
	WHERE AU.IdRecord IS NULL
		AND (
			(
				CA.IdWebsite = @IdWebsite
				OR CCRM.RegionIdWebsite IS NOT NULL
				)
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
		AND ISNULL(@IdRole, '') = ''
		AND (
			@IdUserStatus IS NULL
			OR @IdUserStatus = 2
			)
		AND 1 = CASE 
			WHEN ISNULL(@SearchTerm, '') = ''
				THEN 1
			WHEN CA.AgentNameFirst + ' ' + CA.AgentNameLast LIKE '%' + @SearchTerm + '%'
				THEN 1
			WHEN CA.AgentEmail LIKE '%' + @SearchTerm + '%'
				THEN 1
			ELSE 0
			END;

	WITH CTEResults
	AS (
		SELECT IdAppUser
			,Email
			,FirstName
			,LastName
			,IdRecord
			,RecordType
			,ReplyToEmail
			,IdUserStatus
			,ContextName
			,IdWebsite
			,ROW_NUMBER() OVER (
				ORDER BY CASE 
						WHEN @OrderAscending = 1
							THEN CASE 
									WHEN @OrderBy = 'LastName'
										THEN LastName
									WHEN @OrderBy = 'Email'
										THEN Email
									WHEN @OrderBy = 'Status'
										THEN CAST(IdUserStatus AS VARCHAR)
									WHEN @OrderBy = 'context'
										THEN ContextName
									ELSE FirstName
									END
						END ASC
					,CASE 
						WHEN @OrderAscending = 0
							THEN CASE 
									WHEN @OrderBy = 'LastName'
										THEN LastName
									WHEN @OrderBy = 'Email'
										THEN Email
									WHEN @OrderBy = 'Status'
										THEN CAST(IdUserStatus AS VARCHAR)
									WHEN @OrderBy = 'context'
										THEN ContextName
									ELSE FirstName
									END
						END DESC
				) AS RowNumber
		FROM @Results
		)
	SELECT *
	FROM CTEResults WITH (NOLOCK)
	WHERE RowNumber BETWEEN @RecordsFrom
			AND @RecordsTo
	ORDER BY RowNumber;

	SELECT Count(*) AS TotalResults
	FROM @Results
END
GO

GRANT EXEC
	ON [dbo].usp_Admin_GetUsers
	TO [crm]