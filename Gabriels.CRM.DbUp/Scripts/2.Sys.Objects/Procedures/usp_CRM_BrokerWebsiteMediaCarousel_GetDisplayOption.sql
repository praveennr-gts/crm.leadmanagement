SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption] @IdAppUser INT
AS
BEGIN
	DECLARE @IdWebsite INT
		,@AutoActivate BIT = 0

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a
	INNER JOIN vw_AppUser_AppUserContexts b ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	SELECT @AutoActivate = AutoActivate
	FROM BrokerWebsiteMediaCarousel_Settings
	WHERE IdWebsite = @IdWebsite

	IF EXISTS (
			SELECT TOP 1 1
			FROM [BrokerWebsiteMediaCarousel_DisplayOption]
			WHERE IdWebsite = @IdWebsite
			)
		SELECT ActiveMedia
			,Listing
			,Neighborhood
			,[Custom]
			,@AutoActivate AS AutoActivate
			,AutoUpdateListings
			,UseMediaInRandomOrder
		FROM [BrokerWebsiteMediaCarousel_DisplayOption]
		WHERE IdWebsite = @IdWebsite
	ELSE
		SELECT ActiveMedia
			,Listing
			,Neighborhood
			,[Custom]
			,@AutoActivate AS AutoActivate
			,AutoUpdateListings
			,UseMediaInRandomOrder
		FROM [BrokerWebsiteMediaCarousel_DisplayOption]
		WHERE IdWebsite = 0
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_GetDisplayOption
	TO [crm]