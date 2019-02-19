SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetBusinessDealsQuickSearchResults') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetBusinessDealsQuickSearchResults
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetBusinessDealsQuickSearchResults] @IdAppUser INT
	,@SearchTerm VARCHAR(30)
	,@ResultCount INT = 5
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(30)
		,@IdWebsite INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = CASE 
			WHEN Recordtype = 2
				THEN IdRecord
			ELSE NULL
			END
	FROM AppUser WITH (NOLOCK)
	WHERE IdAppUser = @IdAppUser

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT *
	INTO #Configuration_DealStatuses
	FROM Configuration_DealStatuses WITH (NOLOCK)
	WHERE 1 = 0

	IF EXISTS (
			SELECT 1
			FROM Configuration_DealStatuses WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
		INSERT INTO #Configuration_DealStatuses
		SELECT *
		FROM Configuration_DealStatuses WITH (NOLOCK)
		WHERE IdWebsite = @IdWebsite
	ELSE
		INSERT INTO #Configuration_DealStatuses
		SELECT *
		FROM Configuration_DealStatuses WITH (NOLOCK)
		WHERE IdWebsite = 0

	SELECT TOP (@ResultCount) d.AddressDisplay AS Title
		,ISNULL(ds.NAME, '') AS Subtitle
		,d.IdDeal AS Id
	FROM deal d WITH (NOLOCK)
	INNER JOIN #Configuration_DealStatuses ds ON d.IdDealStatus = ds.IdDealStatus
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