SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetClientOfficeForReassign') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetClientOfficeForReassign
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetClientOfficeForReassign] @IdAppUserContext INT
	,@IdRegion INT = NULL
AS
BEGIN
	DECLARE @IdWebsite INT
		,@IdAccountGroup INT
		,@IdAccount INT
		,@AccountHierarchy NVARCHAR(300)
		,@Alloffice BIT = 0
		,@Clientidwebsite INT

	IF (dbo.udf_IsUserAuthorizedByContext(@IdAppUserContext, 'view-all-offices') = 1)
	BEGIN
		SET @Alloffice = 1
	END

	SELECT @IdAccountGroup = a.IdAccountgroup
		,@IdAccount = a.IdAccount
	FROM Appuser a WITH (NOLOCK)
	INNER JOIN AppUser_Contexts b WITH (NOLOCK) ON a.IdAppUser = b.IdAppuser
	INNER JOIN AppUser_Context_Roles c WITH (NOLOCK) ON b.IdAppUserContext = c.IdAppUserContext
	WHERE C.IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = Idwebsite
		,@Clientidwebsite = ClientIdWebSite
		,@AccountHierarchy = AccountHierarchy
	FROM dbo.Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	DECLARE @RegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)

	INSERT INTO @RegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE A.IdAccountGroup = @IdAccountGroup
		AND B.IdRegion = @IdRegion

	IF (ISNULL(@IdRegion, '') = '')
	BEGIN
		IF (@Alloffice = 1)
		BEGIN
			SELECT DISTINCT 'Office' + ISNULL(' - ' + c.AccountAddress1 + ', ' + c.AccountAddressCity, '') AS AccountName
				,a.IdAccountGroup
				,a.IdAccount
			FROM dbo.Cache_ParentAccounts a
			LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] c ON a.IdAccountGroup = c.IdAccountGroup
				AND a.IdAccount = c.IdAccount
			WHERE (
					a.ClientIdWebSite = @Clientidwebsite
					OR a.IdWebsite = @Clientidwebsite
					)
				AND EXISTS (
					SELECT *
					FROM Cache_Agent
					WHERE IdAccountGroup = a.IdAccountGroup
						AND IdAccount = a.IdAccount
					)
			ORDER BY AccountName
		END
		ELSE
		BEGIN
			SELECT DISTINCT 'Office' + ISNULL(' - ' + c.AccountAddress1 + ', ' + c.AccountAddressCity, '') AS AccountName
				,a.IdAccountGroup
				,a.IdAccount
			FROM dbo.Cache_ParentAccounts a
			LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] c ON a.IdAccountGroup = c.IdAccountGroup
				AND a.IdAccount = c.IdAccount
			WHERE a.IdAccountGroup = @IdAccountGroup
				AND a.AccountHierarchy LIKE @AccountHierarchy + '%'
				AND EXISTS (
					SELECT *
					FROM Cache_Agent
					WHERE IdAccountGroup = a.IdAccountGroup
						AND IdAccount = a.IdAccount
					)
			ORDER BY AccountName
		END
	END
	ELSE
	BEGIN
		SELECT DISTINCT 'Office' + ISNULL(' - ' + c.AccountAddress1 + ', ' + c.AccountAddressCity, '') AS AccountName
			,a.IdAccountGroup
			,a.IdAccount
		FROM dbo.Cache_ParentAccounts a
		LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] c ON a.IdAccountGroup = c.IdAccountGroup
			AND a.IdAccount = c.IdAccount
		LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = a.IdAccountGroup
		WHERE a.IdAccountGroup = @IdAccountGroup
			AND (
				ISNULL(@IdRegion, '') = ''
				OR (
					ISNULL(@IdRegion, '') <> ''
					AND a.AccountHierarchy LIKE AH.AccountHierarchy + '%'
					)
				)
			AND EXISTS (
				SELECT *
				FROM Cache_Agent
				WHERE IdAccountGroup = a.IdAccountGroup
					AND IdAccount = a.IdAccount
				)
		ORDER BY AccountName
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetClientOfficeForReassign
	TO [crm]