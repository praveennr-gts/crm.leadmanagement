SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE	OR ALTER PROCEDURE [dbo].[usp_CRM_GetOfficesBySearchTerm] @IdWebsite INT
	,@IdRegion INT
	,@SearchTerm VARCHAR(30) = NULL
	,@ResultCount INT = 20
AS
BEGIN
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
	ORDER BY AccountName
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_GetOfficesBySearchTerm]
	TO [crm]