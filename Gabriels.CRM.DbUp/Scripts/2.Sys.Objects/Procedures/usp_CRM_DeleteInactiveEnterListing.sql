SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_DeleteInactiveEnterListing] @IdListing [nvarchar] (100)
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.[EnterListings_ManuallyEntered] WITH (NOLOCK)
			WHERE IdListing = @IdListing
			)
	BEGIN
		UPDATE EnterListings_ManuallyEntered
		SET IsDeleted = 1
			,IdListingStatus = 2
		WHERE IdListing = @IdListing

		IF NOT EXISTS (
				SELECT TOP 1 1
				FROM Log_EnterListings
				WHERE IsChangesPublished = 0
					AND IdListing = @IdListing
					AND API_Call = 'Specification'
				)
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
				,'Specification'
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteInactiveEnterListing
	TO [crm]