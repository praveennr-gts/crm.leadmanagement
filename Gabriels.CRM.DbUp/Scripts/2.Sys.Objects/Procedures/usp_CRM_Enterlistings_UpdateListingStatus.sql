SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE dbo.[usp_CRM_Enterlistings_UpdateListingStatus]
AS
BEGIN
	DECLARE @TodayDate DATETIME
		,@MinId INT
		,@MaxId INT
		,@Price1 MONEY
		,@Price2 MONEY
		,@Price_IdListing NVARCHAR(300)
		,@CountOfRecords INT
		,@Last30Date DATETIME

	SET @TodayDate = (
			SELECT CONVERT(VARCHAR(10), GETDATE(), 121)
			)
	SET @Last30Date = (
			SELECT CONVERT(VARCHAR(10), DATEADD(day, - 30, GETDATE()), 121)
			)

	---Get Price reduced Listings
	CREATE TABLE #PriceReduced (
		Id INT Identity(1, 1)
		,IdListing NVARCHAR(300)
		)

	CREATE TABLE #PriceReduced_UpdateStatus (
		Id INT Identity(1, 1)
		,IdListing NVARCHAR(300)
		)

	CREATE TABLE #CheckDiffPrice (
		Id INT Identity(1, 1)
		,Price MONEY
		,Datecreated DATETIME
		)

	CREATE TABLE #PriceReduced_LastOneMonth (
		Id INT Identity(1, 1)
		,IdListing NVARCHAR(300)
		)

	INSERT INTO #PriceReduced_LastOneMonth (IdListing)
	SELECT DISTINCT a.IdListing
	FROM EnterListings_ManuallyEntered a
	INNER JOIN EnterListings_PriceLog b ON a.IdListing = b.IdListing
	WHERE CONVERT(VARCHAR(10), b.Datecreated, 121) = @Last30Date
		AND a.IdListingStatus = 7

	INSERT INTO #PriceReduced (IdListing)
	SELECT DISTINCT IdListing
	FROM EnterListings_PriceLog
	WHERE CONVERT(VARCHAR(10), Datecreated, 121) = @TodayDate

	SET @MinId = 1
	SET @MaxId = (
			SELECT MAX(Id)
			FROM #PriceReduced
			)

	WHILE (@MinId <= @MaxId)
	BEGIN
		SET @Price_IdListing = (
				SELECT IdListing
				FROM #PriceReduced
				WHERE Id = @MinId
				)

		INSERT INTO #CheckDiffPrice (
			Price
			,Datecreated
			)
		SELECT TOP 2 Price
			,Datecreated
		FROM EnterListings_PriceLog
		WHERE IdListing = @Price_IdListing
		ORDER BY Datecreated DESC

		SET @CountOfRecords = (
				SELECT COUNT(*)
				FROM #CheckDiffPrice
				)

		IF (@CountOfRecords = 2)
		BEGIN
			SET @Price1 = (
					SELECT Price
					FROM #CheckDiffPrice
					WHERE Id = 1
					)
			SET @Price2 = (
					SELECT Price
					FROM #CheckDiffPrice
					WHERE Id = 2
					)

			IF (@Price2 < @Price1)
			BEGIN
				INSERT INTO #PriceReduced_UpdateStatus (IdListing)
				SELECT @Price_IdListing
			END
		END

		DROP TABLE #CheckDiffPrice

		SET @MinId = @MinId + 1
	END

	---Get Openhouse Listings And Active to Openhouse Status
	CREATE TABLE #Openhouse_Listings (
		Id INT Identity(1, 1)
		,IdListing NVARCHAR(300)
		)

	INSERT INTO #Openhouse_Listings (IdListing)
	SELECT DISTINCT IdListing
	FROM EnterListings_ManuallyEntered_OpenHouses
	WHERE CONVERT(VARCHAR(10), Openhousedate, 121) = @TodayDate

	SELECT a.*
	INTO #Active_To_Openhouse_Status
	FROM #Openhouse_Listings a
	INNER JOIN EnterListings_ManuallyEntered b ON a.IdListing = b.IdListing
	WHERE b.IdListingStatus NOT IN (
			2
			,3
			,6
			)

	UPDATE a
	SET a.IdListingStatus = 6
	FROM EnterListings_ManuallyEntered a
	INNER JOIN #Active_To_Openhouse_Status b ON a.IdListing = b.IdListing
		---Openhouse Expires
		;

	WITH CTE
	AS (
		SELECT IdListing
			,OpenHouseDate
			,ROW_NUMBER() OVER (
				PARTITION BY IdListing ORDER BY OpenHouseDate DESC
				) RR
		FROM EnterListings_ManuallyEntered_OpenHouses
		)
	SELECT *
	INTO #AllOpenhouses
	FROM CTE
	WHERE RR = 1
		AND CONVERT(VARCHAR(10), Openhousedate, 121) < @TodayDate

	SELECT DISTINCT a.IdListing
	INTO #OpenhouseStatus_Listings_MainTable
	FROM EnterListings_ManuallyEntered a
	WHERE IdListingStatus = 6

	SELECT DISTINCT IdListing
	INTO #Openhouse_To_Active_Status
	FROM (
		SELECT DISTINCT a.IdListing
		FROM #AllOpenhouses a
		INNER JOIN EnterListings_ManuallyEntered_OpenHouses b ON a.IdListing = b.IdListing
		
		UNION ALL
		
		SELECT DISTINCT a.IdListing
		FROM #OpenhouseStatus_Listings_MainTable a
		LEFT JOIN EnterListings_ManuallyEntered_OpenHouses b ON a.IdListing = b.IdListing
		WHERE b.IdListing IS NULL
		
		UNION ALL
		
		SELECT DISTINCT a.IdListing
		FROM #OpenhouseStatus_Listings_MainTable a
		LEFT JOIN #PriceReduced_UpdateStatus b ON a.IdListing = b.IdListing
		WHERE b.IdListing IS NULL
		
		UNION ALL
		
		SELECT DISTINCT a.IdListing
		FROM #OpenhouseStatus_Listings_MainTable a
		LEFT JOIN #PriceReduced_LastOneMonth b ON a.IdListing = b.IdListing
		WHERE b.IdListing IS NULL
		) dd

	UPDATE a
	SET a.IdListingStatus = 1
	FROM EnterListings_ManuallyEntered a
	INNER JOIN #Openhouse_To_Active_Status b ON a.IdListing = b.IdListing

	------- Price Reduced
	SELECT a.IdListing
	INTO #UpdatePriceReduced_Status
	FROM #PriceReduced_UpdateStatus a
	LEFT JOIN #Openhouse_To_Active_Status b ON a.IdListing = b.IdListing
	WHERE b.IdListing IS NULL

	UPDATE a
	SET a.IdListingStatus = 7
	FROM EnterListings_ManuallyEntered a
	INNER JOIN #UpdatePriceReduced_Status b ON a.IdListing = b.IdListing
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_Enterlistings_UpdateListingStatus
	TO [crm]