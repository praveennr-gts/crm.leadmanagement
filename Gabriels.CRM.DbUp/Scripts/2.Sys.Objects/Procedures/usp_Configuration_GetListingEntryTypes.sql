SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_Configuration_GetListingEntryTypes] @IdWebsite INT
AS
BEGIN
	IF EXISTS (
			SELECT TOP 1 1
			FROM dbo.Configuration_ListingEntryTypes
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SELECT IdEntryType
			,[Name]
		FROM Configuration_ListingEntryTypes
		WHERE IdWebsite = @IdWebsite
	END
	ELSE
	BEGIN
		SELECT IdEntryType
			,[Name]
		FROM Configuration_ListingEntryTypes
		WHERE IdWebsite = 0
	END
END
GO

GRANT EXEC
	ON [usp_Configuration_GetListingEntryTypes]
	TO CRM