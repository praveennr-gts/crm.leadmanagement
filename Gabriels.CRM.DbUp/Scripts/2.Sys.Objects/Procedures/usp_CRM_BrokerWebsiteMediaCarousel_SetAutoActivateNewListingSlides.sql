SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_SetAutoActivateNewListingSlides] @IdAppUser INT
	,@AutoActivate BIT = 0
AS
BEGIN
	DECLARE @IdWebsite INT

	SELECT @IdWebsite = IdWebsite
	FROM Cache_ParentAccounts a WITH (NOLOCK)
	INNER JOIN vw_AppUser_AppUserContexts b WITH (NOLOCK) ON a.IdAccountGroup = b.IdAccountGroup
		AND a.IdAccount = b.IdAccount
	WHERE b.IdAppUser = @IdAppUser

	IF EXISTS (
			SELECT TOP 1 1
			FROM BrokerWebsiteMediaCarousel_Settings
			WHERE IdWebsite = @IdWebsite
			)
	BEGIN
		UPDATE BrokerWebsiteMediaCarousel_Settings
		SET AutoActivate = @AutoActivate
		WHERE IdWebsite = @IdWebsite
	END
	ELSE
	BEGIN
		INSERT INTO BrokerWebsiteMediaCarousel_Settings (
			IdWebsite
			,AutoActivate
			)
		SELECT @IdWebsite
			,@AutoActivate
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_SetAutoActivateNewListingSlides
	TO [crm]