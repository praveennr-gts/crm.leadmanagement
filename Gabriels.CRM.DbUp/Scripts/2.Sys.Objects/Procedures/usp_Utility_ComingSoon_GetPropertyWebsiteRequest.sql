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
	SELECT a.*
		,c.IdWebsite
	FROM PropertyWebsiteRequest_ComingSoon a
	INNER JOIN AppUser b ON a.IdAppUser = b.IdAppUser
	INNER JOIN Cache_ParentAccounts c ON b.IdAccountGroup = c.IdAccountGroup
		AND c.IdAccount = b.IdAccount
	WHERE IdRequest = @IdRequest
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ComingSoon_GetPropertyWebsiteRequest
	TO [crm]