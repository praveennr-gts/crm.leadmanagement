SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_GetOfficesBySearchTerm] @IdWebsite INT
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

	SELECT DISTINCT TOP (@ResultCount) 'Office' + ISNULL(' - ' + c.AccountAddress1 + ', ' + c.AccountAddressCity, '') AS [AccountName]
		,a.IdAccount
	FROM dbo.Cache_ParentAccounts a
	INNER JOIN Brokers_ManuallyEntered b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	LEFT JOIN [dbo].[Cache_Accounts_LocationInfo] c ON a.IdAccountGroup = c.IdAccountGroup
		AND a.IdAccount = c.IdAccount
	LEFT JOIN @RegionAccountHierarchy AH ON AH.IdAccountGroup = a.IdAccountGroup
	WHERE a.IdWebsite = @IdWebsite
		AND b.BrokerActive = 1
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
			)
	ORDER BY AccountName
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetOfficesBySearchTerm
	TO [crm]