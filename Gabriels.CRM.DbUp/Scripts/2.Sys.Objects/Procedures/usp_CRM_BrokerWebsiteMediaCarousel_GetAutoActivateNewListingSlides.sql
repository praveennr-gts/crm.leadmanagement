SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_GetAutoActivateNewListingSlides] @IdAppUser INT
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT AutoActivate
	FROM BrokerWebsiteMediaCarousel_DisplayOption
	WHERE IdWebsite = @IdWebsite
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_GetAutoActivateNewListingSlides
	TO [crm]
