SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_ComingSoon_GetPropertyWebsiteRequests') IS NOT NULL
	DROP PROCEDURE usp_Utility_ComingSoon_GetPropertyWebsiteRequests
GO

CREATE PROCEDURE [dbo].[usp_Utility_ComingSoon_GetPropertyWebsiteRequests]
AS
BEGIN
	SELECT Distinct a.*
		,c.IdWebsite
		,b.IdAppUserContext
	FROM PropertyWebsiteRequest_ComingSoon a
	INNER JOIN AppUser_Contexts b ON a.IdAppUser = b.IdAppUser
	INNER JOIN Cache_ParentAccounts c ON b.IdAccountGroup = c.IdAccountGroup
		AND c.IdAccount = b.IdAccount
	WHERE ProcessStatus = 0
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_ComingSoon_GetPropertyWebsiteRequests
	TO [crm]