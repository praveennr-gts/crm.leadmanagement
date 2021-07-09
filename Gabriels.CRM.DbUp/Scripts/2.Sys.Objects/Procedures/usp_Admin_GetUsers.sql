SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_Admin_GetUsers] @IdAppUserContext INT
	,@IdRole INT = NULL
	,@IdUserStatus INT = NULL
	,@SearchTerm VARCHAR(128) = NULL
	,@RecordsFrom INT = 0
	,@RecordsTo INT = 10
	,@OrderBy NVARCHAR(64) = NULL
	,@OrderAscending BIT = 1
	,@IdCompany INT = NULL
	,@IdOffice INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	DECLARE @IdWebsite INT
		,@IdAccount INT
		,@IdAccountGroup INT
		,@IsPrimaryAccount BIT = 0
		,@IsManager BIT = 0
		,@ViewNonTeamUsers BIT = 1
		,@AccountHierarchy NVARCHAR(200)
		,@RoleLevel INT = 0
	DECLARE @LoginRoles TABLE (IdPermission INT)
	DECLARE @AccountHierarchyMatch TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)
	DECLARE @AccountMatch TABLE (
		IdAccount INT
		,IdAccountGroup INT
		)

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

	IF @IdCompany IS NOT NULL
	BEGIN
		INSERT INTO @AccountHierarchyMatch (
			AccountHierarchy
			,IdAccountGroup
			)
		SELECT A.AccountHierarchy
			,A.IdAccountGroup
		FROM Cache_ParentAccounts A WITH (NOLOCK)
		INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
			AND A.IdAccount = B.IdAccount
		WHERE A.IdAccountGroup = @IdAccountGroup
			AND B.IdRegion = @IdCompany

		IF EXISTS (
				SELECT TOP 1 1
				FROM Regions
				WHERE IdRegion = @IdCompany
					AND RegionIdWebsite IS NOT NULL
				)
		BEGIN
			INSERT INTO @AccountMatch (
				IdAccount
				,IdAccountGroup
				)
			SELECT A.IdAccount
				,A.IdAccountGroup
			FROM Cache_ParentAccounts A WITH (NOLOCK)
			INNER JOIN @AccountHierarchyMatch B ON A.IdAccountGroup = b.IdAccountGroup
				AND A.AccountHierarchy LIKE B.AccountHierarchy + '/%'
			LEFT JOIN RegionAccountsLink C ON A.IdAccount = C.IdAccount
			WHERE C.IdAccount IS NULL
			
			UNION
			
			SELECT IdAccount
				,IdAccountGroup
			FROM RegionAccountsLink
			WHERE IdRegion = @IdCompany
		END
		ELSE
		BEGIN
			INSERT INTO @AccountMatch (
				IdAccount
				,IdAccountGroup
				)
			SELECT A.IdAccount
				,A.IdAccountGroup
			FROM Cache_ParentAccounts A WITH (NOLOCK)
			INNER JOIN @AccountHierarchyMatch B ON A.IdAccountGroup = b.IdAccountGroup
				AND A.AccountHierarchy LIKE B.AccountHierarchy + '%'
		END
	END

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
		,IdAgent VARCHAR(50)
		,RecordType INT
		,ReplyToEmail VARCHAR(200)
		,IdUserStatus INT
		,ContextName VARCHAR(200)
		,IdWebsite INT
		,Company VARCHAR(200)
		,Office VARCHAR(200)
		)

	INSERT INTO @Results (
		IdAppUser
		,Email
		,FirstName
		,LastName
		,IdAgent
		,RecordType
		,ReplyToEmail
		,IdUserStatus
		,ContextName
		,IdWebsite
		,Company
		,Office
		)
	SELECT DISTINCT AUC.IdAppUser
		,AUC.Email
		,AUC.FirstName
		,AUC.LastName
		,AUC.IdAgent
		,AUC.RecordType
		,AUC.ReplyToEmail
		,CASE 
			WHEN AUC.Active = 'Y'
				THEN 1
			ELSE 0
			END
		,AUC.ContextName AS ContextName
		,CP.IdWebsite
		,ISNULL(RAL.AcccountRegionName, RE.RegionName)
		,CASE 
			WHEN LEN(ISNULL(c.AccountAddress1, '')) = 0
				THEN ISNULL(c.AccountAddressCity, cp.AccountName)
			ELSE ISNULL(c.AccountAddress1 + ', ' + c.AccountAddressCity, cp.AccountName)
			END AS [AccountName]
	FROM dbo.vw_AppUser_AppUserContexts AUC
	INNER JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON AUC.IdAccount = CP.IdAccount
		AND AUC.IdAccountGroup = CP.IdAccountGroup
	LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] c ON cp.IdAccountGroup = c.IdAccountGroup
		AND cp.IdAccount = c.IdAccount
	INNER JOIN AppUser_Context_Roles ACR WITH (NOLOCK) ON ACR.IdAppUserContext = AUC.IdAppUserContext
	INNER JOIN Roles R WITH (NOLOCK) ON ACR.IdRole = R.IdRole
	LEFT JOIN RolePermissions RP WITH (NOLOCK) ON ACR.IdRole = RP.IdRole
		AND @IsManager = 1
	LEFT JOIN @LoginRoles L ON L.IdPermission = RP.IdPermission
		AND @IsManager = 1
	LEFT JOIN Regions RE WITH (NOLOCK) ON CP.ClientIdWebSite = RE.RegionIdWebsite
	LEFT JOIN RegionAccountsLink RAL WITH (NOLOCK) ON CP.IdAccountGroup = RAL.IdAccountGroup
		AND CP.IdAccount = RAL.IdAccount
	LEFT JOIN @AccountMatch AM ON CP.IdAccountGroup = AM.IdAccountGroup
		AND CP.IdAccount = AM.IdAccount
		AND @IdCompany IS NOT NULL
	WHERE AUC.Active = CASE 
			WHEN @IdUserStatus = 0
				THEN 'N'
			WHEN @IdUserStatus = 1
				THEN 'Y'
			WHEN @IdUserStatus = 2
				THEN 'U'
			ELSE AUC.Active
			END
		AND AUC.DefaultContext = 1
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
				OR AUC.AccountHierarchy LIKE @AccountHierarchy + '%'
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
			WHEN AUC.FirstName + ' ' + AUC.LastName LIKE '%' + @SearchTerm + '%'
				THEN 1
			WHEN AUC.Email LIKE '%' + @SearchTerm + '%'
				THEN 1
			WHEN R.RoleName LIKE '%' + @SearchTerm + '%'
				THEN 1
			ELSE 0
			END
		AND AUC.IdAppUserContext <> @IdAppUserContext
		AND (
			@IdOffice IS NULL
			OR CP.IdAccount = @IdOffice
			)
		AND (
			@IdCompany IS NULL
			OR AM.IdAccount IS NOT NULL
			)
	---To return Not Registered users    
	
	UNION ALL
	
	SELECT 0
		,CASE 
			WHEN CA.IdWebsite = 561
				THEN LOWER(SUBSTRING(CA.AgentEmail, 1, CHARINDEX('@', CA.AgentEmail) - 1) + '@sothebysrealty.com')
			ELSE LOWER(CA.AgentEmail)
			END AgentEmail
		,CA.AgentNameFirst
		,CA.AgentNameLast
		,CA.IdAgent
		,2
		,''
		,2
		,''
		,CA.IdWebsite
		,ISNULL(RAL.AcccountRegionName, RE.RegionName)
		,CASE 
			WHEN LEN(ISNULL(c.AccountAddress1, '')) = 0
				THEN ISNULL(c.AccountAddressCity, cp.AccountName)
			ELSE ISNULL(c.AccountAddress1 + ', ' + c.AccountAddressCity, cp.AccountName)
			END AS [AccountName]
	FROM dbo.AppUser_Contexts AU WITH (NOLOCK)
	RIGHT JOIN dbo.Cache_Agent CA WITH (NOLOCK) ON AU.IdAgent = CA.IdAgent
		AND AU.IdAccountGroup = CA.IdAccountGroup
	LEFT JOIN Configuration_CorpRegionWebsiteMapping CCRM ON CCRM.RegionIdWebsite = CA.IdWebsite
		AND CCRM.CorpIdWebsite = @IdWebsite
	LEFT JOIN Cache_ParentAccounts CP WITH (NOLOCK) ON CA.IdAccount = CP.IdAccount
		AND CA.IdAccountGroup = CP.IdAccountGroup
	LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] c ON cp.IdAccountGroup = c.IdAccountGroup
		AND cp.IdAccount = c.IdAccount
	LEFT JOIN Regions RE WITH (NOLOCK) ON CP.ClientIdWebSite = RE.RegionIdWebsite
	LEFT JOIN RegionAccountsLink RAL WITH (NOLOCK) ON CP.IdAccountGroup = RAL.IdAccountGroup
		AND CP.IdAccount = RAL.IdAccount
	LEFT JOIN @AccountMatch AM ON CP.IdAccountGroup = AM.IdAccountGroup
		AND CP.IdAccount = AM.IdAccount
		AND @IdCompany IS NOT NULL
	WHERE AU.IdAgent IS NULL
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
			END
		AND (
			@IdOffice IS NULL
			OR CP.IdAccount = @IdOffice
			)
		AND (
			@IdCompany IS NULL
			OR AM.IdAccount IS NOT NULL
			);

	WITH CTEResults
	AS (
		SELECT IdAppUser
			,Email
			,FirstName
			,LastName
			,IdAgent IdRecord
			,RecordType
			,ReplyToEmail
			,IdUserStatus
			,ContextName
			,IdWebsite
			,Company
			,Office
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
									WHEN @OrderBy = 'Company'
										THEN Company
									WHEN @OrderBy = 'Office'
										THEN Office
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
									WHEN @OrderBy = 'Company'
										THEN Company
									WHEN @OrderBy = 'Office'
										THEN Office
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
	ON [dbo].[usp_Admin_GetUsers]
	TO [crm]