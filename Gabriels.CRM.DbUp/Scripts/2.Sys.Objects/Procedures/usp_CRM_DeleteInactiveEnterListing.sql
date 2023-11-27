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
		
		DELETE 
		FROM [EnterListings_ManuallyEntered]
		WHERE IdListing = @IdListing

	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_DeleteInactiveEnterListing
	TO [crm]