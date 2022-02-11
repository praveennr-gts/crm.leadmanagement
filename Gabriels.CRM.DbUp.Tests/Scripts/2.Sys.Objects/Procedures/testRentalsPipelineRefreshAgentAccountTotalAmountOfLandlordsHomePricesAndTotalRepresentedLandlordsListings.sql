USE [CRM_Dev_UnitTests]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [TestDashBoardRentalsPipelineRefresh].[test Rentals Pipeline Refresh Agent Account TotalAmountOfLandlordsHomePrices AND TotalRepresentedLandlordsListings]
AS
BEGIN
	--ARRANGE
	DROP TABLE IF EXISTS Actual;
	DROP TABLE IF EXISTS Expected;
		
	EXEC tSQLt.FakeTable @TableName = 'Contact'
		,@Identity = 1
		,@Defaults = 1;

	EXEC tSQLt.FakeTable @TableName = 'Lead'
		,@Identity = 1
		,@Defaults = 1;

	EXEC tSQLt.FakeTable @TableName = 'ContactTypes'
		,@Identity = 0
		,@Defaults = 0;

	EXEC tSQLt.FakeTable @TableName = 'LandlordListingPreference'
		,@Identity = 1
		,@Defaults = 0;

	EXEC tSQLt.FakeTable @TableName = 'ListingDetails_MarketPulse'
		,@Identity = 0
		,@Defaults = 0;

	EXEC tSQLt.FakeTable @TableName = 'Listing_PocketListing'
		,@Identity = 1
		,@Defaults = 1;

	EXEC tSQLt.FakeTable @TableName = 'Cache_RentalsPipelineInfo'
		,@Identity = 0
		,@Defaults = 0;

	DECLARE @IdAgent NVARCHAR(50) = '537-aux0000001'
		,@IdAccount INT = 537
		,@IdAccountGroup INT = 526
		,@IdContactStatus INT = 10
		,@AccountHierarchy NVARCHAR(50) = '526/526/1/2/537'
		,@TotalAmountOfRentersBudgets DECIMAL(14, 2) = 0.00
		,@TotalRepresentedRenters INT = 0
		,@TotalAmountOfLandlordsHomePrices DECIMAL(14, 2) = 0.00
		,@TotalRepresentedLandlordsListings INT = 0
		,@TotalAmountOfLandlordsPocketListingPrices DECIMAL(14, 2) = 0.00
		,@TotalRepresentedLandlordsPocketListings INT = 0
		,@TotalAmountOfPendingHomeSalesForRenters DECIMAL(14, 2) = 0.00
		,@TotalPendingSalesForRenters INT = 0
		,@TotalAmountOfPendingHomeSalesForLandlords DECIMAL(14, 2) = 0.00
		,@TotalPendingSalesForLandlords INT = 0
		,@TotalAmountOfClosedHomeSalesForRenters DECIMAL(14, 2) = 0.00
		,@TotalClosedListingsForRenters INT = 0
		,@TotalAmountOfClosedHomeSalesForLandlords DECIMAL(14, 2) = 0.00
		,@TotalClosedListingsForLandlords INT = 0
		,@Commission DECIMAL(14, 2) = 0.00
		,@TotalLandlordsWithListings INT = 0

	SELECT IdContactType
		,CASE 
			WHEN NAME = 'Renter'
				THEN 'R'
			ELSE 'L'
			END AS ContactType
	INTO #BuyerType
	FROM dbo.Contact_ContactTypes WITH (NOLOCK)
	WHERE NAME IN (
			'Renter'
			,'Landlord'
			)

	SET IDENTITY_INSERT Contact ON;

	INSERT INTO contact (
		IdContact
		,IdAgent
		,IdAccount
		,IdAccountGroup
		,DateCreated
		,Active
		,SubscribedToEmails
		,FirstName
		,LastName
		,IdContactStatus
		,AccountHierarchy
		)
	SELECT 1
		,@IdAgent
		,@IdAccount
		,@IdAccountGroup
		,GETDATE()
		,1
		,1
		,'Test'
		,'unit1'
		,@IdContactStatus
		,@AccountHierarchy
	
	UNION
	
	SELECT 2
		,@IdAgent
		,@IdAccount
		,@IdAccountGroup
		,GETDATE()
		,1
		,1
		,'Test'
		,'unit2'
		,@IdContactStatus
		,@AccountHierarchy

	SET IDENTITY_INSERT Contact OFF;

	INSERT INTO ContactTypes (
		IdContact
		,IdContactType
		)
	SELECT 1
		,7
	
	UNION
	
	SELECT 2
		,7

	SET IDENTITY_INSERT Lead ON;

	INSERT INTO Lead (
		IdLead
		,IdWebsite
		,IdContact
		,IdLeadStatus
		)
	SELECT 1
		,526
		,1
		,10
	
	UNION
	
	SELECT 2
		,526
		,1
		,10

	SET IDENTITY_INSERT Lead OFF;

	INSERT INTO LandlordListingPreference (
	IdContact
	,Address1
	,Country
	,City
	,Zip
	,Bedrooms
	,Bathrooms
	,MaxPrice
	)
	SELECT 1
		,'Test Address1'
		,'TestCountry1'
		,'TestCity1'
		,'1111111'
		,1
		,1
		,129.00

	UNION

	SELECT 2
		,'Test Address2'
		,'TestCountry2'
		,'TestCity2'
		,'2222222'
		,2
		,2
		,149.00

	SELECT a.Idcontact
		,ISNULL(d.MaxPrice, 0) AS 'Budget'
	INTO #LandLordContacts
	FROM dbo.Contact a WITH (NOLOCK)
	INNER JOIN dbo.ContactTypes b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN dbo.#BuyerType c WITH (NOLOCK) ON b.IdContactType = c.IdContactType
	INNER JOIN dbo.LandlordListingPreference d WITH (NOLOCK) ON a.IdContact = d.IdContact
	WHERE a.IdAccountGroup = @IdAccountGroup
		AND a.IdAccount = @IdAccount
		AND a.Active = 1
		AND c.ContactType = 'L'
		AND a.IdAgent = @IdAgent


	SELECT @TotalAmountOfLandlordsHomePrices = SUM(ISNULL(Budget, 0))
	FROM dbo.#LandLordContacts WITH (NOLOCK)

	CREATE TABLE [dbo].[Actual] (
		[IdWebsite] INT
		,[IdAgent] VARCHAR(50)
		,[IdAccountGroup] INT
		,[IdAccount] INT
		,[StartDate] DATETIME
		,[EndDate] DATETIME
		,[TotalAmountOfRentersBudgets] DECIMAL(14, 2)
		,TotalRepresentedRenters INT
		,TotalAmountOfLandlordsHomePrices DECIMAL(14, 2)
		,TotalRepresentedLandlordsListings INT
		,TotalAmountOfLandlordsPocketListingPrices DECIMAL(14, 2)
		,TotalRepresentedLandlordsPocketListings INT
		,TotalAmountOfPendingHomeSalesForRenters DECIMAL(14, 2)
		,TotalPendingSalesForRenters INT
		,TotalAmountOfPendingHomeSalesForLandlords DECIMAL(14, 2)
		,TotalPendingSalesForLandlords INT
		,TotalAmountOfClosedHomeSalesForRenters DECIMAL(14, 2)
		,TotalClosedListingsForRenters INT
		,TotalAmountOfClosedHomeSalesForLandlords DECIMAL(14, 2)
		,TotalClosedListingsForLandlords INT
		,Commission DECIMAL(14, 2)
		,[AccountHierarchy] NVARCHAR(800)
		,TotalLandlordsWithListings INT
		)

	CREATE TABLE [dbo].[Expected] (
		[IdWebsite] INT
		,[IdAgent] VARCHAR(50)
		,[IdAccountGroup] INT
		,[IdAccount] INT
		,[StartDate] DATETIME
		,[EndDate] DATETIME
		,TotalAmountOfRentersBudgets DECIMAL(14, 2)
		,TotalRepresentedRenters INT
		,TotalAmountOfLandlordsHomePrices DECIMAL(14, 2)
		,TotalRepresentedLandlordsListings INT
		,TotalAmountOfLandlordsPocketListingPrices DECIMAL(14, 2)
		,TotalRepresentedLandlordsPocketListings INT
		,TotalAmountOfPendingHomeSalesForRenters DECIMAL(14, 2)
		,TotalPendingSalesForRenters INT
		,TotalAmountOfPendingHomeSalesForLandlords DECIMAL(14, 2)
		,TotalPendingSalesForLandlords INT
		,TotalAmountOfClosedHomeSalesForRenters DECIMAL(14, 2)
		,TotalClosedListingsForRenters INT
		,TotalAmountOfClosedHomeSalesForLandlords DECIMAL(14, 2)
		,TotalClosedListingsForLandlords INT
		,Commission DECIMAL(14, 2)
		,[AccountHierarchy] NVARCHAR(800)
		,TotalLandlordsWithListings INT
		)

	DECLARE @StartDate DATETIME
		,@EndDate DATETIME

	SET @StartDate = DATEADD(yy, DATEDIFF(yy, 0, GETDATE()), 0)
	SET @EndDate = DATEADD(yy, DATEDIFF(yy, 0, GETDATE()) + 1, - 1)

	INSERT INTO Expected (
		IdWebsite
		,IdAgent
		,IdAccountGroup
		,IdAccount
		,StartDate
		,EndDate
		,TotalAmountOfRentersBudgets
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
		,AccountHierarchy
		,TotalLandlordsWithListings
		)
	SELECT 526
		,@IdAgent
		,@IdAccountGroup
		,@IdAccount
		,@StartDate
		,@EndDate
		,@TotalAmountOfRentersBudgets
		,@TotalRepresentedRenters
		,@TotalAmountOfLandlordsHomePrices
		,@TotalRepresentedLandlordsListings
		,@TotalAmountOfLandlordsPocketListingPrices
		,@TotalRepresentedLandlordsPocketListings
		,@TotalAmountOfPendingHomeSalesForRenters
		,@TotalPendingSalesForRenters
		,@TotalAmountOfPendingHomeSalesForLandlords
		,@TotalPendingSalesForLandlords
		,@TotalAmountOfClosedHomeSalesForRenters
		,@TotalClosedListingsForRenters
		,@TotalAmountOfClosedHomeSalesForLandlords
		,@TotalClosedListingsForLandlords
		,@Commission
		,@AccountHierarchy
		,@TotalLandlordsWithListings

	EXEC usp_CRM_RefreshRentalsPipelineInfo @IdAppUserContext = 930
		,@StartDate = @StartDate
		,@EndDate = @EndDate;

	INSERT INTO Actual (
		IdWebsite
		,IdAgent
		,IdAccountGroup
		,IdAccount
		,StartDate
		,EndDate
		,TotalAmountOfRentersBudgets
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
		,AccountHierarchy
		,TotalLandlordsWithListings
		)
	SELECT IdWebsite
		,IdAgent
		,IdAccountGroup
		,IdAccount
		,StartDate
		,EndDate
		,ISNULL(TotalAmountOfRentersBudgets,0.00)
		,ISNULL(TotalRepresentedRenters,0)
		,ISNULL(TotalAmountOfLandlordsHomePrices,0.00)
		,ISNULL(TotalRepresentedLandlordsListings,0)
		,ISNULL(TotalAmountOfLandlordsPocketListingPrices,0.00)
		,ISNULL(TotalRepresentedLandlordsPocketListings,0)
		,ISNULL(TotalAmountOfPendingHomeSalesForRenters,0.00)
		,ISNULL(TotalPendingSalesForRenters,0)
		,ISNULL(TotalAmountOfPendingHomeSalesForLandlords,0.00)
		,ISNULL(TotalPendingSalesForLandlords,0)
		,ISNULL(TotalAmountOfClosedHomeSalesForRenters,0.00)
		,ISNULL(TotalClosedListingsForRenters,0)
		,ISNULL(TotalAmountOfClosedHomeSalesForLandlords,0.00)
		,ISNULL(TotalClosedListingsForLandlords,0)
		,ISNULL(Commission,0.00)
		,AccountHierarchy
		,ISNULL(TotalLandlordsWithListings,0)
	FROM Cache_RentalsPipelineInfo
	WHERE StartDate = @StartDate
		AND EndDate = @EndDate
		AND IdAgent = @IdAgent

	--ASSERT
	EXEC tSQLt.AssertEqualsTable 'expected'
		,'actual';
END
GO