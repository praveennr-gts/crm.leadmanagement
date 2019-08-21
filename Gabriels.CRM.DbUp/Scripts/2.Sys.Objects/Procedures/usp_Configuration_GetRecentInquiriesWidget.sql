SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Configuration_GetRecentInquiriesWidget') IS NOT NULL
	DROP PROCEDURE usp_Configuration_GetRecentInquiriesWidget
GO

CREATE PROCEDURE [dbo].[usp_Configuration_GetRecentInquiriesWidget] @IdWebsite INT
AS
BEGIN
	IF NOT EXISTS (
			SELECT TOP 1 1
			FROM Configuration_RecentInquiriesWidget WITH (NOLOCK)
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		SET @IdWebsite = 0
	END

	SELECT *
	FROM Configuration_RecentInquiriesWidget WITH (NOLOCK)
	WHERE IdWebsite = @IdWebsite
END
GO

GRANT EXEC
	ON [dbo].usp_Configuration_GetRecentInquiriesWidget
	TO [crm]