

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER	PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_SetMediaCarouselListingsRemoved] @IdAppUser INT
	,@MediaCarouselListingsRemoved BIT = 0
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
		SET MediaCarouselListingsRemoved = @MediaCarouselListingsRemoved
		WHERE IdWebsite = @IdWebsite
	END
	ELSE
	BEGIN
		INSERT INTO BrokerWebsiteMediaCarousel_Settings (
			IdWebsite
			,MediaCarouselListingsRemoved
			)
		SELECT @IdWebsite
			,@MediaCarouselListingsRemoved
	END

	END


GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_SetMediaCarouselListingsRemoved
	TO [crm]
