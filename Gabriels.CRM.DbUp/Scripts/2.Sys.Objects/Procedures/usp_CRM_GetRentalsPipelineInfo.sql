SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_GetRentalsPipelineInfo') IS NOT NULL
	DROP PROCEDURE usp_CRM_GetRentalsPipelineInfo
GO

CREATE PROCEDURE [dbo].[usp_CRM_GetRentalsPipelineInfo] @IdAppUserContext INT
	,@StartDate DATETIME
	,@EndDate DATETIME
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50) = NULL
		,@IdAppUser INT
		,@IdWebsite INT
		,@AccountHierarchy VARCHAR(400)

	SELECT @IdAccountGroup = b.IdAccountGroup
		,@IdAccount = dbo.udf_CRM_GetPrimaryAccount(a.IdAccountGroup, a.IdAccount)
		,@IdAgent = CASE 
			WHEN b.RecordType = 2
				THEN IdRecord
			ELSE NULL
			END
		,@AccountHierarchy = b.AccountHierarchy
	FROM dbo.AppUser_Contexts a WITH (NOLOCK)
	INNER JOIN dbo.AppUser b WITH (NOLOCK) ON a.IdAppUser = b.IdAppUser
	WHERE a.IdAppUserContext = @IdAppUserContext

	SELECT @IdWebsite = IdWebsite
	FROM dbo.Cache_ParentAccounts WITH (NOLOCK)
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Cache_RentalsPipelineInfo
			WHERE IdWebsite = @IdWebsite
				AND IdAccountGroup = @IdAccountGroup
				AND (
					(
						IdAccount = @IdAccount
						AND ISNULL(@IdAgent, '') != ''
						)
					OR AccountHierarchy = @AccountHierarchy
					)
				AND IdAgent = ISNULL(@IdAgent, '')
				AND StartDate = @StartDate
				AND EndDate = @EndDate
				AND Convert(DATE, DateAdded) = Convert(DATE, GetDate())
			)
	BEGIN
		EXEC [usp_CRM_RefreshRentalsPipelineInfo] @IdAppUserContext = @IdAppUserContext
			,@StartDate = @StartDate
			,@EndDate = @EndDate

		SELECT TotalAmountOfRentersBudgets
			,TotalRepresentedRenters
			,TotalAmountOfLandlordsHomePrices
			,TotalRepresentedLandlordsListings
			,TotalAmountOfLandlordsPocketListingPrices
			,TotalRepresentedLandlordsPocketListings
			,TotalAmountOfPendingHomeSalesForRenters
			,TotalPendingSalesForRenters
			,TotalAmountOfPendingHomeSalesForLandlords
			,TotalPendingSalesForLandlords
			,TotalAmountOfClosedHomeSalesForRenters
			,TotalClosedListingsForRenters
			,TotalAmountOfClosedHomeSalesForLandlords
			,TotalClosedListingsForLandlords
			,Commission
		FROM Cache_RentalsPipelineInfo
		WHERE IdWebsite = @IdWebsite
			AND IdAccountGroup = @IdAccountGroup
			AND (
					(
						IdAccount = @IdAccount
						AND ISNULL(@IdAgent, '') != ''
						)
					OR AccountHierarchy = @AccountHierarchy
					)
			AND IdAgent = ISNULL(@IdAgent, '')
			AND StartDate = @StartDate
			AND EndDate = @EndDate
			AND Convert(DATE, DateAdded) = Convert(DATE, GetDate())

		DELETE
		FROM Cache_RentalsPipelineInfo
		WHERE IdWebsite = @IdWebsite
			AND IdAccountGroup = @IdAccountGroup
			AND (
					(
						IdAccount = @IdAccount
						AND ISNULL(@IdAgent, '') != ''
						)
					OR AccountHierarchy = @AccountHierarchy
					)
			AND IdAgent = ISNULL(@IdAgent, '')
			AND Convert(DATE, DateAdded) <> Convert(DATE, GetDate())
	END
	ELSE
		SELECT TotalAmountOfRentersBudgets
			,TotalRepresentedRenters
			,TotalAmountOfLandlordsHomePrices
			,TotalRepresentedLandlordsListings
			,TotalAmountOfLandlordsPocketListingPrices
			,TotalRepresentedLandlordsPocketListings
			,TotalAmountOfPendingHomeSalesForRenters
			,TotalPendingSalesForRenters
			,TotalAmountOfPendingHomeSalesForLandlords
			,TotalPendingSalesForLandlords
			,TotalAmountOfClosedHomeSalesForRenters
			,TotalClosedListingsForRenters
			,TotalAmountOfClosedHomeSalesForLandlords
			,TotalClosedListingsForLandlords
			,Commission
		FROM Cache_RentalsPipelineInfo
		WHERE IdWebsite = @IdWebsite
			AND IdAccountGroup = @IdAccountGroup
			AND (
					(
						IdAccount = @IdAccount
						AND ISNULL(@IdAgent, '') != ''
						)
					OR AccountHierarchy = @AccountHierarchy
					)
			AND IdAgent = ISNULL(@IdAgent, '')
			AND StartDate = @StartDate
			AND EndDate = @EndDate
			AND Convert(DATE, DateAdded) = Convert(DATE, GetDate())
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_GetRentalsPipelineInfo
	TO [crm]