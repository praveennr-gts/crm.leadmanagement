SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetOfficesBySearchTerm] @IdWebsite INT
	,@IdRegion INT = NULL
	,@SearchTerm VARCHAR(30) = NULL
	,@ResultCount INT = 20
	,@IdAppUserContext INT = NULL
AS
BEGIN
	DECLARE @RegionAccountHierarchy TABLE (
		AccountHierarchy NVARCHAR(300)
		,IdAccountGroup INT
		)
	DECLARE @IsAdmin BIT = 0
		,@IdAccountgroup INT
		,@IdAccount INT

	SELECT @IdAccountgroup = IdAccountgroup
		,@IdAccount = IdAccount
	FROM AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext

	IF EXISTS (
			SELECT TOP 1 1
			FROM AppUser_Contexts
			WHERE IdAppUserContext = @IdAppUserContext
				AND RecordType = 3
			)
	BEGIN
		SET @IsAdmin = 1
	END

	INSERT INTO @RegionAccountHierarchy (
		AccountHierarchy
		,IdAccountGroup
		)
	SELECT A.AccountHierarchy
		,A.IdAccountGroup
	FROM Cache_ParentAccounts A WITH (NOLOCK)
	INNER JOIN RegionAccountsLink B ON A.IdAccountGroup = B.IdAccountGroup
		AND A.IdAccount = B.IdAccount
	WHERE B.IdRegion = @IdRegion

	SELECT DISTINCT TOP (@ResultCount) CASE 
			WHEN LEN(ISNULL(c.AccountAddress1, '')) = 0
				THEN ISNULL(c.AccountAddressCity, a.AccountName)
			ELSE ISNULL(c.AccountAddress1 + ', ' + c.AccountAddressCity, a.AccountName)
			END AS [AccountName]
		,a.IdAccount
	FROM dbo.Cache_ParentAccounts a
	LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] c ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = a.IdAccountGroup
	LEFT JOIN vw_AppUser_AppUserContexts va ON a.IdAccountGroup = va.IdAccountGroup
		AND a.IdAccount = va.IdAccount
	WHERE a.IdWebsite = @IdWebsite
		AND (
			ISNULL(@IdRegion, '') = ''
			OR (
				ISNULL(@IdRegion, '') <> ''
				AND a.AccountHierarchy LIKE AH.AccountHierarchy + '%'
				)
			)
		AND (
			ISNULL(@SearchTerm, '') = ''
			OR c.AccountAddress1 LIKE '%' + @SearchTerm + '%'
			OR c.AccountAddressCity LIKE '%' + @SearchTerm + '%'
			OR a.AccountName LIKE '%' + @SearchTerm + '%'
			)
		AND (
			ISNULL(@IdAppUserContext, '') = ''
			OR @IsAdmin = 1
			OR va.IdAppUserContext = @IdAppUserContext
			)
	ORDER BY AccountName
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetOfficesBySearchTerm
	TO [crm]