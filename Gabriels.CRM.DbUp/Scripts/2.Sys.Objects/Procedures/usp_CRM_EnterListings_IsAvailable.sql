SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_EnterListings_IsAvailable] @IdListing [nvarchar] (100)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM EnterListings_ManuallyEntered
			WHERE IdListing = @IdListing
			)
	BEGIN
		SELECT 1 AS Result
	END
	ELSE IF EXISTS (
			SELECT TOP 1 1
			FROM EnterListings_Edited
			WHERE IdListing = @IdListing
			)
	BEGIN
		SELECT 1 AS Result
	END
	ELSE
	BEGIN
		SELECT 0 AS Result
	END
END
GO

GRANT EXEC
	ON [dbo].[usp_CRM_EnterListings_IsAvailable]
	TO [crm]