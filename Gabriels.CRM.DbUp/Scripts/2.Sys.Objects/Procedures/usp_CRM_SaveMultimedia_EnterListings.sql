SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_SaveMultimedia_EnterListings] @IdAccountGroup [int]
	,@IdAccount [int]
	,@IdListing NVARCHAR(300)
	,@IsManual BIT
	,@EnterListingsMultimedia EnterListingsMultimediaTVP READONLY
AS
BEGIN
	IF (@IsManual = 1)
	BEGIN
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
	END
	ELSE
	BEGIN
		DROP TABLE

		IF EXISTS #TMP_Edited
			SELECT *
			INTO #TMP_Edited
			FROM EnterListings_Multimedia_Edited
			WHERE [IdListing] = @IdListing

		DELETE
		FROM EnterListings_Multimedia_Edited
		WHERE [IdListing] = @IdListing

		INSERT INTO dbo.EnterListings_Multimedia_Edited (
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
		FROM EnterListings_Multimedia_Edited A
		INNER JOIN #TMP_Edited B ON A.[IdListing] = B.[IdListing]
			AND A.[Path] = B.[Path]
			AND A.[Type] = B.[Type]
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveMultimedia_EnterListings
	TO [crm]