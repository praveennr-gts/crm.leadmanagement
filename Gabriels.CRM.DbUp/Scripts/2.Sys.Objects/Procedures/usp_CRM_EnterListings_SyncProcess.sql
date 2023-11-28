SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_EnterListings_SyncProcess]
AS
BEGIN
	DECLARE @IdListing NVARCHAR(300)
		,@Method NVARCHAR(100)
		,@API_Call NVARCHAR(100)

	CREATE TABLE #SyncListings (
		IdNo [int] IDENTITY(1, 1)
		,[IdListing] [nvarchar](300)
		,[DateCreated] [datetime]
		,[PublishDate] [datetime]
		,[IsChangesPublished] [bit]
		,[Method] [nvarchar](100)
		,[API_Call] [nvarchar](200)
		)

	INSERT INTO #SyncListings (
		[IdListing]
		,[DateCreated]
		,[PublishDate]
		,[IsChangesPublished]
		,[Method]
		,[API_Call]
		)
	SELECT TOP 1 [IdListing]
		,[DateCreated]
		,[PublishDate]
		,[IsChangesPublished]
		,[Method]
		,[API_Call]
	FROM Log_EnterListings WITH (NOLOCK)
	WHERE IsChangesPublished = 0
	ORDER BY DateCreated

	IF EXISTS (
			SELECT TOP 1 1
			FROM #SyncListings
			)
	BEGIN
		SET @IdListing = (
				SELECT IdListing
				FROM #SyncListings
				)
		SET @Method = (
				SELECT Method
				FROM #SyncListings
				)
		SET @API_Call = (
				SELECT Api_Call
				FROM #SyncListings
				)

		IF (@API_Call = 'Specification')
		BEGIN
			EXEC [usp_CRM_EnterListing_ListingSpecificationToBeSyncedToAffinity] @IdListing = @IdListing
				,@Method = @Method
		END
		ELSE IF (@API_Call = 'Agent')
		BEGIN
			EXEC [usp_CRM_EnterListing_ListingAgentToBeSyncedToAffinity] @IdListing = @IdListing
				,@Method = @Method
		END
		ELSE IF (@API_Call = 'Amenities')
		BEGIN
			EXEC [usp_CRM_EnterListing_ListingFeatureToBeSyncedToAffinity] @IdListing = @IdListing
				,@Method = @Method
		END
		ELSE IF (@API_Call = 'Multimedia')
		BEGIN
			EXEC [usp_CRM_EnterListing_ListingMultimediaToBeSyncedToAffinity] @IdListing = @IdListing
				,@Method = @Method
		END
	END

	UPDATE Log_EnterListings
	SET IsChangesPublished = 1
		,PublishDate = GETDATE()
	WHERE IdListing = @IdListing
		AND IsChangesPublished = 0
		AND API_Call = @API_Call
		AND Method = @Method

	UPDATE EnterListings_ManuallyEntered
	SET ProcessStatus = 1
	WHERE IdListing = @IdListing
	AND ProcessStatus = 0

	DROP TABLE #SyncListings
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_EnterListings_SyncProcess
	TO [crm]