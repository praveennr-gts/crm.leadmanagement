SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SaveMultimedia_EnterListings] @IdAccountGroup [int]
	,@IdAccount [int]
	,@IdListing NVARCHAR(300)
	,@EnterListingsMultimedia EnterListingsMultimediaTVP READONLY
AS
BEGIN
	DECLARE @ProcessStatus INT

	SET @ProcessStatus = (
			SELECT ProcessStatus
			FROM EnterListings_ManuallyEntered
			WHERE IdListing = @IdListing
			)

	DROP TABLE

	IF EXISTS #TMP_ManuallyEntered
		SELECT *
		INTO #TMP_ManuallyEntered
		FROM EnterListings_Multimedia_ManuallyEntered
		WHERE [IdListing] = @IdListing

	DELETE
	FROM EnterListings_Multimedia_ManuallyEntered
	WHERE [IdListing] = @IdListing

	INSERT INTO EnterListings_Multimedia_ManuallyEntered (
		[IdAccountGroup]
		,[IdAccount]
		,[IdListing]
		,[OrderNo]
		,[Path]
		,[Caption]
		,[Type]
		,[UploaderAppUserId]
		,[Title]
		,[UploadedDate]
		)
	SELECT @IdAccountGroup
		,@IdAccount
		,@IdListing
		,[OrderNo]
		,[Path]
		,[Caption]
		,[Type]
		,[UploaderAppUserId]
		,[Title]
		,CASE 
			WHEN ISNULL(UploaderAppUserId, '') <> ''
				THEN GETDATE()
			ELSE ''
			END AS [UploadedDate]
	FROM @EnterListingsMultimedia

	UPDATE A
	SET A.[UploadedDate] = B.[UploadedDate]
	FROM EnterListings_Multimedia_ManuallyEntered A
	INNER JOIN #TMP_ManuallyEntered B ON A.[IdListing] = B.[IdListing]
		AND A.[Path] = B.[Path]
		AND A.[Type] = B.[Type]

	IF EXISTS (
			SELECT TOP 1 1
			FROM #TMP_ManuallyEntered
			)
	BEGIN
		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM Log_EnterListings
				WHERE IsChangesPublished = 0
					AND IdListing = @IdListing
					AND Method = 'put'
					AND API_Call = 'Multimedia'
				)
			AND @ProcessStatus = 0
		BEGIN
			INSERT INTO Log_EnterListings (
				IdListing
				,DateCreated
				,IsChangesPublished
				,Method
				,API_Call
				)
			SELECT @IdListing
				,GETDATE()
				,0
				,'put'
				,'Multimedia'
		END
	END
	ELSE
	BEGIN
		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM Log_EnterListings
				WHERE IsChangesPublished = 0
					AND IdListing = @IdListing
					AND Method = 'post'
					AND API_Call = 'Multimedia'
				)
			AND @ProcessStatus = 0
		BEGIN
			INSERT INTO Log_EnterListings (
				IdListing
				,DateCreated
				,IsChangesPublished
				,Method
				,API_Call
				)
			SELECT @IdListing
				,GETDATE()
				,0
				,'post'
				,'Multimedia'
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveMultimedia_EnterListings
	TO [crm]