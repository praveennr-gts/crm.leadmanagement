SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetBusinessDealsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetBusinessDealsQuickSearchResults
GO

CREATE PROCEDURE usp_CRM_GetBusinessDealsQuickSearchResults ---3,'irina',50
	@IdAppUser INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdRecord
			ELSE NULL
			END
	FROM AppUser
	WHERE IdAppUser = @IdAppUser

	SELECT TOP (@ResultCount) d.AddressDisplay + '(' + ISNULL(ds.NAME, '') + ')' AS Title
		,'' AS Subtitle
		,d.IdDeal AS Id
	FROM deal d
	INNER JOIN DealStatus ds ON d.IdDealStatus = ds.IdDealStatus
	WHERE d.IdAccountGroup = @IdAccountGroup
		AND (
			d.IdAccount = @IdAccount
			OR @IdAccount = 0
			)
		AND d.CreatedBy = ISNULL(@IdAgent, d.CreatedBy)
		AND d.AddressDisplay LIKE '%' + @SearchTerm + '%'
		AND Active = 'Y'
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_GetBusinessDealsQuickSearchResults
	TO [crm]