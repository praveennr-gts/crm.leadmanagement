SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE [dbo].[usp_CRM_BrokerWebsiteMediaCarousel_SetFeedListingIds] @IdAppUser INT
	,@FeedListingIds NVARCHAR(MAX) = NULL
AS
BEGIN
	DECLARE @IdWebsite INT
		,@HasNewListingsBeenAdded BIT = 0

	IF ISNULL(@FeedListingIds, '') <> ''
	BEGIN
		SET @HasNewListingsBeenAdded = 1
	END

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
		SET FeedListingIds = @FeedListingIds
			,HasNewListingsBeenAdded = @HasNewListingsBeenAdded
		WHERE IdWebsite = @IdWebsite
	END
	ELSE
	BEGIN
		INSERT INTO BrokerWebsiteMediaCarousel_Settings (
			IdWebsite
			,FeedListingIds
			,HasNewListingsBeenAdded
			)
		SELECT @IdWebsite
			,@FeedListingIds
			,@HasNewListingsBeenAdded
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_BrokerWebsiteMediaCarousel_SetFeedListingIds
	TO [crm]