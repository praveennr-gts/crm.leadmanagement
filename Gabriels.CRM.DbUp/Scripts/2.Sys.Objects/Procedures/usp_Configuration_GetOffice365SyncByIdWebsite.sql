SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE dbo.[usp_Configuration_GetOffice365SyncByIdWebsite] @IdWebsite INT = NULL
AS
BEGIN
	IF EXISTS (
			SELECT 1
			FROM Configuration_Office365Sync
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT [Key]
		FROM Configuration_Office365Sync
		WHERE IdWebsite = @IdWebsite
	END
	ELSE
	BEGIN
		SELECT [Key]
		FROM Configuration_Office365Sync
		WHERE IdWebsite = 0
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetOffice365SyncByIdWebsite
	TO [crm]