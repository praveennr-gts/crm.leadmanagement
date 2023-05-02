SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_DeleteEnterListings] @IdListing [nvarchar] (100)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.[EnterListings_ManuallyEntered] WITH (NOLOCK)
			WHERE IdListing = @IdListing
			)
	BEGIN
		DELETE
		FROM dbo.[EnterListings_ManuallyEntered] 
		WHERE IdListing = @IdListing

		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.[EnterListings_ManuallyEntered_Agents] WITH (NOLOCK)
				WHERE IdListing = @IdListing
				)
		BEGIN
			DELETE
			FROM dbo.[EnterListings_ManuallyEntered_Agents]
			WHERE IdListing = @IdListing
		END

		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.[EnterListings_ManuallyEntered_OpenHouses] WITH (NOLOCK)
				WHERE IdListing = @IdListing
				)
		BEGIN
			DELETE
			FROM dbo.[EnterListings_ManuallyEntered_OpenHouses]
			WHERE IdListing = @IdListing
		END
	END
	ELSE
	BEGIN
		DELETE
		FROM dbo.[EnterListings_Edited]
		WHERE IdListing = @IdListing

		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.[EnterListings_Edited_Agents] WITH (NOLOCK)
				WHERE IdListing = @IdListing
				)
		BEGIN
			DELETE
			FROM dbo.[EnterListings_Edited_Agents]
			WHERE IdListing = @IdListing
		END

		IF EXISTS (
				SELECT TOP 1 1
				FROM dbo.[EnterListings_Edited_OpenHouses] WITH (NOLOCK)
				WHERE IdListing = @IdListing
				)
		BEGIN
			DELETE
			FROM dbo.[EnterListings_Edited_OpenHouses]
			WHERE IdListing = @IdListing
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteEnterListings
	TO [crm]