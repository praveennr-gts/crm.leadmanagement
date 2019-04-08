SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ComingSoon_UpdatePropertyWebsiteRequestStatus') IS NOT NULL
	DROP PROCEDURE usp_Utility_ComingSoon_UpdatePropertyWebsiteRequestStatus
GO

CREATE PROCEDURE usp_Utility_ComingSoon_UpdatePropertyWebsiteRequestStatus @IdRequest INT
	,@ProcessStatus INT
AS
BEGIN
	UPDATE PropertyWebsiteRequest_ComingSoon
	SET ProcessStatus = @ProcessStatus
	WHERE IdRequest = @IdRequest

	UPDATE Listing_PropertyWebsite_ComingSoon
	SET ProcessStatus = @ProcessStatus
	WHERE IdComingSoonPropertyWebsite IN (
			SELECT IdComingSoonPropertyWebsite
			FROM PropertyWebsiteRequest_ComingSoon
			WHERE IdRequest = @IdRequest
			)
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ComingSoon_UpdatePropertyWebsiteRequestStatus
	TO [crm]