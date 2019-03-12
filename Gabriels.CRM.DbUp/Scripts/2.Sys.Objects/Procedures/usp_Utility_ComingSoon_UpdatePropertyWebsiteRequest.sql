SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ComingSoon_UpdatePropertyWebsiteRequest') IS NOT NULL
	DROP PROCEDURE usp_Utility_ComingSoon_UpdatePropertyWebsiteRequest
GO

CREATE PROCEDURE usp_Utility_ComingSoon_UpdatePropertyWebsiteRequest @IdRequest INT
	,@ResponseLog VARCHAR(MAX)
	,@ProcessStatus INT
	,@WebsiteUrl VARCHAR(500)
	,@Timezone INT = NULL
AS
BEGIN
	UPDATE PropertyWebsiteRequest_ComingSoon
	SET ProcessStatus = @ProcessStatus
		,ResponseLog = @ResponseLog
		,Timezone = ISNULL(@Timezone, Timezone)
	WHERE IdRequest = @IdRequest

	UPDATE Listing_PropertyWebsite_ComingSoon
	SET ProcessStatus = @ProcessStatus
		,ResponseLog = @ResponseLog
		,WebsiteUrl = @WebsiteUrl
	WHERE IdComingSoonPropertyWebsite IN (
			SELECT IdComingSoonPropertyWebsite
			FROM PropertyWebsiteRequest_ComingSoon
			WHERE IdRequest = @IdRequest
			)
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ComingSoon_UpdatePropertyWebsiteRequest
	TO [crm]