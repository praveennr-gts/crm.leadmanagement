SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE usp_Utility_ComingSoon_GetPropertyWebsiteRequest @IdRequest INT
AS
BEGIN
	SELECT a.*
		,c.IdWebsite
	FROM PropertyWebsiteRequest_ComingSoon a
	INNER JOIN dbo.vw_AppUser_AppUserContexts b ON a.IdAppUser = b.IdAppUser
	INNER JOIN Cache_ParentAccounts c ON b.IdAccountGroup = c.IdAccountGroup
		AND c.IdAccount = b.IdAccount
		AND b.DefaultContext = 1
	WHERE IdRequest = @IdRequest
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_ComingSoon_GetPropertyWebsiteRequest
	TO [crm]