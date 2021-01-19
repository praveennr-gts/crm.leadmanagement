SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_GetPropertyWebsiteRequests') IS NOT NULL
	DROP PROCEDURE usp_Utility_GetPropertyWebsiteRequests
GO

CREATE PROCEDURE [dbo].[usp_Utility_GetPropertyWebsiteRequests]
AS
BEGIN
	SELECT Distinct LEFT(IdListing, CHARINDEX('-', IdListing) - 1) AS IdWebsite
		,a.*
		,b.IdAppUserContext
	FROM PropertyWebsiteRequest a
	Inner Join AppUser_Contexts b
	On a.IdAppUser=b.IdAppUser
	WHERE ProcessStatus = 0
	AND b.IsDefault = 1
END

GO

GRANT EXEC
	ON [dbo].usp_Utility_GetPropertyWebsiteRequests
	TO [crm]