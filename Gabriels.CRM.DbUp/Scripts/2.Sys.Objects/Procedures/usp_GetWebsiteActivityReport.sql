SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_GetWebsiteActivityReport') IS NOT NULL
	DROP PROCEDURE usp_GetWebsiteActivityReport
GO

CREATE PROCEDURE [dbo].[usp_GetWebsiteActivityReport] @IdAccountGroup INT
	,@IdAccount INT
	,@IdUser INT
	,@StartDate DATETIME = NULL
	,@EndDate DATETIME = NULL
	,@IdAgent NVARCharTVP READONLY
	,@IdOffice VARCHAR(20) = NULL
AS
BEGIN
	DECLARE @IdAccountGroup1 INT = NULL
		,@IdAccount1 INT = NULL
		,@IdWebsite INT
		,@MyPortfolioRegistrants INT
		,@SavedListings INT
		,@SavedSearches INT
		,@InquiriesForSale INT
		,@InquiriesForRent INT

	CREATE TABLE #AccountValues (
		IdNo INT IDENTITY(1, 1)
		,Value VARCHAR(50)
		)

	INSERT INTO #AccountValues (Value)
	SELECT Value
	FROM dbo.Split(@IdOffice, '^')

	SELECT @IdAccountGroup1 = Value
	FROM #AccountValues
	WHERE IdNo = 1

	SELECT @IdAccount1 = Value
	FROM #AccountValues
	WHERE IdNo = 2

	SELECT @IdWebsite = ClientIdWebsite
	FROM Cache_ParentAccounts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount

	SELECT a.IdAgent
	INTO #Users
	FROM Cache_Agent a
	WHERE a.IdWebsite = @IdWebsite
		AND a.IdAccount = ISNULL(@IdAccount1, a.IdAccount)
		AND (
			a.IdAgent IN (
				SELECT Value
				FROM @IdAgent
				)
			OR NOT EXISTS (
				SELECT 1
				FROM @IdAgent
				)
			)

	SELECT IdUser
	INTO #PortFolioUsers
	FROM Cache_MyPortfolio
	WHERE IdWebsite = @IdWebsite
		AND DateCreated >= @StartDate
		AND DateCreated <= @EndDate
		AND (
			IdAgent IN (
				SELECT IdAgent
				FROM #Users
				)
			OR (
				NOT EXISTS (
					SELECT 1
					FROM @IdAgent
					)
				AND @IdAccount1 < 0
				)
			)

	SELECT @MyPortfolioRegistrants = count(*)
	FROM #PortFolioUsers

	SELECT @SavedListings = Count(*)
	FROM [ext].[vw_Saved_Searches_Listings] a
	INNER JOIN #PortFolioUsers b ON a.IdUser = b.IdUser
	WHERE a.DateCreated >= @StartDate
		AND a.DateCreated <= @EndDate
		AND a.SearchLocation IS NULL

	SELECT @SavedSearches = Count(*)
	FROM [ext].[vw_Saved_Searches_Listings] a
	INNER JOIN #PortFolioUsers b ON a.IdUser = b.IdUser
	WHERE a.DateCreated >= @StartDate
		AND a.DateCreated <= @EndDate
		AND a.SearchLocation IS NOT NULL

	SELECT @InquiriesForSale = Count(*)
	FROM Contact a
	INNER JOIN Lead b ON a.IdContact = b.IdContact
	INNER JOIN LeadRecordAssociation c ON b.IdLead = c.IdLead
	INNER JOIN RecordLookup d ON c.IdRecord = d.IdRecord
	INNER JOIN Cache_ParentAccounts e ON a.IdAccountGroup = e.IdAccountGroup
		AND a.IdAccount = e.IdAccount
	WHERE e.ClientIdWebSite = @IdWebsite
		AND c.DateCreated >= @StartDate
		AND c.DateCreated <= @EndDate
		AND d.Channel IN (
			'Sales'
			,'s'
			,'Sale'
			)
		AND (
			a.IdAgent IN (
				SELECT IdAgent
				FROM #Users
				)
			OR (
				NOT EXISTS (
					SELECT 1
					FROM @IdAgent
					)
				AND @IdAccount1 < 0
				)
			)

	SELECT @InquiriesForRent = Count(*)
	FROM Contact a
	INNER JOIN Lead b ON a.IdContact = b.IdContact
	INNER JOIN LeadRecordAssociation c ON b.IdLead = c.IdLead
	INNER JOIN RecordLookup d ON c.IdRecord = d.IdRecord
	INNER JOIN Cache_ParentAccounts e ON a.IdAccountGroup = e.IdAccountGroup
		AND a.IdAccount = e.IdAccount
	WHERE e.ClientIdWebSite = @IdWebsite
		AND c.DateCreated >= @StartDate
		AND c.DateCreated <= @EndDate
		AND d.Channel IN (
			'Rentals'
			,'r'
			,'Rent'
			)
		AND (
			a.IdAgent IN (
				SELECT IdAgent
				FROM #Users
				)
			OR (
				NOT EXISTS (
					SELECT 1
					FROM @IdAgent
					)
				AND @IdAccount1 < 0
				)
			)

	SELECT @MyPortfolioRegistrants AS 'My Portfolio Registrants (Total #)'
		,@SavedListings AS 'Saved Listings (Total #)'
		,@SavedSearches AS 'Saved Searches (Total #)'
		,@InquiriesForSale AS 'Inquiries - For Sale (Total #)'
		,@InquiriesForRent AS 'Inquiries - For Rent (Total #)'
END
GO

GRANT EXEC
	ON [dbo].usp_GetWebsiteActivityReport
	TO [crm]