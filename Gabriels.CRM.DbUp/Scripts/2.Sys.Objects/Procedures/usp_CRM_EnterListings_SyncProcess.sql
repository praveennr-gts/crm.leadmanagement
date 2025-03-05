SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_EnterListings_SyncProcess]
AS
BEGIN
	DECLARE @IdListing NVARCHAR(300)
		,@Method NVARCHAR(100)
		,@MinId INT
		,@MaxId INT

	CREATE TABLE #ALLListings (
		Id INT Identity(1, 1)
		,IdListing NVARCHAR(300)
		,IdWebSite INT
		)

	CREATE TABLE #ProcessListings (
		Id INT Identity(1, 1)
		,IdListing NVARCHAR(300)
		,Method NVARCHAR(100)
		)

	----Disabled the sync for Inactivated clients:
	INSERT INTO #ALLListings (
		IdListing
		,IdWebSite
		)
	SELECT DISTINCT a.[IdListing]
		,c.IdWebsite
	FROM Log_EnterListings a WITH (NOLOCK)
	INNER JOIN EnterListings_ManuallyEntered b WITH (NOLOCK) ON a.IdListing = b.IdListing
	INNER JOIN Cache_ParentAccounts c WITH (NOLOCK) ON b.IdAccountGroup = c.IdAccountGroup
		AND b.IdAccount = c.IdAccount
	WHERE a.IsChangesPublished = 0

	SELECT IdListing
	INTO #DisabledSyncs
	FROM #ALLListings a
	LEFT JOIN Configuration_Enterlistings_SyncActivateClient b ON a.IdWebSite = b.Idwebsite
	WHERE b.IdWebsite IS NULL

	UPDATE Log_EnterListings
	SET IsChangesPublished = 2
	FROM Log_EnterListings a
	INNER JOIN #DisabledSyncs b ON a.IdListing = b.IdListing
	WHERE a.IsChangesPublished = 0

	---Getting Listings for Sync Process
	SELECT TOP 20 [IdListing]
	INTO #Listings
	FROM Log_EnterListings WITH (NOLOCK)
	WHERE IsChangesPublished = 0
		AND ISNULL(Idlisting, '') <> ''
	ORDER BY DateCreated

	INSERT INTO #ProcessListings (
		IdListing
		,Method
		)
	SELECT DISTINCT a.[IdListing]
		,b.[Method]
	FROM #Listings a
	INNER JOIN Log_EnterListings b WITH (NOLOCK)
	ON a.IdListing = b.IdListing
	WHERE b.IsChangesPublished = 0
	AND b.Method = 'post'

	INSERT INTO #ProcessListings (
		IdListing
		,Method
		)
	SELECT DISTINCT a.[IdListing]
		,b.[Method]
	FROM #Listings a
	INNER JOIN Log_EnterListings b WITH (NOLOCK)
	ON a.IdListing = b.IdListing
	WHERE b.IsChangesPublished = 0
	AND b.Method = 'put'

	IF EXISTS (
			SELECT TOP 1 1
			FROM #ProcessListings
			)
	BEGIN
		SET @MinId = (
				SELECT MIN(Id)
				FROM #ProcessListings
				)
		SET @MaxId = (
				SELECT MAX(Id)
				FROM #ProcessListings
				)

		WHILE (@MinId <= @MaxId)
		BEGIN
			SET @IdListing = (
					SELECT IdListing
					FROM #ProcessListings
					WHERE Id = @MinId
					)
			SET @Method = (
					SELECT Method
					FROM #ProcessListings
					WHERE Id = @MinId
					)

			EXEC [usp_CRM_EnterListing_ListingSpecificationToBeSyncedToAffinity] @IdListing = @IdListing
				,@Method = @Method

			UPDATE a
			SET ProcessStatus = 1
			FROM EnterListings_ManuallyEntered a
			INNER JOIN Log_EnterListings b ON a.IdListing = b.IdListing
			WHERE a.IdListing = @IdListing
				AND a.ProcessStatus = 0
				AND b.IsChangesPublished = 1
				AND b.Method = @Method

			SET @MinId = @MinId + 1
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EnterListings_SyncProcess
	TO [crm]