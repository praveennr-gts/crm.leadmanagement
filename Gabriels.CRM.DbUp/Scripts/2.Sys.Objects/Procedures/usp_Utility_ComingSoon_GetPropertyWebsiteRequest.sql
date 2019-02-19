SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ComingSoon_GetPropertyWebsiteRequest') IS NOT NULL
	DROP PROCEDURE usp_Utility_ComingSoon_GetPropertyWebsiteRequest
GO

CREATE PROCEDURE usp_Utility_ComingSoon_GetPropertyWebsiteRequest @IdRequest INT
AS
BEGIN
	SELECT *
	FROM PropertyWebsiteRequest_ComingSoon
	WHERE IdRequest = @IdRequest
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ComingSoon_GetPropertyWebsiteRequest
	TO [crm]